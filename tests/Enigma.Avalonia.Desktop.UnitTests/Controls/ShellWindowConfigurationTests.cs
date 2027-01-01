using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;
using static Enigma.Avalonia.Desktop.UnitTests.Controls.ShellProbe;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The four lines an application configures its shell with: <c>AddTopMenuBar</c>, <c>AddNavigationBar</c>,
/// <c>AddStatusBar</c> and <c>AddRightPanel</c>.
/// </summary>
public sealed class ShellWindowConfigurationTests
{
    /// <summary>The four lines compile, chain, and give a window with its four regions.</summary>
    [AvaloniaFact]
    public void TheFourLines_GiveAWorkingShell()
    {
        ShellWindow window = new() { Title = "Shell", Content = new Border() };

        var returned = window
            .AddTopMenuBar(menu => menu.Items.Add(new MenuItem { Header = "_File" }))
            .AddNavigationBar(navigation => navigation.View.Items = [new NavigationItem { Header = "Home" }])
            .AddStatusBar(status => status.AddText("Ready"))
            .AddRightPanel(panel =>
            {
                panel.Content = new TextBlock { Text = "Details" };
                panel.IsOpen = true;
            });
        Shown(window);

        Assert.Same(window, returned);
        string[] regions = ["PART_MenuBar", "PART_NavigationBar", "PART_StatusBar", "PART_RightPanel"];
        Assert.All(regions, name => Assert.True(Part<Control>(window, name).IsVisible));
        window.Close();
    }

    /// <summary>The menu the options carry is the window's, with its entries, in the place the options name.</summary>
    /// <param name="placement">The place.</param>
    [AvaloniaTheory]
    [InlineData(ShellMenuBarPlacement.BelowTitleBar)]
    [InlineData(ShellMenuBarPlacement.InTitleBar)]
    public void AddTopMenuBar_ShowsTheMenuWhereTheOptionsSay(ShellMenuBarPlacement placement)
    {
        Menu? configured = null;
        ShellWindow window = new();

        window.AddTopMenuBar(menu =>
        {
            configured = menu.Menu;
            menu.Items.Add(new MenuItem { Header = "_File" });
            menu.Items.Add(new MenuItem { Header = "_Edit" });
            menu.Placement = placement;
        });
        Shown(window);

        Assert.Same(configured, window.MenuBar);
        Assert.Equal(placement, window.MenuBarPlacement);
        Assert.Equal(2, Assert.IsType<Menu>(window.MenuBar).Items.Count);
        var place = placement == ShellMenuBarPlacement.InTitleBar ? "PART_TitleBarMenu" : "PART_MenuBar";
        Assert.Same(configured, Part<ContentPresenter>(window, place).Content);
        window.Close();
    }

    /// <summary>
    /// The rail sits on the side the options name, lies down at the top and at the bottom, and draws its
    /// separator towards the content.
    /// </summary>
    /// <param name="placement">The side.</param>
    /// <param name="orientation">The orientation that fits it.</param>
    /// <param name="left">The separator's thickness on the left.</param>
    /// <param name="top">The separator's thickness at the top.</param>
    /// <param name="right">The separator's thickness on the right.</param>
    /// <param name="bottom">The separator's thickness at the bottom.</param>
    [AvaloniaTheory]
    [InlineData(Dock.Left, NavigationOrientation.Vertical, 0, 0, 2, 0)]
    [InlineData(Dock.Right, NavigationOrientation.Vertical, 2, 0, 0, 0)]
    [InlineData(Dock.Top, NavigationOrientation.Horizontal, 0, 0, 0, 2)]
    [InlineData(Dock.Bottom, NavigationOrientation.Horizontal, 0, 2, 0, 0)]
    public void AddNavigationBar_ShapesTheRailForItsSide(Dock placement, NavigationOrientation orientation, double left, double top, double right, double bottom)
    {
        ShellWindow window = new() { Content = new Border() };

        window.AddNavigationBar(navigation =>
        {
            navigation.Placement = placement;
            navigation.View.Items = [new NavigationItem { Header = "Home" }];
        });
        Shown(window);

        var rail = Assert.IsType<NavigationView>(window.NavigationBar);
        Assert.Equal(placement, window.NavigationBarPlacement);
        Assert.Equal(orientation, rail.Orientation);
        Assert.Equal(new Thickness(left, top, right, bottom), rail.BorderThickness);
        Assert.Equal(rail.BorderThickness, RailBorder(rail).BorderThickness);
        window.Close();
    }

    /// <summary>The shortcuts of the options are the rail's own properties.</summary>
    [AvaloniaFact]
    public void AddNavigationBar_AppliesTheShortcutsToTheRail()
    {
        TextBlock logo = new() { Text = "◆" };
        ShellWindow window = new();

        window.AddNavigationBar(navigation =>
        {
            navigation.DisplayMode = NavigationDisplayMode.SmallIconWithTitleBeside;
            navigation.PaneSize = 180;
            navigation.Logo = logo;
        });
        Shown(window);

        var rail = Assert.IsType<NavigationView>(window.NavigationBar);
        Assert.Equal(NavigationDisplayMode.SmallIconWithTitleBeside, rail.DisplayMode);
        Assert.Equal(180d, rail.Bounds.Width);
        Assert.Same(logo, rail.Logo);
        window.Close();
    }

