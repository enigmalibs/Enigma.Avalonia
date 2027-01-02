using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Avalonia.Desktop.Services;
using Xunit;
using static Enigma.Avalonia.Desktop.UnitTests.Controls.ShellProbe;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The shell window's regions: a menu bar, a navigation bar, a status bar and a right panel, each there
/// when the application sets it and absent otherwise, and the three hosts the services show through.
/// </summary>
public sealed class ShellWindowRegionTests
{
    /// <summary>The height of the title bar, which every region is below.</summary>
    private const double TitleBar = 44;

    /// <summary>Builds content of a fixed size, so its place can be told from its bounds.</summary>
    /// <param name="width">The width, or <see cref="double.NaN"/> to fill.</param>
    /// <param name="height">The height, or <see cref="double.NaN"/> to fill.</param>
    /// <returns>The content.</returns>
    private static Border Block(double width = double.NaN, double height = double.NaN) => new() { Width = width, Height = height };

    /// <summary>With no region set, the window is its title bar and its content, which takes all the rest.</summary>
    [AvaloniaFact]
    public void AWindowWithNoRegion_IsATitleBarAndItsContent()
    {
        Border content = Block();
        var window = Shown(new ShellWindow { Content = content });

        Assert.Equal(new Rect(0, TitleBar, Width, Height - TitleBar), Area(window, content));
        Assert.False(Part<ContentPresenter>(window, "PART_MenuBar").IsVisible);
        Assert.False(Part<ContentPresenter>(window, "PART_TitleBarMenu").IsVisible);
        Assert.False(Part<ContentPresenter>(window, "PART_NavigationBar").IsVisible);
        Assert.False(Part<ContentPresenter>(window, "PART_StatusBar").IsVisible);
        Assert.False(Part<Border>(window, "PART_RightPanel").IsVisible);
        Assert.False(Part<Button>(window, "PART_RightPanelToggleButton").IsVisible);
        window.Close();
    }

    /// <summary>By default the menu bar is a row of its own, across the window, right below the title bar.</summary>
    [AvaloniaFact]
    public void TheMenuBar_IsARowBelowTheTitleBar_ByDefault()
    {
        Menu menu = new() { Height = 30 };
        Border content = Block();
        var window = Shown(new ShellWindow { MenuBar = menu, Content = content });

        var row = Area(window, Part<ContentPresenter>(window, "PART_MenuBar"));

        Assert.Equal(ShellMenuBarPlacement.BelowTitleBar, window.MenuBarPlacement);
        Assert.Equal(TitleBar, row.Top);
        Assert.Equal(Width, row.Width);
        Assert.True(Area(window, menu).Top >= TitleBar);
        Assert.Equal(row.Bottom, Area(window, content).Top);
        Assert.Contains(":menu-below", window.Classes);
        Assert.Equal(default, Part<Border>(window, "PART_TitleBar").BorderThickness);
        window.Close();
    }

    /// <summary>Placed in the title bar, the menu is after the title and takes no row of its own.</summary>
    [AvaloniaFact]
    public void TheMenuBar_CanSitInTheTitleBar()
    {
        Menu menu = new() { Items = { new MenuItem { Header = "File" } } };
        Border content = Block();
        var window = Shown(new ShellWindow
        {
            Title = "Shell",
            MenuBar = menu,
            MenuBarPlacement = ShellMenuBarPlacement.InTitleBar,
            Content = content,
        });

        var area = Area(window, menu);

        Assert.True(area.Bottom <= TitleBar);
        Assert.True(area.Left >= Area(window, Part<TextBlock>(window, "PART_Title")).Right);
        Assert.False(Part<ContentPresenter>(window, "PART_MenuBar").IsVisible);
        Assert.Equal(TitleBar, Area(window, content).Top);
        Assert.Contains(":menu-in-title-bar", window.Classes);
        Assert.DoesNotContain(":menu-below", window.Classes);
        window.Close();
    }

