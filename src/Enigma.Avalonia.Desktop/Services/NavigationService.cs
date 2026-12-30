using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Logging;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;

namespace Enigma.Avalonia.Desktop.Services;

/// <summary>
/// Implementation of the navigation service for managing application navigation state and lifecycle.
/// </summary>
public class NavigationService : ObservableObject, INavigationService
{
    /// <summary>
    /// Semaphore used to synchronize navigation operations and prevent concurrent navigations.
    /// </summary>
    private readonly SemaphoreSlim _navigationLock = new(1, 1);

    /// <summary>The item of the page on screen, or <see langword="null"/> when no item opened it.</summary>
    private NavigationItem? _currentPageItem;

    /// <inheritdoc />
    public event EventHandler<NavigationFailedEventArgs>? NavigationFailed;

    /// <summary>
    /// Initializes a new instance of the <see cref="NavigationService"/> class.
    /// Sets up the default <see cref="PageFactory"/> that creates page instances and their ViewModels.
    /// </summary>
    public NavigationService()
    {
        PageFactory = navItem =>
        {
            var page = Activator.CreateInstance(navItem.PageType);
            if (page is not Control ctrl)
                throw new InvalidOperationException($"Failed to create page instance for type {navItem.PageType.FullName}");
            var vm = Activator.CreateInstance(navItem.PageViewModelType);
            ctrl.DataContext = vm;
            return ctrl;
        };
    }

    /// <summary>
    /// Gets the currently displayed page Control.
    /// </summary>
    public Control? CurrentPage
    {
        get;
        set => SetProperty(ref field, value);
    }

