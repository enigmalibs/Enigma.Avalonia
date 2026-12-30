using System;
using System.Linq;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Enigma.Avalonia.Desktop.Controls.Docking;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The course of a drag: when it starts, when it is abandoned, and when the preview shows.
/// </summary>
public sealed class DockingDragTests : IDisposable
{
    /// <summary>A host holding one group with the panes A and B.</summary>
    private readonly DockingDriver _docking = new(new DockingHost
    {
        Panes = { new DockPane { Header = "A", PaneContent = "a" }, new DockPane { Header = "B", PaneContent = "b" } },
    });

    /// <summary>Closes the window.</summary>
    public void Dispose() => _docking.Dispose();

    /// <summary>Gets a point in the left drop zone of the only group.</summary>
    private Point LeftEdge => new(20, _docking.Window.Bounds.Height / 2);

    /// <summary>A pane dropped on an edge splits the group, and the preview shows only during the drag.</summary>
    [AvaloniaFact]
    public void ADropOnAnEdge_SplitsTheGroup()
    {
        _docking.Drag("B", LeftEdge);
        Assert.True(_docking.Preview.IsVisible);

        _docking.Release(LeftEdge);

        Assert.False(_docking.Preview.IsVisible);
        Assert.Equal(["B", "A"], _docking.Groups.Select(group => group.Panes.Single().Header));
    }

    /// <summary>
    /// Another window or a dialog can take the pointer in the middle of a drag, and then no release comes.
    /// The drag is over: neither the preview nor a later click may still act on the layout.
    /// </summary>
    [AvaloniaFact]
    public void LosingTheCapture_AbandonsTheDrag()
    {
        _docking.Drag("B", LeftEdge);
        Assert.True(_docking.Preview.IsVisible);

        Assert.NotNull(_docking.Pointer);
        _docking.Pointer.Capture(null);
        Assert.False(_docking.Preview.IsVisible);

        _docking.Move(LeftEdge + new Point(0, 10));
        Assert.False(_docking.Preview.IsVisible);

        _docking.Release(LeftEdge);
        Assert.Equal(2, Assert.Single(_docking.Groups).Panes.Count);
    }

    /// <summary>A move without the left button means the release went elsewhere.</summary>
    [AvaloniaFact]
    public void AMoveWithoutTheButton_AbandonsTheDrag()
    {
        _docking.Drag("B", LeftEdge);

        _docking.Window.MouseMove(LeftEdge + new Point(0, 10), RawInputModifiers.None);

        Assert.False(_docking.Preview.IsVisible);
        _docking.Release(LeftEdge);
        Assert.Equal(2, Assert.Single(_docking.Groups).Panes.Count);
    }

    /// <summary>A press whose capture is taken away before the threshold starts no drag afterwards.</summary>
    [AvaloniaFact]
    public void LosingTheCaptureBeforeTheThreshold_ForgetsThePress()
    {
        var start = _docking.TabOf("B");
        _docking.Window.MouseDown(start, MouseButton.Left);
        Assert.NotNull(_docking.Pointer);
        _docking.Pointer.Capture(null);

        _docking.Window.MouseMove(start + new Point(10, 0), RawInputModifiers.LeftMouseButton);
        _docking.Move(LeftEdge);

        Assert.False(_docking.Preview.IsVisible);
        _docking.Release(LeftEdge);
        Assert.Equal(2, Assert.Single(_docking.Groups).Panes.Count);
    }
}