    /// <summary>The menu moves between its two places while the window is shown, and goes when it is unset.</summary>
    [AvaloniaFact]
    public void TheMenuBar_MovesBetweenItsTwoPlaces_AndCanBeRemoved()
    {
        Menu menu = new() { Height = 30 };
        var window = Shown(new ShellWindow { MenuBar = menu });

        window.MenuBarPlacement = ShellMenuBarPlacement.InTitleBar;
        Settle(window);
        Assert.Same(menu, Part<ContentPresenter>(window, "PART_TitleBarMenu").Content);
        Assert.Null(Part<ContentPresenter>(window, "PART_MenuBar").Content);
        Assert.True(Area(window, menu).Bottom <= TitleBar);

        window.MenuBarPlacement = ShellMenuBarPlacement.BelowTitleBar;
        Settle(window);
        Assert.Same(menu, Part<ContentPresenter>(window, "PART_MenuBar").Content);
        Assert.Null(Part<ContentPresenter>(window, "PART_TitleBarMenu").Content);
        Assert.Equal(TitleBar, Area(window, Part<ContentPresenter>(window, "PART_MenuBar")).Top);

        window.MenuBar = null;
        Settle(window);
        Assert.False(Part<ContentPresenter>(window, "PART_MenuBar").IsVisible);
        Assert.DoesNotContain(":menu-below", window.Classes);
        Assert.Null(menu.GetVisualParent());
        window.Close();
    }

    /// <summary>
    /// A menu in the title bar keeps its presses: an entry without a sub-menu acts on the release and leaves the
    /// press unhandled, and a double-click on it must not maximize the window.
    /// </summary>
    [AvaloniaFact]
    public void AMenuInTheTitleBar_KeepsThePressesOnItsEntries()
    {
        var clicks = 0;
        MenuItem about = new() { Header = "About" };
        about.Click += (_, _) => clicks++;
        var window = Shown(new ShellWindow
        {
            MenuBar = new Menu { Items = { about } },
            MenuBarPlacement = ShellMenuBarPlacement.InTitleBar,
        });

        Press(window, about, times: 2);

        Assert.Equal(WindowState.Normal, window.WindowState);
        Assert.True(clicks > 0);
        window.Close();
    }

    /// <summary>
    /// A press in the popup of a title-bar menu is routed to the title bar through the menu; it is the menu's,
    /// and neither moves nor maximizes the window.
    /// </summary>
    [AvaloniaFact]
    public void AMenuInTheTitleBar_KeepsThePressesInItsPopups()
    {
        var clicks = 0;
        MenuItem open = new() { Header = "Open" };
        open.Click += (_, _) => clicks++;
        MenuItem file = new() { Header = "File", Items = { open } };
        var window = Shown(new ShellWindow
        {
            MenuBar = new Menu { Items = { file } },
            MenuBarPlacement = ShellMenuBarPlacement.InTitleBar,
        });

        file.Open();
        Settle(window);
        var root = TopLevel.GetTopLevel(open);
        Assert.NotNull(root);
        var point = open.TranslatePoint(new Point(open.Bounds.Width / 2, open.Bounds.Height / 2), root);
        Assert.NotNull(point);

        // Two presses in a row are a double-click, which is what would maximize the window.
        root.MouseDown(point.Value, MouseButton.Left);
        root.MouseDown(point.Value, MouseButton.Left);
        root.MouseUp(point.Value, MouseButton.Left);
        Settle(window);

        Assert.Equal(WindowState.Normal, window.WindowState);
        Assert.True(clicks > 0);
        window.Close();
    }

