using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Docking;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>What dropping, closing and selecting panes does to the layout, with the mouse as a user would.</summary>
public sealed class DockingLayoutTests
{
    /// <summary>Shows the layout <c>H(A*+B|C*)</c>.</summary>
    /// <returns>The driver of the host.</returns>
    private static DockingDriver ShowTwoGroups() => new(new DockingHost
    {
        LayoutRoot = new DockSplitModel
        {
            First = new DockTabGroupModel { Panes = { Pane("A"), Pane("B") } },
            Second = new DockTabGroupModel { Panes = { Pane("C") } },
        },
    });

    /// <summary>Creates a pane model with a control as its content, which can be in one place only.</summary>
    /// <param name="header">The header.</param>
    /// <returns>The model.</returns>
    private static DockPaneModel Pane(string header) => new() { Header = header, Content = new TextBlock { Text = $"content of {header}" } };

    /// <summary>Gets the contents shown, in visual order.</summary>
    /// <param name="docking">The driver of the host.</param>
    private static string[] ContentsOf(DockingDriver docking) => docking.Host.GetVisualDescendants()
        .OfType<TextBlock>()
        .Select(text => text.Text ?? "")
        .Where(text => text.StartsWith("content of ", System.StringComparison.Ordinal))
        .Select(text => text[^1..])
        .ToArray();

    /// <summary>A model gives the arrangement, the sizes, the selection and the panes' flags.</summary>
    [AvaloniaFact]
    public void AModel_BecomesTheLayout()
    {
        DockPaneModel second = Pane("B");
        second.CanClose = false;
        second.CanMove = false;
        using DockingDriver docking = new(new DockingHost
        {
            LayoutRoot = new DockSplitModel
            {
                Orientation = Orientation.Horizontal,
                FirstSize = new GridLength(200),
                SecondSize = new GridLength(1, GridUnitType.Star),
                First = new DockTabGroupModel { Panes = { Pane("A"), second }, SelectedPane = second },
                Second = new DockSplitModel
                {
                    Orientation = Orientation.Vertical,
                    First = new DockTabGroupModel { Panes = { Pane("C") } },
                    Second = new DockTabGroupModel { Panes = { Pane("D") } },
                },
            },
        });

        Assert.Equal("H(A+B*|V(C*|D*))", docking.Layout);
        Assert.Equal(["B", "C", "D"], ContentsOf(docking));
        Assert.Equal(200, docking.AreaOf("A").Width);
        Assert.Equal(docking.AreaOf("C").Height, docking.AreaOf("D").Height, tolerance: 1);
        var pane = docking.Groups[0].Panes[1];
        Assert.False(pane.CanClose);
        Assert.False(pane.CanMove);
    }

    /// <summary>A click on a tab selects its pane and shows its content.</summary>
    [AvaloniaFact]
    public void AClickOnATab_SelectsItsPane()
    {
        using var docking = ShowTwoGroups();
        Assert.Equal("H(A*+B|C*)", docking.Layout);

        docking.Click(docking.TabOf("B"));

        Assert.Equal("H(A+B*|C*)", docking.Layout);
        Assert.Equal(["B", "C"], ContentsOf(docking));
    }

    /// <summary>
    /// A pane dropped on the middle of another group becomes its selected tab; on an edge, it gets half of the
    /// group's space on that side. The preview covers the space it will get.
    /// </summary>
    /// <param name="zone">Where the pane is dropped.</param>
    /// <param name="expected">The layout afterwards.</param>
    [AvaloniaTheory]
    [InlineData(DockPosition.Center, "H(B*|C+A*)")]
    [InlineData(DockPosition.Left, "H(B*|H(A*|C*))")]
    [InlineData(DockPosition.Right, "H(B*|H(C*|A*))")]
    [InlineData(DockPosition.Top, "H(B*|V(A*|C*))")]
    [InlineData(DockPosition.Bottom, "H(B*|V(C*|A*))")]
    public void APaneDroppedOnAnotherGroup_GoesWhereItWasDropped(DockPosition zone, string expected)
    {
        using var docking = ShowTwoGroups();
        var area = docking.AreaOf("C");
        var target = docking.ZoneOf("C", zone);

        docking.Drag("A", target);
        docking.Window.UpdateLayout();
        var preview = docking.Preview;
        Assert.True(preview.IsVisible);
        Assert.Equal(zone is DockPosition.Left or DockPosition.Right ? area.Width / 2 : area.Width, preview.Bounds.Width, tolerance: 1);
        Assert.Equal(zone is DockPosition.Top or DockPosition.Bottom ? area.Height / 2 : area.Height, preview.Bounds.Height, tolerance: 1);
        var corner = preview.TranslatePoint(default, docking.Window);
        Assert.Equal(zone == DockPosition.Right ? area.Center.X : area.X, corner?.X ?? double.NaN, tolerance: 1);
        Assert.Equal(zone == DockPosition.Bottom ? area.Center.Y : area.Y, corner?.Y ?? double.NaN, tolerance: 1);

        docking.Release(target);

        Assert.Equal(expected, docking.Layout);
        Assert.False(docking.Preview.IsVisible);
        Assert.Contains("A", ContentsOf(docking));
    }

