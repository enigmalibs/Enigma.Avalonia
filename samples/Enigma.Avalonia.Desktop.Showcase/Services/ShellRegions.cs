using System.ComponentModel;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Avalonia.Desktop.Showcase.ViewModels;
using Enigma.Avalonia.Desktop.Showcase.Views;

namespace Enigma.Avalonia.Desktop.Showcase.Services;

/// <summary>
/// Fills the four regions of the main window — menu bar, navigation bar, status bar, right panel — and keeps
/// them in step with <see cref="ShellSettings"/> while the application runs.
/// </summary>
/// <remarks>
/// <para>
/// <c>App.axaml.cs</c> hands the four <c>Configure…</c> methods to the shell's four <c>Add…</c> methods, then
/// calls <see cref="Follow"/>. An application whose shell never changes needs only the first half.
/// </para>
/// <para>
/// It takes the main window's ViewModel, and not only for its <i>About</i> command: that ViewModel fills
/// the page catalogue the <i>Go</i> menu lists, so it has to exist first.
/// </para>
/// <para>
/// A region is taken away by setting the window's property to <see langword="null"/> and brought back by
/// setting it again: the regions are properties of the window, and the <c>Add…</c> methods are shortcuts
/// that fill them.
/// </para>
/// </remarks>
public class ShellRegions
{
    /// <summary>What the pages change about the window.</summary>
    private readonly ShellSettings _settings;

    /// <summary>The navigation service the rail and the <i>Go</i> menu drive.</summary>
    private readonly INavigationService _navigation;

    /// <summary>The main window's ViewModel, whose <i>About</i> command the menu runs.</summary>
    private readonly MainWindowViewModel _main;

    /// <summary>Creates the content of the right panel.</summary>
    private readonly IPageFactory _pageFactory;

    /// <summary>Says which page is on screen.</summary>
    private readonly PageInfoViewModel _pageInfo;

    /// <summary>The window, once <see cref="Follow"/> has been called.</summary>
    private ShellWindow? _window;

    /// <summary>The menu bar, kept to bring it back after it was taken away.</summary>
    private Menu? _menu;

    /// <summary>The navigation rail.</summary>
    private NavigationView? _rail;

    /// <summary>The status bar, kept to bring it back after it was taken away.</summary>
    private ShellStatusBar? _statusBar;

    /// <summary>The text of the status bar that names the page on screen.</summary>
    private TextBlock? _statusPage;

    /// <summary>The content of the right panel, kept to bring it back after it was taken away.</summary>
    private Control? _panel;

    /// <summary>Initializes a new instance of the <see cref="ShellRegions"/> class.</summary>
    /// <param name="settings">What the pages change about the window.</param>
    /// <param name="navigation">The navigation service.</param>
    /// <param name="main">The main window's ViewModel.</param>
    /// <param name="pageFactory">Creates the content of the right panel.</param>
    /// <param name="pageInfo">Says which page is on screen.</param>
    public ShellRegions(
        ShellSettings settings,
        INavigationService navigation,
        MainWindowViewModel main,
        IPageFactory pageFactory,
        PageInfoViewModel pageInfo)
    {
        _settings = settings;
        _navigation = navigation;
        _main = main;
        _pageFactory = pageFactory;
        _pageInfo = pageInfo;
    }

