using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>The rail draws its entries in one of four ways, and every entry follows, whenever it arrives.</summary>
public sealed class NavigationDisplayModeTests
{
    /// <summary>The pseudo-classes an entry carries for its display mode: exactly one of them, always.</summary>
    private static readonly string[] ModeClasses = [":large-below", ":large-tooltip", ":small-beside", ":small-tooltip"];

    /// <summary>Lets the rail react to a change, and lays it out.</summary>
    /// <param name="window">The rail's window.</param>
    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    /// <summary>Gets a named element of an entry's own template.</summary>
    /// <typeparam name="T">The element's type.</typeparam>
    /// <param name="item">The entry.</param>
    /// <param name="name">The part's name.</param>
    /// <returns>The element.</returns>
    private static T Part<T>(NavigationItem item, string name) where T : Control => item.GetVisualDescendants()
        .OfType<T>()
        .Single(child => ReferenceEquals(child.TemplatedParent, item) && child.Name == name);

    /// <summary>Gets the border that gives the rail its size.</summary>
    /// <param name="rail">The rail.</param>
    /// <returns>The rail's outer border.</returns>
    private static Border Pane(NavigationView rail) => rail.GetVisualDescendants()
        .OfType<Border>()
        .Single(child => ReferenceEquals(child.TemplatedParent, rail) && child.Name == "PART_Border");

    /// <summary>A rail that sets nothing draws what it always drew: a large icon over its title, 90 wide.</summary>
    [AvaloniaFact]
    public void ARailThatSetsNothing_DrawsALargeIconOverItsTitle()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationView rail = new() { Items = [home] };
        var window = ControlCatalog.Realise(rail);