    /// <summary>A group that loses its last pane to another one leaves its space to its neighbour.</summary>
    [AvaloniaFact]
    public void AGroupDraggedEmpty_Collapses()
    {
        using var docking = ShowTwoGroups();
        var whole = docking.AreaOf("A").Union(docking.AreaOf("C"));

        docking.DragAndDrop("C", docking.ZoneOf("A", DockPosition.Center));

        Assert.Equal("A+B+C*", docking.Layout);
        Assert.Equal(whole, docking.AreaOf("A"));
    }

    /// <summary>A nested group that is emptied collapses in place, and the rest of the layout stays.</summary>
    [AvaloniaFact]
    public void ANestedGroupDraggedEmpty_LeavesTheRest()
    {
        using var docking = ShowTwoGroups();
        docking.DragAndDrop("B", docking.ZoneOf("C", DockPosition.Bottom));
        Assert.Equal("H(A*|V(C*|B*))", docking.Layout);

        docking.DragAndDrop("C", docking.ZoneOf("A", DockPosition.Center));

        Assert.Equal("H(A+C*|B*)", docking.Layout);
    }

    /// <summary>Dropping a pane where it already is changes nothing, and neither does dropping it nowhere.</summary>
    /// <param name="header">The pane dragged.</param>
    /// <param name="zone">The zone of its own group it is dropped on, or <see langword="null"/> for outside the window.</param>
    [AvaloniaTheory]
    [InlineData("B", DockPosition.Center)]
    [InlineData("C", DockPosition.Center)]
    [InlineData("C", DockPosition.Left)]
    [InlineData("C", DockPosition.Bottom)]
    [InlineData("B", null)]
    public void ADropThatMeansNothing_ChangesNothing(string header, DockPosition? zone)
    {
        using var docking = ShowTwoGroups();
        docking.Click(docking.TabOf(header));
        var before = docking.Layout;

        docking.DragAndDrop(header, zone is { } own ? docking.ZoneOf(header, own) : new Point(-50, -50));

        Assert.Equal(before, docking.Layout);
    }

    /// <summary>The close button closes its pane and selects a neighbour; the last pane closes its group.</summary>
    [AvaloniaFact]
    public void TheCloseButton_ClosesItsPane()
    {
        using var docking = ShowTwoGroups();

        docking.Click(docking.CloseButtonOf("A"));
        Assert.Equal("H(B*|C*)", docking.Layout);
        Assert.Equal(["B", "C"], ContentsOf(docking));

        docking.Click(docking.CloseButtonOf("B"));
        Assert.Equal("C*", docking.Layout);

        docking.Click(docking.CloseButtonOf("C"));
        Assert.Equal("", docking.Layout);
    }

    /// <summary>Closing a pane in the background leaves the selected one alone.</summary>
    [AvaloniaFact]
    public void ClosingAnotherPane_KeepsTheSelection()
    {
        using var docking = ShowTwoGroups();

        docking.Click(docking.CloseButtonOf("B"));

        Assert.Equal("H(A*|C*)", docking.Layout);
    }

    /// <summary>A pane that cannot be closed has no close button. The application can still close it.</summary>
    [AvaloniaFact]
    public void APaneThatCannotClose_HasNoButton()
    {
        DockPane fixedPane = new() { Header = "A", CanClose = false };
        using DockingDriver docking = new(new DockingHost { Panes = { fixedPane, new DockPane { Header = "B" } } });
        Assert.False(docking.CloseButtonOf("A").IsVisible);
        Assert.True(docking.CloseButtonOf("B").IsVisible);

        docking.Host.ClosePane(fixedPane);

        Assert.Equal("B*", docking.Layout);
    }

    /// <summary>A pane that cannot be moved stays, and other panes can still be dropped on its group.</summary>
    [AvaloniaFact]
    public void APaneThatCannotMove_Stays()
    {
        DockPane fixedPane = new() { Header = "A", CanMove = false };
        using DockingDriver docking = new(new DockingHost { Panes = { fixedPane, new DockPane { Header = "B" } } });

        docking.Drag("A", docking.ZoneOf("B", DockPosition.Left));
        Assert.False(docking.Preview.IsVisible);
        docking.Release(docking.ZoneOf("B", DockPosition.Left));
        Assert.Equal("A*+B", docking.Layout);

        docking.DragAndDrop("B", docking.ZoneOf("A", DockPosition.Right));
        Assert.Equal("H(A*|B*)", docking.Layout);
    }
}
