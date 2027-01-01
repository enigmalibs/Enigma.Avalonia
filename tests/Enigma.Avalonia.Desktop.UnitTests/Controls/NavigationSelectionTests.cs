using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>An entry knows that its rail has selected it, and draws the selection itself.</summary>
public sealed class NavigationSelectionTests
{
    /// <summary>Lets the rail react to a change, and lays it out.</summary>
    /// <param name="window">The rail's window.</param>
    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    /// <summary>Gets the middle of an entry, in its window.</summary>
    /// <param name="window">The rail's window.</param>
    /// <param name="item">The entry.</param>
    /// <returns>The point.</returns>
    private static Point Middle(Window window, NavigationItem item)
    {
        var point = item.TranslatePoint(new Point(item.Bounds.Width / 2, item.Bounds.Height / 2), window);
        Assert.NotNull(point);
        return point.Value;
    }

    /// <summary>Clicks an entry of the rail.</summary>
    /// <param name="window">The rail's window.</param>
    /// <param name="item">The entry.</param>
    private static void Click(Window window, NavigationItem item)
    {
        var point = Middle(window, item);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Settle(window);
    }

    /// <summary>Gets a named element of an entry's own template.</summary>
    /// <typeparam name="T">The element's type.</typeparam>
    /// <param name="item">The entry.</param>
    /// <param name="name">The part's name.</param>
    /// <returns>The element.</returns>
    private static T Part<T>(NavigationItem item, string name) where T : Control => item.GetVisualDescendants()
        .OfType<T>()
        .Single(child => ReferenceEquals(child.TemplatedParent, item) && child.Name == name);

    /// <summary>Tells whether an entry is marked as selected.</summary>
    /// <param name="item">The entry.</param>
    /// <returns><see langword="true"/> when it carries the pseudo-class.</returns>
    private static bool IsMarked(NavigationItem item) => item.Classes.Contains(":selected");

    /// <summary>A click in either list, and a change in code, mark the selected entry and no other.</summary>
    [AvaloniaFact]
    public void TheSelectedEntry_IsTheOnlyOneMarked()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationItem reports = new() { Header = "Reports" };
        NavigationItem settings = new() { Header = "Settings" };
        NavigationItem[] entries = [home, reports, settings];
        NavigationView rail = new() { Items = [home, reports], FooterItems = [settings], SelectedItem = reports };
        var window = ControlCatalog.Realise(rail);

        Assert.Same(reports, Assert.Single(entries, IsMarked));

        foreach (var entry in new[] { home, settings, reports, settings })
        {
            Click(window, entry);
            Assert.Same(entry, Assert.Single(entries, IsMarked));
        }

        rail.SelectedItem = home;
        Assert.Same(home, Assert.Single(entries, IsMarked));