    /// <summary>The navigation bar sits on the side the application chose, and the content takes the rest.</summary>
    /// <param name="placement">The side.</param>
    [AvaloniaTheory]
    [InlineData(Dock.Left)]
    [InlineData(Dock.Right)]
    [InlineData(Dock.Top)]
    [InlineData(Dock.Bottom)]
    public void TheNavigationBar_SitsOnTheSideTheApplicationChose(Dock placement)
    {
        var navigation = placement is Dock.Left or Dock.Right ? Block(width: 80) : Block(height: 50);
        Border content = Block();
        var window = Shown(new ShellWindow { NavigationBar = navigation, NavigationBarPlacement = placement, Content = content });

        var bar = Area(window, navigation);
        var page = Area(window, content);

        switch (placement)
        {
            case Dock.Left:
                Assert.Equal(new Rect(0, TitleBar, 80, Height - TitleBar), bar);
                Assert.Equal(bar.Right, page.Left);
                break;
            case Dock.Right:
                Assert.Equal(new Rect(Width - 80, TitleBar, 80, Height - TitleBar), bar);
                Assert.Equal(bar.Left, page.Right);
                break;
            case Dock.Top:
                Assert.Equal(new Rect(0, TitleBar, Width, 50), bar);
                Assert.Equal(bar.Bottom, page.Top);
                break;
            default:
                Assert.Equal(new Rect(0, Height - 50, Width, 50), bar);
                Assert.Equal(bar.Top, page.Bottom);
                break;
        }

        window.Close();
    }

    /// <summary>The side can change while the window is shown.</summary>
    [AvaloniaFact]
    public void TheNavigationBar_ChangesSideAtRunTime()
    {
        Border navigation = Block(width: 80);
        var window = Shown(new ShellWindow { NavigationBar = navigation });
        Assert.Equal(0, Area(window, navigation).Left);

        window.NavigationBarPlacement = Dock.Right;
        Settle(window);

        Assert.Equal(Width, Area(window, navigation).Right);
        window.Close();
    }

    /// <summary>The status bar is the last row of the window, across it.</summary>
    [AvaloniaFact]
    public void TheStatusBar_IsTheLastRowOfTheWindow()
    {
        ShellStatusBar status = new();
        Border content = Block();
        var window = Shown(new ShellWindow { StatusBar = status, Content = content });

        var bar = Area(window, status);

        Assert.Equal(new Rect(0, Height - 26, Width, 26), bar);
        Assert.Equal(bar.Top, Area(window, content).Bottom);
        window.Close();
    }

    /// <summary>A right panel is closed until the application, or the user, opens it.</summary>
    [AvaloniaFact]
    public void TheRightPanel_IsClosedUntilItIsOpened()
    {
        Border content = Block();
        var window = Shown(new ShellWindow { RightPanel = new TextBlock { Text = "Details" }, Content = content });
        var panel = Part<Border>(window, "PART_RightPanel");

        Assert.False(window.IsRightPanelOpen);
        Assert.False(panel.IsVisible);
        Assert.Equal(Width, Area(window, content).Width);

        window.IsRightPanelOpen = true;
        Settle(window);

        Assert.True(panel.IsVisible);
        Assert.Equal(new Rect(Width - 320, TitleBar, 320, Height - TitleBar), Area(window, panel));
        Assert.Equal(Area(window, panel).Left, Area(window, content).Right);
        Assert.Contains(":right-panel-open", window.Classes);
        window.Close();
    }

    /// <summary>The panel has the width and the title the application gives it.</summary>
    [AvaloniaFact]
    public void TheRightPanel_HasTheWidthAndTheTitleTheApplicationSets()
    {
        TextBlock details = new() { Text = "Details" };
        var window = Shown(new ShellWindow
        {
            RightPanel = details,
            RightPanelTitle = "Properties",
            RightPanelWidth = 240,
            IsRightPanelOpen = true,
        });

        Assert.Equal(240d, Part<Border>(window, "PART_RightPanel").Bounds.Width);
        Assert.Equal("Properties", Part<TextBlock>(window, "PART_RightPanelTitle").Text);
        Assert.True(Area(window, details).Top >= Area(window, Part<TextBlock>(window, "PART_RightPanelTitle")).Bottom);
        window.Close();
    }

