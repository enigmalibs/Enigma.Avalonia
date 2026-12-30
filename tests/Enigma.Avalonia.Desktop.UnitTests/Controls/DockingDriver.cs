using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Docking;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// Shows a docking host in a window and handles it as a user does, with the mouse of the headless platform:
/// presses are hit-tested and the pointer is captured as in a real window.
/// </summary>
internal sealed class DockingDriver : IDisposable
{
    /// <summary>Shows a docking host.</summary>
    /// <param name="host">The host.</param>
    public DockingDriver(DockingHost host)
    {
        Host = host;
        Window = ControlCatalog.Realise(host);
        Window.AddHandler(InputElement.PointerPressedEvent, (_, e) => Pointer = e.Pointer, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    /// <summary>Gets the host.</summary>
    public DockingHost Host { get; }

    /// <summary>Gets the window showing <see cref="Host"/>.</summary>
    public Window Window { get; }

    /// <summary>Gets the pointer of the last press, which a test may take the capture away from.</summary>
    public IPointer? Pointer { get; private set; }

    /// <summary>Gets the groups in the layout, in visual order.</summary>
    public IReadOnlyList<DockTabGroup> Groups => Host.GetVisualDescendants().OfType<DockTabGroup>().ToList();

    /// <summary>Gets the drop preview.</summary>
    public Border Preview => Host.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_DropOverlay");

    /// <summary>
    /// Gets the layout in a line: <c>A+B*</c> is a group with the pane B selected, <c>H(…|…)</c> two parts side
    /// by side, and <c>V(…|…)</c> one above the other.
    /// </summary>
    public string Layout
    {
        get
        {
            Window.UpdateLayout();
            return Describe(Host.GetVisualDescendants().OfType<Control>().FirstOrDefault(control => control is DockTabGroup or DockSplitContainer));
        }
    }

    /// <summary>Closes the window.</summary>
    public void Dispose() => Window.Close();

    /// <summary>Gets a point on a pane's tab.</summary>
    /// <param name="header">The header of the pane.</param>
    /// <returns>The point, in window coordinates.</returns>
    public Point TabOf(string header) => InWindow(Tab(header), new Point(6, 6));

    /// <summary>Gets the close button on a pane's tab.</summary>
    /// <param name="header">The header of the pane.</param>
    /// <returns>The button.</returns>
    public Button CloseButtonOf(string header)
        => Tab(header).GetVisualDescendants().OfType<Button>().Single(button => button.Classes.Contains("dock-pane-close"));

    /// <summary>Gets a point in one of the drop zones of a group.</summary>
    /// <param name="header">The header of a pane in the group.</param>
    /// <param name="zone">The zone.</param>
    /// <returns>The point, in window coordinates.</returns>
    public Point ZoneOf(string header, DockPosition zone)
    {
        var size = GroupOf(header).Bounds.Size;
        var (x, y) = zone switch
        {
            DockPosition.Left => (0.1, 0.5),
            DockPosition.Right => (0.9, 0.5),
            DockPosition.Top => (0.5, 0.1),
            DockPosition.Bottom => (0.5, 0.9),
            _ => (0.5, 0.5),
        };
        return InWindow(GroupOf(header), new Point(size.Width * x, size.Height * y));
    }

    /// <summary>Gets the area of a group.</summary>
    /// <param name="header">The header of a pane in the group.</param>
    /// <returns>The area, in window coordinates.</returns>
    public Rect AreaOf(string header) => new(InWindow(GroupOf(header), default), GroupOf(header).Bounds.Size);

    /// <summary>Clicks the left button.</summary>
    /// <param name="target">Where, in window coordinates.</param>
    public void Click(Point target)
    {
        Window.MouseDown(target, MouseButton.Left);
        Release(target);
    }

    /// <summary>Clicks a control in its middle.</summary>
    /// <param name="control">The control.</param>
    public void Click(Control control) => Click(InWindow(control, new Point(control.Bounds.Width / 2, control.Bounds.Height / 2)));

    /// <summary>Drags a pane by its tab and drops it.</summary>
    /// <param name="header">The header of the pane.</param>
    /// <param name="target">Where to drop it, in window coordinates.</param>
    public void DragAndDrop(string header, Point target)
    {
        Drag(header, target);
        Release(target);
    }

    /// <summary>Presses the left button on a pane's tab and moves the pointer, without releasing it.</summary>
    /// <param name="header">The header of the pane.</param>
    /// <param name="target">Where to move to, in window coordinates.</param>
    public void Drag(string header, Point target)
    {
        var start = TabOf(header);

        Window.MouseDown(start, MouseButton.Left);
        Window.MouseMove(start + new Point(20, 20), RawInputModifiers.LeftMouseButton);
        Move(target);
    }

    /// <summary>Moves the pointer with the left button held.</summary>
    /// <param name="target">Where to move to, in window coordinates.</param>
    public void Move(Point target)
    {
        Window.MouseMove(target, RawInputModifiers.LeftMouseButton);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Releases the left button.</summary>
    /// <param name="target">Where the pointer is, in window coordinates.</param>
    public void Release(Point target)
    {
        Window.MouseUp(target, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        Window.UpdateLayout();
    }

    /// <summary>Gets the tab of a pane.</summary>
    /// <param name="header">The header of the pane.</param>
    private ListBoxItem Tab(string header)
        => Host.GetVisualDescendants().OfType<ListBoxItem>().Single(item => item.Content is DockPane pane && pane.Header == header);

    /// <summary>Gets the group a pane is in.</summary>
    /// <param name="header">The header of the pane.</param>
    private DockTabGroup GroupOf(string header) => Groups.Single(group => group.Panes.Any(pane => pane.Header == header));

    /// <summary>Translates a point of a control to window coordinates.</summary>
    /// <param name="control">The control.</param>
    /// <param name="point">The point, in the control's coordinates.</param>
    private Point InWindow(Control control, Point point)
        => control.TranslatePoint(point, Window) ?? throw new InvalidOperationException($"{control} is not in the window.");

    /// <summary>Describes a part of the layout.</summary>
    /// <param name="node">The group or the split, or <see langword="null"/> when there is none.</param>
    private static string Describe(Control? node) => node switch
    {
        DockTabGroup group => string.Join('+', group.Panes.Select(pane => pane == group.SelectedPane ? $"{pane.Header}*" : pane.Header)),
        DockSplitContainer { Orientation: Orientation.Horizontal } split => $"H({Describe(split.First)}|{Describe(split.Second)})",
        DockSplitContainer split => $"V({Describe(split.First)}|{Describe(split.Second)})",
        null => "",
        _ => throw new InvalidOperationException($"{node} does not belong in a layout."),
    };
}
