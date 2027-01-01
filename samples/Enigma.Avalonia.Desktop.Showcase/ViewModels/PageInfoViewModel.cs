using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Services;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>
/// Says which page is on screen and where its source is: what the window's right panel, its title bar and
/// its status bar show.
/// </summary>
/// <remarks>
/// It follows the navigation service and lives as long as it does: both are singletons.
/// </remarks>
public class PageInfoViewModel : ObservableObject
{
    /// <summary>The navigation service, whose current page this describes.</summary>
    private readonly INavigationService _navigation;

    /// <summary>Initializes a new instance of the <see cref="PageInfoViewModel"/> class.</summary>
    /// <param name="navigation">The navigation service.</param>
    public PageInfoViewModel(INavigationService navigation)
    {
        _navigation = navigation;

        // The interface has no change event; the library's service raises property changes.
        if (navigation is INotifyPropertyChanged notifier)
            notifier.PropertyChanged += OnNavigationChanged;

        Refresh();
    }

    /// <summary>Gets the title of the page on screen.</summary>
    public string Title { get; private set => SetProperty(ref field, value); } = string.Empty;

    /// <summary>Gets the name of the page's View type.</summary>
    public string ViewType { get; private set => SetProperty(ref field, value); } = string.Empty;

    /// <summary>Gets the name of the page's ViewModel type.</summary>
    public string ViewModelType { get; private set => SetProperty(ref field, value); } = string.Empty;

    /// <summary>Follows the navigation service.</summary>
    /// <param name="sender">The navigation service.</param>
    /// <param name="e">The name of the property that changed.</param>
    private void OnNavigationChanged(object? sender, PropertyChangedEventArgs e) => Refresh();

    /// <summary>Reads the page on screen from the navigation service.</summary>
    private void Refresh()
    {
        var page = _navigation.CurrentPage;

        Title = _navigation.SelectedItem?.Header ?? (page is null ? "No page" : "Unlisted page");
        ViewType = page?.GetType().Name ?? "—";
        ViewModelType = page?.DataContext?.GetType().Name ?? "—";
    }
}