    /// <summary>
    /// Gets or sets the currently selected navigation item.
    /// Changing this property triggers navigation to the selected item. During a navigation, the item selected
    /// last is opened when that navigation ends.
    /// </summary>
    public NavigationItem? SelectedItem
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
                // OnlyOnFaulted runs this continuation for a faulted task exclusively, so
                // t.Exception is never null here — hence the two null-forgiving operators.
                _ = TryNavigateToSelectedItemAsync().ContinueWith(
                    t => OnNavigationFailed(t.Exception!.InnerException ?? t.Exception!, "TryNavigateToItemAsync"),
                    TaskContinuationOptions.OnlyOnFaulted);
        }
    }

    /// <summary>
    /// Gets the main navigation items.
    /// </summary>
    public ObservableCollection<NavigationItem> Items { get; } = [];

    /// <summary>
    /// Gets the footer navigation items.
    /// </summary>
    public ObservableCollection<NavigationItem> FooterItems { get; } = [];

    /// <summary>
    /// Gets or sets the factory function that creates page Control instances from navigation items.
    /// The default factory uses Activator.CreateInstance to create both the page and its ViewModel,
    /// setting the ViewModel as the page's DataContext.
    /// </summary>
    public Func<NavigationItem, Control> PageFactory { get; set; }

    /// <summary>
    /// Navigates to the specified page Control.
    /// </summary>
    /// <param name="page">The page Control to navigate to (with DataContext already set).</param>
    /// <param name="parameter">The parameter passed to the navigation request.</param>
    public async Task NavigateToAsync(Control page, object? parameter = null)
    {
        if (!await _navigationLock.WaitAsync(0))
            return;

        try
        {
            var selectedItem = SelectedItem;
            if (!await LeaveCurrentPageAsync())
                return;

            CurrentPage = page;
            _currentPageItem = FindItemForPage(page);

            // An item the user selected while the previous page was closing keeps its place: it opens next.
            if (ReferenceEquals(SelectedItem, selectedItem))
                SelectedItem = _currentPageItem;

            await InvokeAppearingAsync(page, parameter);
            await OpenSelectedItemAsync();
        }
        finally
        {
            _navigationLock.Release();
        }
    }

    /// <summary>
    /// Finds the navigation item that corresponds to the given page View type.
    /// </summary>
    /// <param name="page">The page Control to find an item for.</param>
    /// <returns>The matching <see cref="NavigationItem"/> if found; otherwise, <c>null</c>.</returns>
    private NavigationItem? FindItemForPage(Control page)
    {
        var pageType = page.GetType();

        foreach (var item in Items)
        {
            if (item.PageType == pageType)
                return item;
        }

        foreach (var item in FooterItems)
        {
            if (item.PageType == pageType)
                return item;
        }

        return null;
    }

    /// <summary>
    /// Navigates to the selected item, unless a navigation is running: that one opens the selected item itself
    /// before it ends.
    /// </summary>
    private async Task TryNavigateToSelectedItemAsync()
    {
        if (!await _navigationLock.WaitAsync(0))
            return;

        try
        {
            await OpenSelectedItemAsync();
        }
        finally
        {
            _navigationLock.Release();
        }
    }

    /// <summary>
    /// Opens the selected item, and again as long as another one was selected in the meantime, so that the
    /// selection and the page on screen agree when the navigation ends. The navigation lock is held.
    /// </summary>
    private async Task OpenSelectedItemAsync()
    {
        while (!ReferenceEquals(SelectedItem, _currentPageItem) && await LeaveCurrentPageAsync())
            await OpenItemAsync(SelectedItem);
    }

    /// <summary>Asks the page on screen whether it can be left. If not, selects its item again.</summary>
    /// <returns><see langword="true"/> if the page can be left, or if there is none.</returns>
    private async Task<bool> LeaveCurrentPageAsync()
    {
        if (CurrentPage is null || await InvokeDisappearingAsync(CurrentPage))
            return true;

        SelectedItem = _currentPageItem;
        return false;
    }

    /// <summary>Creates and shows the page of a navigation item.</summary>
    /// <param name="item">The item, or <see langword="null"/> to show no page.</param>
    private async Task OpenItemAsync(NavigationItem? item)
    {
        _currentPageItem = item;

        try
        {
            CurrentPage = item is null ? null : PageFactory(item);
        }
        catch (Exception ex)
        {
            CurrentPage = null;
            OnNavigationFailed(ex, "PageFactory");
        }

        if (CurrentPage is not null)
            await InvokeAppearingAsync(CurrentPage, null);
    }

    /// <summary>
    /// Invokes the <see cref="INavigationViewModel.OnDisappearingAsync"/> method on the ViewModel if it implements the interface.
    /// </summary>
    /// <param name="page">The current page Control.</param>
    /// <returns><c>true</c> if navigation is allowed; otherwise, <c>false</c>.</returns>
    private async Task<bool> InvokeDisappearingAsync(Control page)
    {
        try
        {
            if (page.DataContext is INavigationViewModel nav)
                return await nav.OnDisappearingAsync();
            return true;
        }
        catch (Exception ex)
        {
            OnNavigationFailed(ex, "OnDisappearingAsync");
            return true;
        }
    }

    /// <summary>
    /// Invokes the <see cref="INavigationViewModel.OnAppearingAsync"/> method on the ViewModel if it implements the interface.
    /// </summary>
    /// <param name="page">The current page Control.</param>
    /// <param name="parameter">The parameter passed to the navigation request.</param>
    private async Task InvokeAppearingAsync(Control page, object? parameter)
    {
        try
        {
            if (page.DataContext is INavigationViewModel nav)
                await nav.OnAppearingAsync(parameter);
        }
        catch (Exception ex)
        {
            OnNavigationFailed(ex, "OnAppearingAsync");
        }
    }

    /// <summary>
    /// Writes a failure to Avalonia's log and raises <see cref="NavigationFailed"/>. The log keeps a trace of it
    /// in an application that does not listen to the event.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="phase">The phase it was thrown in.</param>
    private void OnNavigationFailed(Exception exception, string phase)
    {
        Logger.TryGet(LogEventLevel.Error, LogArea.Control)?.Log(this, "Navigation failed in {Phase}: {Exception}", phase, exception);
        NavigationFailed?.Invoke(this, new NavigationFailedEventArgs(exception, phase));
    }
}