    /// <summary>Left unset, the rail's size is the theme's for its display mode, not a value the options froze.</summary>
    [AvaloniaFact]
    public void AddNavigationBar_LeavesTheSizeToTheTheme_WhenItIsNotSet()
    {
        ShellWindow window = new();

        window.AddNavigationBar(navigation => navigation.DisplayMode = NavigationDisplayMode.SmallIconWithTooltip);
        Shown(window);

        Assert.Equal(44d, Assert.IsType<NavigationView>(window.NavigationBar).Bounds.Width);
        window.Close();
    }

    /// <summary>A rail added with the method keeps following the side while the window is shown.</summary>
    [AvaloniaFact]
    public void ARailAddedWithTheMethod_FollowsTheSideAfterwards()
    {
        ShellWindow window = new() { Content = new Border() };
        window.AddNavigationBar(_ => { });
        Shown(window);
        var rail = Assert.IsType<NavigationView>(window.NavigationBar);

        window.NavigationBarPlacement = Dock.Top;
        Settle(window);

        Assert.Equal(NavigationOrientation.Horizontal, rail.Orientation);
        Assert.Equal(new Thickness(0, 0, 0, 2), rail.BorderThickness);

        window.NavigationBarPlacement = Dock.Right;
        Settle(window);

        Assert.Equal(NavigationOrientation.Vertical, rail.Orientation);
        Assert.Equal(new Thickness(2, 0, 0, 0), rail.BorderThickness);
        Assert.Equal(Width, Area(window, rail).Right);
        window.Close();
    }

    /// <summary>A rail the application sets through the property is placed, and otherwise left as it is.</summary>
    [AvaloniaFact]
    public void ARailSetThroughTheProperty_IsLeftAsItIs()
    {
        NavigationView rail = new();
        var window = Shown(new ShellWindow { NavigationBar = rail, NavigationBarPlacement = Dock.Top });

        Assert.Equal(NavigationOrientation.Vertical, rail.Orientation);
        Assert.Equal(new Thickness(0, 0, 2, 0), rail.BorderThickness);
        window.Close();
    }

    /// <summary>A rail that was replaced no longer follows the window.</summary>
    [AvaloniaFact]
    public void AReplacedRail_NoLongerFollowsTheWindow()
    {
        ShellWindow window = new();
        window.AddNavigationBar(_ => { });
        var first = Assert.IsType<NavigationView>(window.NavigationBar);

        window.AddNavigationBar(_ => { });
        window.NavigationBarPlacement = Dock.Top;

        Assert.NotSame(first, window.NavigationBar);
        Assert.Equal(NavigationOrientation.Vertical, first.Orientation);
        Assert.Equal(NavigationOrientation.Horizontal, Assert.IsType<NavigationView>(window.NavigationBar).Orientation);
        window.Close();
    }

    /// <summary>The status bar the options carry is the window's, with its items at the two ends.</summary>
    [AvaloniaFact]
    public void AddStatusBar_ShowsTheItemsAtBothEnds()
    {
        TextBlock? ready = null;
        TextBlock? version = null;
        Button action = new() { Content = "Sync" };
        ShellWindow window = new();

        window.AddStatusBar(status =>
        {
            ready = status.AddText("Ready");
            version = status.AddText("v1", right: true);
            status.LeftItems.Add(action);
        });
        Shown(window);

        var bar = Assert.IsType<ShellStatusBar>(window.StatusBar);
        Assert.NotNull(ready);
        Assert.NotNull(version);
        Assert.Equal([ready, action], bar.LeftItems);
        Assert.Equal([version], bar.RightItems);
        Assert.Equal("Ready", ready.Text);
        Assert.True(Area(window, ready).Left < Area(window, version).Left);
        window.Close();
    }

    /// <summary>The text a status bar was given can be changed later through what <c>AddText</c> returned.</summary>
    [AvaloniaFact]
    public void TheTextOfTheStatusBar_CanBeChangedLater()
    {
        TextBlock? message = null;
        var window = Shown(new ShellWindow().AddStatusBar(status => message = status.AddText()));
        Assert.NotNull(message);

        message.Text = "Saved";
        Settle(window);

        Assert.Contains(message, window.GetVisualDescendants());
        Assert.Equal("Saved", message.Text);
        window.Close();
    }

    /// <summary>The right panel is set up from the options.</summary>
    [AvaloniaFact]
    public void AddRightPanel_SetsThePanelUp()
    {
        TextBlock details = new() { Text = "Details" };
        ShellWindow window = new();

        window.AddRightPanel(panel =>
        {
            panel.Content = details;
            panel.Title = "Properties";
            panel.Width = 260;
            panel.IsOpen = true;
            panel.IsToggleVisible = false;
        });
        Shown(window);

        Assert.Same(details, window.RightPanel);
        Assert.Equal("Properties", window.RightPanelTitle);
        Assert.Equal(260d, Part<Border>(window, "PART_RightPanel").Bounds.Width);
        Assert.True(window.IsRightPanelOpen);
        Assert.False(Part<Button>(window, "PART_RightPanelToggleButton").IsVisible);
        window.Close();
    }

