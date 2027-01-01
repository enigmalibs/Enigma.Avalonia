using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Avalonia.Desktop.Showcase.LookLab;
using Enigma.Avalonia.Desktop.Showcase.Services;
using Enigma.Avalonia.Desktop.Showcase.Views;
using Enigma.Icons.Avalonia;
using Enigma.Icons.Phosphor;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>Backs the main window: the page catalogue, the <i>About</i> dialog, and the question before closing.</summary>
/// <remarks>
/// The window's own ViewModel owns the page catalogue because the navigation rail is the shell, not a
/// page. Each entry carries the View type and the ViewModel type; <see cref="IPageFactory"/> creates the
/// page from them when the rail selection changes, so a page is never constructed here.
/// </remarks>
public class MainWindowViewModel : ObservableObject
{
    /// <summary>Asks before the window closes.</summary>
    private readonly IContentDialogService _dialogService;

    /// <summary>Records why the question could not be asked.</summary>
    private readonly ILogger<MainWindowViewModel> _logger;

    /// <summary>
    /// The page catalogue by configuration key. <see cref="NavigationItem"/> has no key of its own —
    /// it is a control — so the showcase keeps this map to resolve
    /// <see cref="ShowcaseOptions.InitialPage"/> to an item.
    /// </summary>
    private readonly Dictionary<string, NavigationItem> _pagesByKey = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Initializes a new instance of the <see cref="MainWindowViewModel"/> class.</summary>
    /// <param name="pageFactory">Creates the page of the selected rail entry.</param>
    /// <param name="navigation">The navigation service driving the rail and the content area.</param>
    /// <param name="dialogService">The content dialog service, which asks before the window closes.</param>
    /// <param name="shell">What the pages change about the window while the application runs.</param>
    /// <param name="options">The showcase settings bound from <c>appsettings.json</c>.</param>
    /// <param name="logger">The logger.</param>
    public MainWindowViewModel(
        IPageFactory pageFactory,
        INavigationService navigation,
        IContentDialogService dialogService,
        ShellSettings shell,
        IOptions<ShowcaseOptions> options,
        ILogger<MainWindowViewModel> logger)
    {
        Navigation = navigation;
        Shell = shell;
        _dialogService = dialogService;
        _logger = logger;

        var settings = options.Value;
        Title = settings.Title;
        AboutCommand = new AsyncRelayCommand(OnAboutAsync);

        Navigation.PageFactory = item => pageFactory.Create(item.PageType, item.PageViewModelType);

        // Rail order is registration order. Each phase of the showcase appends its pages here; the
        // page's View and ViewModel must also be registered in AddPagesAndViewModels().
        AddPage("home", "Home", PhosphorIcon.House, typeof(HomePageView), typeof(HomePageViewModel));
        AddPage("base-controls", "Base Controls", PhosphorIcon.SquaresFour, typeof(BaseControlsPageView), typeof(BaseControlsPageViewModel));
        AddPage("editors", "Editors", PhosphorIcon.PencilSimple, typeof(EditorsTestingPageView), typeof(EditorsTestingPageViewModel));
        AddPage("dialogs", "Dialogs", PhosphorIcon.Files, typeof(DialogsTestingPageView), typeof(DialogsTestingPageViewModel));
        AddPage("services", "Services", PhosphorIcon.ChatCircleText, typeof(ServicesTestingPageView), typeof(ServicesTestingPageViewModel));
        AddPage("ribbon", "Ribbon", PhosphorIcon.Toolbox, typeof(RibbonTestingPageView), typeof(RibbonTestingPageViewModel));
        AddPage("docking", "Docking", PhosphorIcon.SquareSplitHorizontal, typeof(DockingTestingPageView), typeof(DockingTestingPageViewModel));
        AddPage("navigation", "Navigation", PhosphorIcon.Compass, typeof(NavigationDemoPageView), typeof(NavigationDemoPageViewModel));
        AddPage("shell", "Shell", PhosphorIcon.AppWindow, typeof(ShellDemoPageView), typeof(ShellDemoPageViewModel));
        // "Collections", not "CollectionView": the rail is narrow and wraps on whitespace, so a
        // fourteen-character single word breaks mid-word. The page's own heading names the type.
        AddPage("collection-view", "Collections", PhosphorIcon.Funnel, typeof(CollectionViewPageView), typeof(CollectionViewPageViewModel));
        AddPage("charts", "Charts", PhosphorIcon.ChartLine, typeof(ChartsPageView), typeof(ChartsPageViewModel));

        // Temporary (FEATURE-AA4E): restyling suggestions to choose from. Goes with the LookLab folder.
        AddPage("look-lab", "Look lab", PhosphorIcon.Swatches, typeof(LookLabPageView), typeof(LookLabPageViewModel));

        // The footer item, and the last one registered: the rail draws FooterItems pinned to the
        // bottom, so its position here only decides the key map's order, not where it appears.
        AddPage("settings", "Settings", PhosphorIcon.Gear, typeof(SettingsPageView), typeof(SettingsPageViewModel), footer: true);

        NavigateToInitialPage(settings.InitialPage);
    }

