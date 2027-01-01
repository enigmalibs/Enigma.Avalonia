using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>The rail draws two lists that behave as one, whenever their entries arrive.</summary>
public sealed class NavigationViewTests
{
    /// <summary>Lets the rail react to a change, and lays it out.</summary>
    /// <param name="window">The rail's window.</param>
    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    /// <summary>Gets the entry a list of the rail highlights.</summary>
    /// <param name="rail">The rail.</param>
    /// <param name="footer">Whether to look at the footer.</param>
    /// <returns>The highlighted entry, or <see langword="null"/>.</returns>
    private static object? Highlighted(NavigationView rail, bool footer) => rail.GetVisualDescendants()
        .OfType<ListBox>()
        .Single(list => list.Name == (footer ? "PART_FooterListBox" : "PART_ItemsListBox"))
        .SelectedItem;

    /// <summary>Clicks an entry of the rail.</summary>
    /// <param name="window">The rail's window.</param>
    /// <param name="item">The entry.</param>
    private static void Click(Window window, NavigationItem item)
    {
        var point = item.TranslatePoint(new Point(item.Bounds.Width / 2, item.Bounds.Height / 2), window);
        Assert.NotNull(point);
        window.MouseDown(point.Value, MouseButton.Left);
        window.MouseUp(point.Value, MouseButton.Left);
        Settle(window);
    }

    /// <summary>
    /// The two lists hold one selection: a click in one clears the other, and an entry can be clicked again
    /// after an excursion to the other list.
    /// </summary>
    [AvaloniaFact]
    public void ClicksInBothLists_MoveOneSelection()
    {
        NavigationItem home = new() { Header = "Home" };
        NavigationItem reports = new() { Header = "Reports" };
        NavigationItem settings = new() { Header = "Settings" };
        NavigationView rail = new() { Items = [home, reports], FooterItems = [settings] };
        var window = ControlCatalog.Realise(rail);

        foreach (var (entry, footer) in new[] { (home, false), (settings, true), (home, false), (reports, false), (settings, true) })
        {
            Click(window, entry);

            Assert.Same(entry, rail.SelectedItem);
            Assert.Same(entry, Highlighted(rail, footer));
            Assert.Null(Highlighted(rail, !footer));
        }

        rail.SelectedItem = reports;
        Assert.Same(reports, Highlighted(rail, footer: false));
        Assert.Null(Highlighted(rail, footer: true));

        rail.SelectedItem = null;
        Assert.Null(Highlighted(rail, footer: false));
        window.Close();
    }

    /// <summary>An entry looks the same whether it was there from the start or not.</summary>
    /// <param name="orientation">The rail's orientation.</param>
    /// <param name="pseudoClass">The pseudo-class expected on every entry.</param>
    [AvaloniaTheory]
    [InlineData(NavigationOrientation.Horizontal, ":horizontal")]
    [InlineData(NavigationOrientation.Vertical, ":vertical")]
    public void ALateEntry_FollowsTheOrientation(NavigationOrientation orientation, string pseudoClass)
    {
        ObservableCollection<NavigationItem> items = [new() { Header = "Home" }];
        ObservableCollection<NavigationItem> footer = [];
        NavigationView rail = new() { Items = items, FooterItems = footer, Orientation = orientation };
        var window = ControlCatalog.Realise(rail);

        items.Add(new NavigationItem { Header = "Reports" });
        footer.Add(new NavigationItem { Header = "Settings" });
        Settle(window);

        Assert.All(items.Concat(footer), item =>
        {
            Assert.Contains(pseudoClass, item.Classes);
            Assert.Single(item.Classes, name => name is ":horizontal" or ":vertical");
        });
        window.Close();
    }

    /// <summary>An entry selected before it is in the rail is highlighted when it arrives.</summary>
    /// <param name="footer">Whether it arrives in the footer.</param>
    /// <param name="replace">Whether the whole collection is replaced, rather than added to.</param>
    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void AnEntrySelectedEarly_IsHighlightedOnceItArrives(bool footer, bool replace)
    {
        NavigationItem reports = new() { Header = "Reports" };
        ObservableCollection<NavigationItem> entries = [];
        NavigationView rail = new() { SelectedItem = reports };
        var property = footer ? NavigationView.FooterItemsProperty : NavigationView.ItemsProperty;
        rail.SetValue(property, entries);
        var window = ControlCatalog.Realise(rail);
        Assert.Null(Highlighted(rail, footer));

        if (replace)
        {
            rail.SetValue(property, new ObservableCollection<NavigationItem> { new() { Header = "Home" }, reports });
        }
        else
        {
            entries.Add(new NavigationItem { Header = "Home" });
            entries.Add(reports);
        }

        Settle(window);

        Assert.Same(reports, Highlighted(rail, footer));
        Assert.Null(Highlighted(rail, !footer));
        Assert.Same(reports, rail.SelectedItem);
        window.Close();
    }