    /// <summary>The panel's own button closes it, and the button in the title bar opens and closes it.</summary>
    [AvaloniaFact]
    public void TheRightPanel_IsClosedByItsButton_AndToggledFromTheTitleBar()
    {
        var window = Shown(new ShellWindow { RightPanel = new TextBlock(), IsRightPanelOpen = true });
        Assert.True(Part<Button>(window, "PART_RightPanelToggleButton").IsVisible);

        ClickButton(window, "PART_RightPanelCloseButton");
        Assert.False(window.IsRightPanelOpen);
        Assert.False(Part<Border>(window, "PART_RightPanel").IsVisible);

        ClickButton(window, "PART_RightPanelToggleButton");
        Assert.True(window.IsRightPanelOpen);
        Assert.True(Part<Border>(window, "PART_RightPanel").IsVisible);

        ClickButton(window, "PART_RightPanelToggleButton");
        Assert.False(window.IsRightPanelOpen);
        window.Close();
    }

    /// <summary>The title bar has a button for the panel only while there is a panel, and only if the application wants one.</summary>
    [AvaloniaFact]
    public void TheRightPanelButton_IsThereOnlyWithAPanel_AndOnlyIfWanted()
    {
        var window = Shown(new ShellWindow { IsRightPanelOpen = true });
        var toggle = Part<Button>(window, "PART_RightPanelToggleButton");
        Assert.False(toggle.IsVisible);
        Assert.False(Part<Border>(window, "PART_RightPanel").IsVisible);

        window.RightPanel = new TextBlock();
        Settle(window);
        Assert.True(toggle.IsVisible);
        Assert.True(Part<Border>(window, "PART_RightPanel").IsVisible);

        window.IsRightPanelToggleVisible = false;
        Settle(window);
        Assert.False(toggle.IsVisible);

        window.RightPanel = null;
        Settle(window);
        Assert.False(Part<Border>(window, "PART_RightPanel").IsVisible);
        Assert.DoesNotContain(":right-panel", window.Classes);
        window.Close();
    }

    /// <summary>A binding on <see cref="ShellWindow.IsRightPanelOpen"/> is two-way, and the two buttons keep it.</summary>
    [AvaloniaFact]
    public void ABindingOnTheRightPanelsState_FollowsTheButtons()
    {
        PanelState state = new() { IsOpen = true };
        ShellWindow window = new() { RightPanel = new TextBlock(), DataContext = state };
        window.Bind(ShellWindow.IsRightPanelOpenProperty, new Binding(nameof(PanelState.IsOpen)));
        Shown(window);
        Assert.True(window.IsRightPanelOpen);

        ClickButton(window, "PART_RightPanelCloseButton");
        Assert.False(state.IsOpen);

        ClickButton(window, "PART_RightPanelToggleButton");
        Assert.True(state.IsOpen);

        state.IsOpen = false;
        Settle(window);
        Assert.False(window.IsRightPanelOpen);
        window.Close();
    }

    /// <summary>Each region is there without any of the others.</summary>
    /// <param name="region">The one region that is set.</param>
    [AvaloniaTheory]
    [InlineData("PART_MenuBar")]
    [InlineData("PART_NavigationBar")]
    [InlineData("PART_StatusBar")]
    [InlineData("PART_RightPanel")]
    public void EachRegion_IsThereWithoutTheOthers(string region)
    {
        ShellWindow window = new() { Content = Block() };
        switch (region)
        {
            case "PART_MenuBar": window.MenuBar = new Menu { Height = 30 }; break;
            case "PART_NavigationBar": window.NavigationBar = Block(width: 80); break;
            case "PART_StatusBar": window.StatusBar = new ShellStatusBar(); break;
            default: window.RightPanel = new TextBlock(); window.IsRightPanelOpen = true; break;
        }

        Shown(window);

        string[] regions = ["PART_MenuBar", "PART_NavigationBar", "PART_StatusBar", "PART_RightPanel"];
        Assert.All(regions, name => Assert.Equal(name == region, Part<Control>(window, name).IsVisible));
        window.Close();
    }

