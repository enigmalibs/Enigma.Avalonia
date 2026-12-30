using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Docking;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// Dragging a pane by its tab, with the mouse of the headless platform: the presses are hit-tested and the
/// pointer captured as in a real window.
/// </summary>
public sealed class DockingDragTests : IDisposable
{
    /// <summary>The host under test, holding one group with the panes A and B.</summary>
    private readonly DockingHost _host = new();

    /// <summary>The window showing <see cref="_host"/>.</summary>
    private readonly Window _window;

    /// <summary>The pointer of the last press, which a test takes the capture away from.</summary>
    private IPointer? _pointer;

    /// <summary>Shows a host with two panes in one group.</summary>
    public DockingDragTests()
    {
        _host.Panes.Add(new DockPane { Header = "A", PaneContent = "a" });
        _host.Panes.Add(new DockPane { Header = "B", PaneContent = "b" });
        _window = ControlCatalog.Realise(_host);
        _window.AddHandler(InputElement.PointerPressedEvent, (_, e) => _pointer = e.Pointer, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    /// <summary>Closes the window.</summary>
    public void Dispose() => _window.Close();

    /// <summary>Gets the groups currently in the layout, in visual order.</summary>
    private IReadOnlyList<DockTabGroup> Groups => _host.GetVisualDescendants().OfType<DockTabGroup>().ToList();

    /// <summary>Gets the drop preview.</summary>
    private Border Preview => _host.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_DropOverlay");

    /// <summary>Gets a point on a pane's tab.</summary>
    /// <param name="header">The header of the pane.</param>
    /// <returns>The point, in window coordinates.</returns>
    private Point TabOf(string header)
    {
        var tab = _host.GetVisualDescendants().OfType<ListBoxItem>().Single(item => item.Content is DockPane pane && Equals(pane.Header, header));
        return tab.TranslatePoint(new Point(6, 6), _window) ?? throw new InvalidOperationException($"The tab of {header} is not in the window.");
    }

    /// <summary>Presses the left button on a pane's tab and moves the pointer, without releasing it.</summary>
    /// <param name="header">The header of the pane.</param>
    /// <param name="target">Where to move to, in window coordinates.</param>
    private void Drag(string header, Point target)
    {
        var start = TabOf(header);

        _window.MouseDown(start, MouseButton.Left);
        _window.MouseMove(start + new Point(20, 20), RawInputModifiers.LeftMouseButton);
        Move(target);
    }

    /// <summary>Moves the pointer with the left button held.</summary>
    /// <param name="target">Where to move to, in window coordinates.</param>
    private void Move(Point target)
    {
        _window.MouseMove(target, RawInputModifiers.LeftMouseButton);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Releases the left button.</summary>
    /// <param name="target">Where the pointer is, in window coordinates.</param>
    private void Release(Point target)
    {
        _window.MouseUp(target, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Gets a point in the left drop zone of the only group.</summary>
    private Point LeftEdge => new(20, _window.Bounds.Height / 2);

    /// <summary>A pane dropped on an edge splits the group, and the preview shows only during the drag.</summary>
    [AvaloniaFact]
    public void ADropOnAnEdge_SplitsTheGroup()
    {
        Drag("B", LeftEdge);
        Assert.True(Preview.IsVisible);

        Release(LeftEdge);

        Assert.False(Preview.IsVisible);
        Assert.Equal(["B", "A"], Groups.Select(group => group.Panes.Single().Header));
    }

    /// <summary>
    /// Another window or a dialog can take the pointer in the middle of a drag, and then no release comes.
    /// The drag is over: neither the preview nor a later click may still act on the layout.
    /// </summary>
    [AvaloniaFact]
    public void LosingTheCapture_AbandonsTheDrag()
    {
        Drag("B", LeftEdge);
        Assert.True(Preview.IsVisible);

        Assert.NotNull(_pointer);
        _pointer.Capture(null);
        Assert.False(Preview.IsVisible);

        Move(LeftEdge + new Point(0, 10));
        Assert.False(Preview.IsVisible);

        Release(LeftEdge);
        Assert.Equal(2, Assert.Single(Groups).Panes.Count);
    }

    /// <summary>A move without the left button means the release went elsewhere.</summary>
    [AvaloniaFact]
    public void AMoveWithoutTheButton_AbandonsTheDrag()
    {
        Drag("B", LeftEdge);

        _window.MouseMove(LeftEdge + new Point(0, 10), RawInputModifiers.None);

        Assert.False(Preview.IsVisible);
        Release(LeftEdge);
        Assert.Equal(2, Assert.Single(Groups).Panes.Count);
    }

    /// <summary>A press whose capture is taken away before the threshold starts no drag afterwards.</summary>
    [AvaloniaFact]
    public void LosingTheCaptureBeforeTheThreshold_ForgetsThePress()
    {
        var start = TabOf("B");
        _window.MouseDown(start, MouseButton.Left);
        Assert.NotNull(_pointer);
        _pointer.Capture(null);

        _window.MouseMove(start + new Point(10, 0), RawInputModifiers.LeftMouseButton);
        Move(LeftEdge);

        Assert.False(Preview.IsVisible);
        Release(LeftEdge);
        Assert.Equal(2, Assert.Single(Groups).Panes.Count);
    }
}