    /// <summary>Entries inserted, moved or removed around the selected one leave it highlighted.</summary>
    [AvaloniaFact]
    public void ChangesAroundTheSelectedEntry_LeaveItHighlighted()
    {
        NavigationItem reports = new() { Header = "Reports" };
        ObservableCollection<NavigationItem> items = [reports, new() { Header = "Charts" }];
        NavigationView rail = new() { Items = items, SelectedItem = reports };
        var window = ControlCatalog.Realise(rail);

        foreach (var change in new Action[]
        {
            () => items.Insert(0, new NavigationItem { Header = "Home" }),
            () => items.Move(1, 2),
            () => items.RemoveAt(0),
        })
        {
            change();
            Settle(window);
            Assert.Same(reports, Highlighted(rail, footer: false));
            Assert.Same(reports, rail.SelectedItem);
        }

        window.Close();
    }

    /// <summary>
    /// A rail that shows entries can be turned: the entries lie side by side, then one under the other again.
    /// An entry is a control, and must never be given a second cell while the first still holds it.
    /// </summary>
    [AvaloniaFact]
    public void TurningTheRail_WithEntriesOnScreen_KeepsThem()
    {
        NavigationItem[] items = [new() { Header = "Home" }, new() { Header = "Charts" }, new() { Header = "Files" }];
        NavigationItem[] footer = [new() { Header = "Settings" }];
        NavigationView rail = new() { Items = items, FooterItems = footer, SelectedItem = items[1] };
        var window = ControlCatalog.Realise(rail);
        Assert.True(Top(items[0]) < Top(items[1]));

        rail.Orientation = NavigationOrientation.Horizontal;
        Settle(window);

        Assert.All(items.Concat(footer), item => Assert.Contains(item, rail.GetVisualDescendants()));
        Assert.True(Left(items[0]) < Left(items[1]));
        Assert.True(Left(items[1]) < Left(items[2]));
        Assert.Equal(Top(items[0]), Top(items[1]));
        Assert.Same(items[1], Highlighted(rail, footer: false));

        rail.Orientation = NavigationOrientation.Vertical;
        Settle(window);

        Assert.All(items.Concat(footer), item => Assert.Contains(item, rail.GetVisualDescendants()));
        Assert.Equal(Left(items[0]), Left(items[1]));
        Assert.True(Top(items[0]) < Top(items[1]));
        Assert.True(Top(items[1]) < Top(items[2]));
        Assert.Same(items[1], Highlighted(rail, footer: false));
        window.Close();

        double Left(NavigationItem item) => item.TranslatePoint(default, rail)!.Value.X; // Shown: the point exists.
        double Top(NavigationItem item) => item.TranslatePoint(default, rail)!.Value.Y; // Shown: the point exists.
    }

    /// <summary>
    /// The line between the rail and the content is the rail's own <c>BorderThickness</c>: on the right of a
    /// vertical rail and at the top of a horizontal one unless the application says otherwise.
    /// </summary>
    /// <param name="orientation">The rail's orientation.</param>
    /// <param name="left">The expected thickness on the left.</param>
    /// <param name="top">The expected thickness at the top.</param>
    /// <param name="right">The expected thickness on the right.</param>
    /// <param name="bottom">The expected thickness at the bottom.</param>
    [AvaloniaTheory]
    [InlineData(NavigationOrientation.Vertical, 0, 0, 1, 0)]
    [InlineData(NavigationOrientation.Horizontal, 0, 1, 0, 0)]
    public void TheSeparator_IsTheRailsBorderThickness(NavigationOrientation orientation, double left, double top, double right, double bottom)
    {
        NavigationView rail = new() { Orientation = orientation, Items = new[] { new NavigationItem { Header = "Home" } } };
        var window = ControlCatalog.Realise(rail);
        var border = rail.GetVisualDescendants().OfType<Border>().Single(child => child.Name == "PART_Border");

        Assert.Equal(new Thickness(left, top, right, bottom), rail.BorderThickness);
        Assert.Equal(rail.BorderThickness, border.BorderThickness);

        rail.BorderThickness = new Thickness(2, 0, 0, 0);
        Settle(window);

        Assert.Equal(new Thickness(2, 0, 0, 0), border.BorderThickness);
        window.Close();
    }

    /// <summary>The application's collection outlives the window, and its event must not keep the rail alive.</summary>
    /// <remarks>
    /// The collection is empty: an entry is a control, and holds the list it was last shown in as its parent.
    /// </remarks>
    [AvaloniaFact]
    public void ACollection_DoesNotKeepTheRailAlive()
    {
        ObservableCollection<NavigationItem> items = [];
        var rail = ShowAndForget(items);

        for (var i = 0; i < 5 && rail.IsAlive; i++)
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(); // The renderer keeps a removed control until its next frame.
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        Assert.False(rail.IsAlive);
        GC.KeepAlive(items);
    }

    /// <summary>Shows a rail, replaces it in its window, and keeps no reference to it.</summary>
    /// <param name="items">The collection it shows.</param>
    /// <returns>A weak reference to the rail.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndForget(ObservableCollection<NavigationItem> items)
    {
        NavigationView rail = new() { Items = items };
        var window = ControlCatalog.Realise(rail);
        window.Content = null;
        Settle(window);
        window.Close();
        return new WeakReference(rail);
    }
}