    /// <summary>By default the panel starts closed, 320 wide, with its button in the title bar.</summary>
    [AvaloniaFact]
    public void AddRightPanel_StartsClosedWithItsButton_ByDefault()
    {
        var window = Shown(new ShellWindow().AddRightPanel(panel => panel.Content = new TextBlock()));

        Assert.False(window.IsRightPanelOpen);
        Assert.Equal(320d, window.RightPanelWidth);
        Assert.True(Part<Button>(window, "PART_RightPanelToggleButton").IsVisible);
        window.Close();
    }

    /// <summary>A binding on the panel's state survives <c>AddRightPanel</c>, and receives what the options say.</summary>
    [AvaloniaFact]
    public void AddRightPanel_KeepsABindingOnThePanelsState()
    {
        PanelState state = new();
        ShellWindow window = new() { DataContext = state };
        window.Bind(ShellWindow.IsRightPanelOpenProperty, new Binding(nameof(PanelState.IsOpen)));

        window.AddRightPanel(panel =>
        {
            panel.Content = new TextBlock();
            panel.IsOpen = true;
        });
        Shown(window);
        Assert.True(state.IsOpen);

        state.IsOpen = false;
        Settle(window);

        Assert.False(window.IsRightPanelOpen);
        window.Close();
    }

    /// <summary>Calling a method again replaces the region: nothing of the first call is left.</summary>
    [AvaloniaFact]
    public void ASecondCall_ReplacesTheRegion()
    {
        ShellWindow window = new();
        window
            .AddTopMenuBar(menu => menu.Placement = ShellMenuBarPlacement.InTitleBar)
            .AddNavigationBar(navigation => navigation.Placement = Dock.Right)
            .AddStatusBar(status => status.AddText("first"))
            .AddRightPanel(panel =>
            {
                panel.Content = new TextBlock();
                panel.Title = "First";
                panel.Width = 200;
                panel.IsOpen = true;
                panel.IsToggleVisible = false;
            });
        var (menu, rail, status) = (window.MenuBar, window.NavigationBar, window.StatusBar);

        window
            .AddTopMenuBar(_ => { })
            .AddNavigationBar(_ => { })
            .AddStatusBar(_ => { })
            .AddRightPanel(panel => panel.Content = "second");
        Shown(window);

        Assert.NotSame(menu, window.MenuBar);
        Assert.Equal(ShellMenuBarPlacement.BelowTitleBar, window.MenuBarPlacement);
        Assert.NotSame(rail, window.NavigationBar);
        Assert.Equal(Dock.Left, window.NavigationBarPlacement);
        Assert.NotSame(status, window.StatusBar);
        Assert.Empty(Assert.IsType<ShellStatusBar>(window.StatusBar).LeftItems);
        Assert.Equal("second", window.RightPanel);
        Assert.Null(window.RightPanelTitle);
        Assert.Equal(320d, window.RightPanelWidth);
        Assert.False(window.IsRightPanelOpen);
        Assert.True(window.IsRightPanelToggleVisible);
        window.Close();
    }

    /// <summary>A method given no action says so, and leaves the window as it was.</summary>
    /// <param name="method">The method.</param>
    [AvaloniaTheory]
    [InlineData(nameof(ShellWindowExtensions.AddTopMenuBar))]
    [InlineData(nameof(ShellWindowExtensions.AddNavigationBar))]
    [InlineData(nameof(ShellWindowExtensions.AddStatusBar))]
    [InlineData(nameof(ShellWindowExtensions.AddRightPanel))]
    public void ANullAction_IsRejected(string method)
    {
        ShellWindow window = new();

        // Null is the case under test: the methods take a non-nullable action.
        Action call = method switch
        {
            nameof(ShellWindowExtensions.AddTopMenuBar) => () => window.AddTopMenuBar(null!),
            nameof(ShellWindowExtensions.AddNavigationBar) => () => window.AddNavigationBar(null!),
            nameof(ShellWindowExtensions.AddStatusBar) => () => window.AddStatusBar(null!),
            _ => () => window.AddRightPanel(null!),
        };

        Assert.Throws<ArgumentNullException>("configure", call);
        Assert.Null(window.MenuBar);
        Assert.Null(window.NavigationBar);
        Assert.Null(window.StatusBar);
        Assert.Null(window.RightPanel);
        window.Close();
    }

    /// <summary>Gets the border a rail draws its separator with.</summary>
    /// <param name="rail">The rail.</param>
    /// <returns>The border.</returns>
    private static Border RailBorder(NavigationView rail) => rail.GetVisualDescendants()
        .OfType<Border>()
        .Single(child => ReferenceEquals(child.TemplatedParent, rail) && child.Name == "PART_Border");

    /// <summary>A view model's flag a right panel's state is bound to.</summary>
    private sealed class PanelState : ObservableObject
    {
        /// <summary>Gets or sets a value indicating whether the panel is open.</summary>
        public bool IsOpen { get; set => SetProperty(ref field, value); }
    }
}