    /// <summary>Fills the menu bar: <i>File</i>, <i>View</i>, <i>Go</i> and <i>Help</i>.</summary>
    /// <param name="menu">The options of <c>AddTopMenuBar</c>.</param>
    public void ConfigureMenuBar(ShellMenuBarOptions menu)
    {
        menu.Placement = _settings.MenuBarPlacement;

        menu.Items.Add(new MenuItem
        {
            Header = "_File",
            Items = { new MenuItem { Header = "E_xit", Command = new RelayCommand(() => _window?.Close()) } },
        });

        menu.Items.Add(new MenuItem
        {
            Header = "_View",
            Items =
            {
                new MenuItem { Header = "_Side panel", Command = new RelayCommand(() => _settings.IsRightPanelOpen = !_settings.IsRightPanelOpen) },
                new MenuItem { Header = "Status _bar", Command = new RelayCommand(() => _settings.IsStatusBarVisible = !_settings.IsStatusBarVisible) },
            },
        });

        // One entry per page: the menu drives the same navigation service as the rail.
        MenuItem go = new() { Header = "_Go" };
        foreach (var item in _navigation.Items) go.Items.Add(GoTo(item));
        if (_navigation.FooterItems.Count > 0) go.Items.Add(new Separator());
        foreach (var item in _navigation.FooterItems) go.Items.Add(GoTo(item));
        menu.Items.Add(go);

        menu.Items.Add(new MenuItem
        {
            Header = "_Help",
            Items = { new MenuItem { Header = "_About", Command = _main.AboutCommand } },
        });

        _menu = menu.Menu;
    }

    /// <summary>Hands the rail to the navigation service, on the side and in the mode the settings say.</summary>
    /// <param name="navigation">The options of <c>AddNavigationBar</c>.</param>
    public void ConfigureNavigationBar(ShellNavigationBarOptions navigation)
    {
        navigation.Service = _navigation;
        navigation.Placement = _settings.NavigationBarPlacement;
        navigation.DisplayMode = _settings.NavigationDisplayMode;

        _rail = navigation.View;
    }

    /// <summary>Fills the status bar: the page on screen on the left, the library's version on the right.</summary>
    /// <param name="status">The options of <c>AddStatusBar</c>.</param>
    public void ConfigureStatusBar(ShellStatusBarOptions status)
    {
        _statusPage = status.AddText(_pageInfo.Title);
        status.AddText($"Enigma.Avalonia.Desktop {_main.LibraryVersion}", right: true);

        _statusBar = status.StatusBar;
    }

    /// <summary>Gives the right panel its content, and opens it if the settings say so.</summary>
    /// <param name="panel">The options of <c>AddRightPanel</c>.</param>
    public void ConfigureRightPanel(ShellRightPanelOptions panel)
    {
        _panel = _pageFactory.Create(typeof(PageInfoPanelView), typeof(PageInfoViewModel));

        panel.Title = "This page";
        panel.Content = _panel;
        panel.IsOpen = _settings.IsRightPanelOpen;
    }

    /// <summary>From now on, applies every change of the settings to the window.</summary>
    /// <param name="window">The main window, its regions already added.</param>
    public void Follow(ShellWindow window)
    {
        _window = window;

        ApplyRegions();
        _settings.PropertyChanged += OnSettingsChanged;
        _pageInfo.PropertyChanged += OnPageInfoChanged;
    }

    /// <summary>Creates the entry of the <i>Go</i> menu that opens a page.</summary>
    /// <param name="item">The page's entry in the rail.</param>
    /// <returns>The menu entry.</returns>
    private MenuItem GoTo(NavigationItem item) => new()
    {
        Header = item.Header,
        Command = new RelayCommand(() => _navigation.SelectedItem = item),
    };

    /// <summary>Gives the window the regions, the places and the mode the settings say.</summary>
    private void ApplyRegions()
    {
        if (_window is null) return;

        _window.MenuBarPlacement = _settings.MenuBarPlacement;
        _window.MenuBar = _settings.IsMenuBarVisible ? _menu : null;
        _window.NavigationBarPlacement = _settings.NavigationBarPlacement;
        _window.StatusBar = _settings.IsStatusBarVisible ? _statusBar : null;
        _window.RightPanel = _settings.HasRightPanel ? _panel : null;

        if (_rail is not null) _rail.DisplayMode = _settings.NavigationDisplayMode;
    }

    /// <summary>Applies a change of the settings to the window.</summary>
    /// <param name="sender">The settings.</param>
    /// <param name="e">The name of the property that changed.</param>
    private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e) => ApplyRegions();

    /// <summary>Names the page on screen in the status bar.</summary>
    /// <param name="sender">The page information.</param>
    /// <param name="e">The name of the property that changed.</param>
    private void OnPageInfoChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_statusPage is not null) _statusPage.Text = _pageInfo.Title;
    }
}