    /// <summary>Gets the navigation service, which the window's rail and content follow.</summary>
    public INavigationService Navigation { get; }

    /// <summary>Gets what the pages change about the window while the application runs.</summary>
    public ShellSettings Shell { get; }

    /// <summary>Gets the window title, from <see cref="ShowcaseOptions.Title"/>.</summary>
    public string Title { get; }

    /// <summary>Gets the version of the control library, as <c>major.minor.patch</c>.</summary>
    public string LibraryVersion { get; } = typeof(NavigationItem).Assembly.GetName().Version?.ToString(3) ?? "?";

    /// <summary>Gets the command showing what the application is, from the title bar and from the menu.</summary>
    public AsyncRelayCommand AboutCommand { get; }

    /// <summary>Asks the user whether the window may close.</summary>
    /// <returns><see langword="true"/> to close it.</returns>
    public async Task<bool> ConfirmCloseAsync()
    {
        try
        {
            var result = await _dialogService.ShowAsync(dialog =>
            {
                dialog.Title = "Quit the showcase";
                dialog.Content = "Are you sure you want to leave?";
                dialog.PrimaryButtonText = "Leave";
                dialog.CloseButtonText = "Cancel";
            });

            return result == DialogResult.Primary;
        }
        catch (Exception exception)
        {
            // A question that cannot be asked must not keep the window open.
            _logger.LogError(exception, "The close confirmation could not be shown");
            return true;
        }
    }

    /// <summary>Shows what the application is.</summary>
    /// <returns>A task that completes when the dialog closes.</returns>
    private Task OnAboutAsync() => _dialogService.ShowMessageAsync(
        "Enigma.Avalonia.Desktop",
        $"The showcase of the control library, version {LibraryVersion}. This window is a ShellWindow: its title bar, menu, navigation rail, status bar and right panel are the shell's regions.",
        "Close");

    /// <summary>Adds a page to the navigation rail and to the key map.</summary>
    /// <param name="key">The <c>appsettings.json</c> key for the page.</param>
    /// <param name="header">The label shown in the rail.</param>
    /// <param name="icon">The Phosphor glyph shown in the rail.</param>
    /// <param name="pageType">The page's View type, resolved as a transient.</param>
    /// <param name="viewModelType">The page's ViewModel type, resolved as a singleton.</param>
    /// <param name="footer">Whether the item belongs to the rail's footer rather than its main list.</param>
    private void AddPage(
        string key,
        string header,
        PhosphorIcon icon,
        Type pageType,
        Type viewModelType,
        bool footer = false)
    {
        var item = new NavigationItem
        {
            Header = header,
            IconData = PhosphorIconSet.Instance.GetGlyph(icon, PhosphorWeight.Regular).ToGeometry(),
            PageType = pageType,
            PageViewModelType = viewModelType,
        };

        (footer ? Navigation.FooterItems : Navigation.Items).Add(item);
        _pagesByKey[key] = item;
    }

    /// <summary>Opens the configured startup page, falling back to the first item in the rail.</summary>
    /// <param name="key">The configured page key.</param>
    private void NavigateToInitialPage(string key)
    {
        if (!_pagesByKey.TryGetValue(key, out var item) && Navigation.Items.Count > 0)
            item = Navigation.Items[0];

        // Assigning SelectedItem runs the page factory and highlights the rail entry in one step; it
        // completes synchronously here because nothing is on screen yet to veto the navigation.
        if (item is not null)
            Navigation.SelectedItem = item;
    }
}