    /// <summary>What sits in a region sees the window's data context and the window's resources.</summary>
    [AvaloniaFact]
    public void EveryRegion_InheritsTheWindowsDataContextAndResources()
    {
        Menu menu = new();
        Border navigation = Block(width: 80);
        ShellStatusBar status = new();
        TextBlock panel = new();
        ShellWindow window = new()
        {
            DataContext = "context",
            MenuBar = menu,
            NavigationBar = navigation,
            StatusBar = status,
            RightPanel = panel,
            IsRightPanelOpen = true,
        };
        window.Resources["Greeting"] = "hello";
        Shown(window);

        Assert.All(new Control[] { menu, navigation, status, panel }, region =>
        {
            Assert.Equal("context", region.DataContext);
            Assert.True(region.TryFindResource("Greeting", out var found));
            Assert.Equal("hello", found);
        });
        window.Close();
    }

    /// <summary>The three hosts exist as soon as the window does: a service takes them before the window is shown.</summary>
    [AvaloniaFact]
    public void TheThreeHosts_ExistBeforeTheWindowIsShown()
    {
        ShellWindow window = new();

        Assert.NotNull(window.DialogHost);
        Assert.NotNull(window.OverlayHost);
        Assert.NotNull(window.InfoBarHost);
        Assert.False(window.DialogHost.IsOpen);
        Assert.False(window.OverlayHost.IsOpen);
        Assert.False(window.InfoBarHost.IsOpen);
        window.Close();
    }

    /// <summary>The hosts cover everything below the title bar, the menu bar and the status bar included, and not the title bar.</summary>
    /// <param name="part">The host's place in the template.</param>
    [AvaloniaTheory]
    [InlineData("PART_DialogHost")]
    [InlineData("PART_OverlayHost")]
    [InlineData("PART_InfoBarHost")]
    public void EachHost_CoversEverythingBelowTheTitleBar(string part)
    {
        var window = Shown(new ShellWindow { MenuBar = new Menu { Height = 30 }, StatusBar = new ShellStatusBar() });

        Assert.Equal(new Rect(0, TitleBar, Width, Height - TitleBar), Area(window, Part<ContentPresenter>(window, part)));
        window.Close();
    }

    /// <summary>A dialog shown through the service appears in the shell, with no host in the application's markup.</summary>
    [AvaloniaFact]
    public async Task ADialogShownThroughTheService_AppearsInTheShell()
    {
        ShellWindow window = new() { Content = Block() };
        ContentDialogService dialogs = new();
        dialogs.RegisterHost(window.DialogHost);
        Shown(window);

        var pending = dialogs.ShowMessageAsync("Delete?", "This cannot be undone.");
        Settle(window);

        Assert.True(window.DialogHost.IsOpen);
        Assert.Contains(window.DialogHost, window.GetVisualDescendants());
        Assert.Equal(new Rect(0, TitleBar, Width, Height - TitleBar), Area(window, window.DialogHost));

        await dialogs.HideAsync();
        await pending;
        Assert.False(window.DialogHost.IsOpen);
        window.Close();
    }

    /// <summary>An overlay and an info bar shown through their services appear in the shell too.</summary>
    [AvaloniaFact]
    public async Task AnOverlayAndAnInfoBarShownThroughTheirServices_AppearInTheShell()
    {
        ShellWindow window = new() { Content = Block() };
        OverlayService overlays = new();
        InfoBarService infoBars = new();
        overlays.RegisterHost(window.OverlayHost);
        infoBars.RegisterHost(window.InfoBarHost);
        Shown(window);

        TextBlock busy = new() { Text = "Working…" };
        var overlay = overlays.ShowAsync(busy);
        var infoBar = infoBars.ShowAsync(bar => bar.Title = "Saved");
        Settle(window);

        Assert.True(window.OverlayHost.IsOpen);
        Assert.Contains(busy, window.GetVisualDescendants());
        Assert.True(window.InfoBarHost.IsOpen);
        Assert.Contains(window.InfoBarHost, window.GetVisualDescendants());
        Assert.True(Area(window, window.InfoBarHost).Top >= TitleBar);

        await overlays.HideAsync();
        await infoBars.HideAsync();
        await overlay;
        await infoBar;
        window.Close();
    }