        Assert.Equal(NavigationDisplayMode.LargeIconWithTitleBelow, rail.DisplayMode);
        Assert.Equal(90d, rail.PaneSize);
        Assert.Equal(90d, Pane(rail).Bounds.Width);
        Assert.Contains(":large-below", home.Classes);
        Assert.Equal(24d, Part<PathIcon>(home, "PART_Icon").Bounds.Width);
        Assert.True(Part<TextBlock>(home, "PART_Header").IsVisible);
        Assert.Null(ToolTip.GetTip(home));
        window.Close();
    }

    /// <summary>Every entry carries the pseudo-class of the rail's mode, whether it was there from the start or not.</summary>
    /// <param name="mode">The rail's display mode.</param>
    /// <param name="pseudoClass">The pseudo-class expected on every entry.</param>
    [AvaloniaTheory]
    [InlineData(NavigationDisplayMode.LargeIconWithTitleBelow, ":large-below")]
    [InlineData(NavigationDisplayMode.LargeIconWithTooltip, ":large-tooltip")]
    [InlineData(NavigationDisplayMode.SmallIconWithTitleBeside, ":small-beside")]
    [InlineData(NavigationDisplayMode.SmallIconWithTooltip, ":small-tooltip")]
    public void EveryEntry_EarlyOrLate_FollowsTheDisplayMode(NavigationDisplayMode mode, string pseudoClass)
    {
        ObservableCollection<NavigationItem> items = [new() { Header = "Home" }];
        ObservableCollection<NavigationItem> footer = [];
        NavigationView rail = new() { Items = items, FooterItems = footer, DisplayMode = mode };
        var window = ControlCatalog.Realise(rail);

        items.Add(new NavigationItem { Header = "Reports" });
        footer.Add(new NavigationItem { Header = "Settings" });
        Settle(window);

        Assert.All(items.Concat(footer), item =>
        {
            Assert.Contains(pseudoClass, item.Classes);
            Assert.Single(item.Classes, name => ModeClasses.Contains(name));
        });
        window.Close();
    }

    /// <summary>The icon is large or small, and the title is drawn or not, as the mode says.</summary>
    /// <param name="mode">The rail's display mode.</param>
    /// <param name="iconSize">The expected width and height of the icon.</param>
    /// <param name="titleDrawn">Whether the title is drawn in the entry.</param>
    [AvaloniaTheory]
    [InlineData(NavigationDisplayMode.LargeIconWithTitleBelow, 24d, true)]
    [InlineData(NavigationDisplayMode.LargeIconWithTooltip, 24d, false)]
    [InlineData(NavigationDisplayMode.SmallIconWithTitleBeside, 18d, true)]
    [InlineData(NavigationDisplayMode.SmallIconWithTooltip, 18d, false)]
    public void TheIconAndTheTitle_FollowTheDisplayMode(NavigationDisplayMode mode, double iconSize, bool titleDrawn)
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationView rail = new() { Items = [home], DisplayMode = mode };
        var window = ControlCatalog.Realise(rail);

        var icon = Part<PathIcon>(home, "PART_Icon");
        var title = Part<TextBlock>(home, "PART_Header");

        Assert.Equal(iconSize, icon.Bounds.Width);
        Assert.Equal(iconSize, icon.Bounds.Height);
        Assert.Equal(titleDrawn, title.IsVisible);
        window.Close();
    }

    /// <summary>The title sits below a large icon and beside a small one.</summary>
    [AvaloniaFact]
    public void TheTitle_IsBelowALargeIcon_AndBesideASmallOne()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationView rail = new() { Items = [home] };
        var window = ControlCatalog.Realise(rail);
        var icon = Part<PathIcon>(home, "PART_Icon");
        var title = Part<TextBlock>(home, "PART_Header");

        Assert.True(title.Bounds.Top >= icon.Bounds.Bottom);

        rail.DisplayMode = NavigationDisplayMode.SmallIconWithTitleBeside;
        Settle(window);

        Assert.True(title.Bounds.Left >= icon.Bounds.Right);
        Assert.True(title.Bounds.Top < icon.Bounds.Bottom);
        window.Close();
    }

    /// <summary>Where no title is drawn, it is the entry's tooltip; where one is drawn, there is no tooltip.</summary>
    /// <param name="mode">The rail's display mode.</param>
    /// <param name="titleIsToolTip">Whether the title is expected as the tooltip.</param>
    [AvaloniaTheory]
    [InlineData(NavigationDisplayMode.LargeIconWithTitleBelow, false)]
    [InlineData(NavigationDisplayMode.LargeIconWithTooltip, true)]
    [InlineData(NavigationDisplayMode.SmallIconWithTitleBeside, false)]
    [InlineData(NavigationDisplayMode.SmallIconWithTooltip, true)]
    public void TheTitle_IsTheToolTip_OnlyWhereItIsNotDrawn(NavigationDisplayMode mode, bool titleIsToolTip)
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationView rail = new() { Items = [home], DisplayMode = mode };
        var window = ControlCatalog.Realise(rail);

        Assert.Equal(titleIsToolTip ? "Home" : null, ToolTip.GetTip(home));
        window.Close();
    }

    /// <summary>The tooltip follows the title, and goes when the rail draws the title again.</summary>
    [AvaloniaFact]
    public void TheToolTip_FollowsTheTitle_AndGoesWithTheMode()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationView rail = new() { Items = [home], DisplayMode = NavigationDisplayMode.SmallIconWithTooltip };
        var window = ControlCatalog.Realise(rail);

        home.Header = "Start";
        Assert.Equal("Start", ToolTip.GetTip(home));

        home.Header = null;
        Assert.Null(ToolTip.GetTip(home));

        home.Header = "Home";
        rail.DisplayMode = NavigationDisplayMode.SmallIconWithTitleBeside;
        Settle(window);
        Assert.Null(ToolTip.GetTip(home));
        window.Close();
    }

    /// <summary>A tooltip the application gave an entry is its own: no mode replaces or removes it.</summary>
    [AvaloniaFact]
    public void AToolTipTheApplicationSet_IsLeftAlone()
    {
        NavigationItem home = new() { Header = "Home" };
        ToolTip.SetTip(home, "Back to the start page");
        NavigationView rail = new() { Items = [home] };
        var window = ControlCatalog.Realise(rail);

        foreach (var mode in Enum.GetValues<NavigationDisplayMode>())
        {
            rail.DisplayMode = mode;
            Settle(window);

            Assert.Equal("Back to the start page", ToolTip.GetTip(home));
        }

        window.Close();
    }

    /// <summary>Each mode has the size that fits it, in both orientations.</summary>
    /// <param name="mode">The rail's display mode.</param>
    /// <param name="orientation">The rail's orientation.</param>
    /// <param name="paneSize">The expected size.</param>
    [AvaloniaTheory]
    [InlineData(NavigationDisplayMode.LargeIconWithTitleBelow, NavigationOrientation.Vertical, 90d)]
    [InlineData(NavigationDisplayMode.LargeIconWithTooltip, NavigationOrientation.Vertical, 56d)]
    [InlineData(NavigationDisplayMode.SmallIconWithTitleBeside, NavigationOrientation.Vertical, 220d)]
    [InlineData(NavigationDisplayMode.SmallIconWithTooltip, NavigationOrientation.Vertical, 44d)]
    [InlineData(NavigationDisplayMode.LargeIconWithTitleBelow, NavigationOrientation.Horizontal, 90d)]
    [InlineData(NavigationDisplayMode.LargeIconWithTooltip, NavigationOrientation.Horizontal, 56d)]
    [InlineData(NavigationDisplayMode.SmallIconWithTitleBeside, NavigationOrientation.Horizontal, 44d)]
    [InlineData(NavigationDisplayMode.SmallIconWithTooltip, NavigationOrientation.Horizontal, 44d)]
    public void TheRail_HasTheSizeOfItsDisplayMode(NavigationDisplayMode mode, NavigationOrientation orientation, double paneSize)
    {
        NavigationView rail = new() { Items = [new NavigationItem { Header = "Home" }], DisplayMode = mode, Orientation = orientation };
        var window = ControlCatalog.Realise(rail);

        Assert.Equal(paneSize, rail.PaneSize);
        if (orientation == NavigationOrientation.Vertical)
            Assert.Equal(paneSize, Pane(rail).Bounds.Width);
        else
            Assert.True(Pane(rail).Bounds.Height <= paneSize);
        window.Close();
    }

    /// <summary>A size the application chose is kept in every mode.</summary>
    /// <param name="mode">The rail's display mode.</param>
    [AvaloniaTheory]
    [InlineData(NavigationDisplayMode.LargeIconWithTitleBelow)]
    [InlineData(NavigationDisplayMode.LargeIconWithTooltip)]
    [InlineData(NavigationDisplayMode.SmallIconWithTitleBeside)]
    [InlineData(NavigationDisplayMode.SmallIconWithTooltip)]
    public void ASizeTheApplicationChose_WinsInEveryDisplayMode(NavigationDisplayMode mode)
    {
        NavigationView rail = new() { Items = [new NavigationItem { Header = "Home" }], PaneSize = 130 };
        var window = ControlCatalog.Realise(rail);

        rail.DisplayMode = mode;
        Settle(window);

        Assert.Equal(130d, rail.PaneSize);
        Assert.Equal(130d, Pane(rail).Bounds.Width);
        window.Close();
    }

    /// <summary>Changing the mode of a rail on screen changes every entry, and the rail's size, at once.</summary>
    [AvaloniaFact]
    public void ChangingTheDisplayModeAtRunTime_ChangesEveryEntry()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationItem settings = new() { Header = "Settings" };
        NavigationView rail = new() { Items = [home], FooterItems = [settings] };
        var window = ControlCatalog.Realise(rail);

        rail.DisplayMode = NavigationDisplayMode.SmallIconWithTooltip;
        Settle(window);

        Assert.All(new[] { home, settings }, item =>
        {
            Assert.Contains(":small-tooltip", item.Classes);
            Assert.DoesNotContain(":large-below", item.Classes);
            Assert.Equal(item.Header, ToolTip.GetTip(item));
            Assert.Equal(18d, Part<PathIcon>(item, "PART_Icon").Bounds.Width);
        });
        Assert.Equal(44d, Pane(rail).Bounds.Width);
        window.Close();
    }

    /// <summary>An entry fills its cell, so the pointer, and with it the tooltip, works over the whole cell.</summary>
    [AvaloniaFact]
    public void AnEntry_FillsItsCell()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationView rail = new() { Items = [home], DisplayMode = NavigationDisplayMode.LargeIconWithTooltip };
        var window = ControlCatalog.Realise(rail);

        var cell = home.FindAncestorOfType<ListBoxItem>();
        Assert.NotNull(cell);
        Assert.Equal(cell.Bounds.Size, home.Bounds.Size);
        Assert.NotNull(Part<Border>(home, "PART_Root").Background);
        window.Close();
    }
}