        rail.SelectedItem = null;
        Assert.DoesNotContain(entries, IsMarked);
        window.Close();
    }

    /// <summary>An entry selected before it was in the rail is marked when it arrives.</summary>
    [AvaloniaFact]
    public void AnEntrySelectedBeforeItArrives_IsMarkedOnArrival()
    {
        ObservableCollection<NavigationItem> items = [new() { Header = "Home" }];
        NavigationItem reports = new() { Header = "Reports" };
        NavigationView rail = new() { Items = items, SelectedItem = reports };
        var window = ControlCatalog.Realise(rail);

        items.Add(reports);
        Settle(window);

        Assert.Same(reports, Assert.Single(items, IsMarked));
        window.Close();
    }

    /// <summary>
    /// An entry that changes rail is marked by the rail it is in: it does not bring the old rail's selection
    /// along, and the old rail no longer changes it.
    /// </summary>
    [AvaloniaFact]
    public void AnEntryThatChangesRail_FollowsItsNewRail()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationItem reports = new() { Header = "Reports" };
        NavigationView first = new() { Items = [home], SelectedItem = home };
        NavigationView second = new() { Items = [reports], SelectedItem = reports };
        StackPanel rails = new() { Children = { first, second } };
        var window = ControlCatalog.Realise(rails);

        first.Items = null;
        Settle(window);
        second.Items = new List<NavigationItem> { home, reports };
        Settle(window);

        Assert.False(IsMarked(home));
        Assert.True(IsMarked(reports));

        second.SelectedItem = home;
        first.SelectedItem = null;
        Settle(window);

        Assert.True(IsMarked(home));
        window.Close();
    }

    /// <summary>The accent marks the selected entry in two places, a bar and a tint, and no other entry.</summary>
    /// <param name="orientation">The rail's orientation.</param>
    [AvaloniaTheory]
    [InlineData(NavigationOrientation.Vertical)]
    [InlineData(NavigationOrientation.Horizontal)]
    public void TheAccent_MarksTheSelectedEntryOnly(NavigationOrientation orientation)
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationItem reports = new() { Header = "Reports" };
        NavigationView rail = new() { Items = [home, reports], SelectedItem = home, Orientation = orientation };
        var window = ControlCatalog.Realise(rail);
        Assert.True(TestApp.Running.TryFindResource("EnigmaAccentBrush", ThemeVariant.Dark, out var accent));

        Assert.All(new[] { home, reports }, entry =>
        {
            var bar = Part<Border>(entry, "PART_Indicator");
            var tint = Part<Border>(entry, "PART_Tint");

            Assert.Equal(ReferenceEquals(entry, home), bar.IsVisible);
            Assert.Equal(ReferenceEquals(entry, home), tint.IsVisible);
            Assert.Same(accent, bar.Background);
            Assert.Same(accent, tint.Background);
            Assert.Equal(1d, bar.Opacity);
            Assert.InRange(tint.Opacity, 0.05, 0.25);
        });

        window.Close();
    }

    /// <summary>The bar stands on the left edge of an upright rail, and lies on the bottom edge of the other.</summary>
    [AvaloniaFact]
    public void TheBar_IsOnTheLeft_AndAtTheBottomWhenTheRailLiesDown()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationView rail = new() { Items = [home], SelectedItem = home };
        var window = ControlCatalog.Realise(rail);
        var bar = Part<Border>(home, "PART_Indicator");

        Assert.Equal(new Rect(0, 0, 3, home.Bounds.Height), bar.Bounds);

        rail.Orientation = NavigationOrientation.Horizontal;
        Settle(window);

        Assert.Equal(new Rect(0, home.Bounds.Height - 3, home.Bounds.Width, 3), bar.Bounds);
        window.Close();
    }

    /// <summary>
    /// The entry draws its states, so the list item around it stays transparent: a fill of its own would cover
    /// the rail under the tint.
    /// </summary>
    [AvaloniaFact]
    public void TheListItem_PaintsNothing()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationItem reports = new() { Header = "Reports" };
        NavigationView rail = new() { Items = [home, reports], SelectedItem = home };
        var window = ControlCatalog.Realise(rail);

        foreach (var entry in new[] { home, reports })
        {
            window.MouseMove(Middle(window, entry));
            Settle(window);
            Assert.True(entry.IsPointerOver);
            AssertPaintsNothing(entry);

            window.MouseDown(Middle(window, entry), MouseButton.Left);
            Settle(window);
            AssertPaintsNothing(entry);
            window.MouseUp(Middle(window, entry), MouseButton.Left);
        }

        window.Close();

        static void AssertPaintsNothing(NavigationItem entry)
        {
            var cell = entry.FindAncestorOfType<ListBoxItem>();
            Assert.NotNull(cell);
            var presenter = cell.GetVisualDescendants().OfType<ContentPresenter>()
                .Single(child => ReferenceEquals(child.TemplatedParent, cell) && child.Name == "PART_ContentPresenter");
            Assert.Equal(Colors.Transparent, Assert.IsAssignableFrom<ISolidColorBrush>(presenter.Background).Color);
        }
    }

    /// <summary>The entry under the pointer comes forward; the selected one looks the same under it.</summary>
    [AvaloniaFact]
    public void ThePointer_ChangesTheOtherEntries_NotTheSelectedOne()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationItem reports = new() { Header = "Reports" };
        NavigationView rail = new() { Items = [home, reports], SelectedItem = home };
        var window = ControlCatalog.Realise(rail);
        var band = Part<Border>(home, "PART_Band").Background;

        Assert.Equal(1d, Part<DockPanel>(home, "PART_Layout").Opacity);
        Assert.True(Part<DockPanel>(reports, "PART_Layout").Opacity < 1d);

        window.MouseMove(Middle(window, reports));
        Settle(window);
        Assert.Equal(1d, Part<DockPanel>(reports, "PART_Layout").Opacity);
        Assert.NotEqual(band, Part<Border>(reports, "PART_Band").Background);

        window.MouseMove(Middle(window, home));
        Settle(window);
        Assert.True(home.IsPointerOver);
        Assert.Equal(band, Part<Border>(home, "PART_Band").Background);
        window.Close();
    }
}