    /// <summary>
    /// While a dialog or an overlay is open, what the application put in the title bar is disabled; the window's
    /// own buttons are not. An info bar disables nothing.
    /// </summary>
    [AvaloniaFact]
    public void WhileADialogOrAnOverlayIsOpen_TheApplicationsTitleBarItemsWait()
    {
        Button leading = new() { Content = "Search" };
        Button trailing = new() { Content = "Account" };
        Menu menu = new();
        var window = Shown(new ShellWindow
        {
            TitleBarLeadingContent = leading,
            TitleBarTrailingContent = trailing,
            MenuBar = menu,
            MenuBarPlacement = ShellMenuBarPlacement.InTitleBar,
            RightPanel = new TextBlock(),
        });
        Control[] waiting = [leading, trailing, menu, Part<Button>(window, "PART_RightPanelToggleButton")];

        window.InfoBarHost.IsOpen = true;
        Settle(window);
        Assert.DoesNotContain(":modal", window.Classes);
        Assert.All(waiting, control => Assert.True(control.IsEffectivelyEnabled));

        window.DialogHost.IsOpen = true;
        Settle(window);
        Assert.Contains(":modal", window.Classes);
        Assert.All(waiting, control => Assert.False(control.IsEffectivelyEnabled));
        Assert.True(Part<Button>(window, "PART_CloseButton").IsEffectivelyEnabled);
        Assert.True(Part<Button>(window, "PART_MaximizeButton").IsEffectivelyEnabled);

        window.DialogHost.IsOpen = false;
        window.OverlayHost.IsOpen = true;
        Settle(window);
        Assert.Contains(":modal", window.Classes);

        window.OverlayHost.IsOpen = false;
        Settle(window);
        Assert.DoesNotContain(":modal", window.Classes);
        Assert.All(waiting, control => Assert.True(control.IsEffectivelyEnabled));
        window.Close();
    }

    /// <summary>
    /// Another template takes the menu bar and the hosts over, and the theme's own template takes them back: a
    /// control has one parent, and each leaves the old place before it takes the new one.
    /// </summary>
    [AvaloniaFact]
    public void ApplyingATemplateAgain_MovesTheMenuBarAndTheHosts()
    {
        Menu menu = new() { Height = 30 };
        Border navigation = Block(width: 80);
        var window = Shown(new ShellWindow { MenuBar = menu, NavigationBar = navigation, RightPanel = new TextBlock(), IsRightPanelOpen = true });
        var themed = window.Template;

        window.Template = new FuncControlTemplate<ShellWindow>((_, scope) => new StackPanel
        {
            Children =
            {
                new ContentPresenter { Name = "PART_MenuBar" }.RegisterInNameScope(scope),
                new ContentPresenter { Name = "PART_DialogHost" }.RegisterInNameScope(scope),
                new ContentPresenter { Name = "PART_OverlayHost" }.RegisterInNameScope(scope),
                new ContentPresenter { Name = "PART_InfoBarHost" }.RegisterInNameScope(scope),
            },
        });
        Settle(window);

        Assert.Same(menu, Part<ContentPresenter>(window, "PART_MenuBar").Content);
        Assert.Same(window.DialogHost, Part<ContentPresenter>(window, "PART_DialogHost").Content);

        window.Template = themed;
        Settle(window);

        Assert.Same(menu, Part<ContentPresenter>(window, "PART_MenuBar").Content);
        Assert.Same(window.DialogHost, Part<ContentPresenter>(window, "PART_DialogHost").Content);
        Assert.Same(window.OverlayHost, Part<ContentPresenter>(window, "PART_OverlayHost").Content);
        Assert.Same(window.InfoBarHost, Part<ContentPresenter>(window, "PART_InfoBarHost").Content);
        Assert.Equal(0, Area(window, navigation).Left);
        Assert.True(Part<Border>(window, "PART_RightPanel").IsVisible);
        window.Close();
    }

    /// <summary>A view model's flag a right panel's state is bound to.</summary>
    private sealed class PanelState : ObservableObject
    {
        /// <summary>Gets or sets a value indicating whether the panel is open.</summary>
        public bool IsOpen { get; set => SetProperty(ref field, value); }
    }
}
