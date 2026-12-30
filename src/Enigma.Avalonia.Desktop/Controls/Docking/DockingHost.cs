using System;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;

namespace Enigma.Avalonia.Desktop.Controls.Docking;

/// <summary>
/// A templated control that hosts a tree of <see cref="DockTabGroup"/> and
/// <see cref="DockSplitContainer"/> controls, and manages drag-and-drop re-docking
/// of <see cref="DockPane"/> instances within the layout.
/// </summary>
public class DockingHost : TemplatedControl
{
    /// <summary>The layout shown in <c>PART_RootHost</c>, or <see langword="null"/> without a template that has this part.</summary>
    private DockLayoutTree? _layout;

    /// <summary>The <c>PART_DropOverlay</c> border displayed as a visual hint for the current drop target zone.</summary>
    private Border? _dropOverlay;

    /// <summary>The <c>PART_RootPanel</c> Panel used to capture global pointer events during a drag operation.</summary>
    private Panel? _rootPanel;

    /// <summary>
    /// Indicates whether a layout has been shown. From then on it belongs to the user, who may have moved or
    /// closed panes, and a new template takes it over.
    /// </summary>
    private bool _hasLayout;

    /// <summary>The active drag session, or <see langword="null"/> when no drag is in progress.</summary>
    private DockDragSession? _dragSession;

    /// <summary>Gets the flat list of <see cref="DockPane"/> instances declared as content children.</summary>
    [Content]
    public AvaloniaList<DockPane> Panes { get; } = new();

    /// <summary>Defines the <see cref="LayoutRoot"/> property.</summary>
    public static readonly StyledProperty<DockLayoutNode?> LayoutRootProperty =
        AvaloniaProperty.Register<DockingHost, DockLayoutNode?>(nameof(LayoutRoot));

    /// <summary>Gets or sets the root layout model node used to build the docking UI declaratively.</summary>
    public DockLayoutNode? LayoutRoot
    {
        get => GetValue(LayoutRootProperty);
        set => SetValue(LayoutRootProperty, value);
    }

    /// <summary>
    /// Finds template parts <c>PART_RootHost</c>, <c>PART_DropOverlay</c>, and <c>PART_RootPanel</c>,
    /// wires global pointer events for drag-and-drop, then initializes the layout, or moves the current one
    /// from the previous template.
    /// </summary>
    /// <param name="e">The template applied event data.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_rootPanel is not null)
        {
            _rootPanel.RemoveHandler(PointerMovedEvent, OnRootPointerMoved);
            _rootPanel.RemoveHandler(PointerReleasedEvent, OnRootPointerReleased);
            _rootPanel.PointerCaptureLost -= OnRootPointerCaptureLost;
        }

        EndDrag();

        var root = _layout?.Root;
        if (_layout is not null)
            _layout.Root = null;

        _layout = e.NameScope.Find<ContentControl>("PART_RootHost") is { } rootHost
            ? new DockLayoutTree(rootHost, WireGroup, UnwireGroup)
            : null;
        _dropOverlay = e.NameScope.Find<Border>("PART_DropOverlay");
        _rootPanel = e.NameScope.Find<Panel>("PART_RootPanel");

        if (_rootPanel is not null)
        {
            _rootPanel.AddHandler(PointerMovedEvent, OnRootPointerMoved, RoutingStrategies.Bubble, true);
            _rootPanel.AddHandler(PointerReleasedEvent, OnRootPointerReleased, RoutingStrategies.Bubble, true);
            _rootPanel.PointerCaptureLost += OnRootPointerCaptureLost;
        }

        if (!_hasLayout)
            InitializeLayout();
        else if (_layout is not null)
            _layout.Root = root;
    }

    /// <summary>
    /// Rebuilds the visual layout tree from the model when <see cref="LayoutRoot"/> changes.
    /// </summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == LayoutRootProperty)
        {
            BuildLayoutFromModel();
        }
    }

    /// <summary>
    /// Sets the root of the docking layout tree to the given control and wires all
    /// contained <see cref="DockTabGroup"/> instances.
    /// </summary>
    /// <param name="root">The control to use as the root of the layout.</param>
    /// <exception cref="InvalidOperationException">Thrown if called before the control template has been applied.</exception>
    public void SetRootLayout(Control root)
    {
        if (_layout == null)
            throw new InvalidOperationException("Cannot set layout before OnApplyTemplate");

        ShowLayout(root);
    }

    /// <summary>Makes the given control the layout, and wires its groups in place of those of the previous one.</summary>
    /// <param name="root">The root of the layout.</param>
    private void ShowLayout(Control root)
    {
        if (_layout == null)
            return;

        _layout.Show(root);
        _hasLayout = true;
    }

    /// <summary>Builds the visual layout tree from the current <see cref="LayoutRoot"/> model and sets it as the root content.</summary>
    private void BuildLayoutFromModel()
    {
        if (_layout == null || LayoutRoot == null)
            return;

        var visualRoot = DockLayoutBuilder.Build(LayoutRoot);
        if (visualRoot != null)
            ShowLayout(visualRoot);
    }

    /// <summary>
    /// Initializes the root layout from the model (if set), falls back to a single tab group containing all <see cref="Panes"/>,
    /// or wires the content the template came with.
    /// </summary>
    private void InitializeLayout()
    {
        if (_layout == null)
            return;

        // If LayoutRoot model is set, build from model
        if (LayoutRoot != null)
        {
            BuildLayoutFromModel();
            return;
        }

        // If no panes, nothing to do
        if (Panes.Count == 0)
            return;

        // A template may bring its own layout
        if (_layout.Root is { } content)
        {
            ShowLayout(content);
            return;
        }

        // Default: single group with all panes
        var group = new DockTabGroup();
        foreach (var pane in Panes)
            group.Panes.Add(pane);

        ShowLayout(group);
    }

    /// <summary>
    /// Subscribes to drag and close events on the given <see cref="DockTabGroup"/>, once however often it is
    /// wired: an application may reuse a group in the next layout.
    /// </summary>
    /// <param name="group">The group to wire.</param>
    private void WireGroup(DockTabGroup group)
    {
        UnwireGroup(group);
        group.PaneDragStarted += OnPaneDragStarted;
        group.PaneCloseRequested += OnPaneCloseRequested;
    }

    /// <summary>Unsubscribes drag and close events from the given <see cref="DockTabGroup"/>.</summary>
    /// <param name="group">The group to unwire.</param>
    private void UnwireGroup(DockTabGroup group)
    {
        group.PaneDragStarted -= OnPaneDragStarted;
        group.PaneCloseRequested -= OnPaneCloseRequested;
    }

    /// <summary>Starts a drag session when a pane tab is dragged beyond the drag threshold.</summary>
    private void OnPaneDragStarted(object? sender, DockTabGroupEventArgs e)
    {
        if (_rootPanel == null || _dropOverlay == null)
            return;

        _dragSession = new DockDragSession(e.Pane, e.SourceGroup);
        _dropOverlay.IsVisible = false;

        e.Pointer?.Capture(_rootPanel);
    }

    /// <summary>
    /// Handles pointer movement during a drag session. Hit-tests tab groups, determines the drop zone,
    /// and repositions the drop overlay indicator.
    /// </summary>
    private void OnRootPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_dragSession == null || _dropOverlay == null || _rootPanel == null)
            return;

        if (!e.GetCurrentPoint(_rootPanel).Properties.IsLeftButtonPressed)
        {
            EndDrag();
            return;
        }

        var position = e.GetPosition(_rootPanel);
        var targetGroup = HitTestTabGroup(position);

        if (targetGroup == null)
        {
            _dropOverlay.IsVisible = false;
            _dragSession.TargetGroup = null;
            _dragSession.TargetPosition = DockPosition.Center;
            return;
        }

        _dragSession.TargetGroup = targetGroup;

        // Determine drop zone based on pointer position relative to target
        var groupBounds = targetGroup.Bounds;
        var groupTopLeft = targetGroup.TranslatePoint(new Point(0, 0), _rootPanel);
        if (groupTopLeft == null)
        {
            _dropOverlay.IsVisible = false;
            return;
        }

        var relativePos = position - groupTopLeft.Value;
        var zone = DetermineDropZone(relativePos, groupBounds.Width, groupBounds.Height);
        _dragSession.TargetPosition = zone;

        // Position and show overlay
        ShowDropOverlay(groupTopLeft.Value, groupBounds.Width, groupBounds.Height, zone);
    }

    /// <summary>Finalises a drag session on pointer release, executing the drop if a valid target group is present.</summary>
    private void OnRootPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        // Taken first: giving the capture back raises PointerCaptureLost, which ends the drag.
        var session = EndDrag();
        if (session == null)
            return;

        e.Pointer.Capture(null);

        if (session.TargetGroup is { } targetGroup)
            _layout?.Move(session.Pane, session.SourceGroup, targetGroup, session.TargetPosition);
    }

    /// <summary>Abandons the drag when something else takes the pointer: no release will come to end it.</summary>
    private void OnRootPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e) => EndDrag();

    /// <summary>Ends the drag session, if there is one, and hides the drop overlay.</summary>
    /// <returns>The session that was running, or <see langword="null"/>.</returns>
    private DockDragSession? EndDrag()
    {
        var session = _dragSession;
        _dragSession = null;

        if (_dropOverlay != null)
            _dropOverlay.IsVisible = false;

        return session;
    }

    /// <summary>
    /// Determines the <see cref="DockPosition"/> based on how far <paramref name="relativePos"/> is from the
    /// edges of the target group. The outer 25 % of each edge maps to a directional zone; the centre maps to <see cref="DockPosition.Center"/>.
    /// </summary>
    /// <param name="relativePos">The pointer position relative to the target group's top-left corner.</param>
    /// <param name="width">The width of the target group in canvas pixels.</param>
    /// <param name="height">The height of the target group in canvas pixels.</param>
    /// <returns>The <see cref="DockPosition"/> for the current pointer location.</returns>
    private DockPosition DetermineDropZone(Point relativePos, double width, double height)
    {
        double edgeBand = 0.25;

        double leftBand = width * edgeBand;
        double rightBand = width * (1 - edgeBand);
        double topBand = height * edgeBand;
        double bottomBand = height * (1 - edgeBand);

        if (relativePos.X < leftBand)
            return DockPosition.Left;
        if (relativePos.X > rightBand)
            return DockPosition.Right;
        if (relativePos.Y < topBand)
            return DockPosition.Top;
        if (relativePos.Y > bottomBand)
            return DockPosition.Bottom;

        return DockPosition.Center;
    }

    /// <summary>Positions and shows the drop overlay to cover the half of the target group corresponding to <paramref name="zone"/>.</summary>
    /// <param name="groupOrigin">The top-left corner of the target group in root-panel space.</param>
    /// <param name="groupWidth">The width of the target group.</param>
    /// <param name="groupHeight">The height of the target group.</param>
    /// <param name="zone">The current drop zone that determines which half is highlighted.</param>
    private void ShowDropOverlay(Point groupOrigin, double groupWidth, double groupHeight, DockPosition zone)
    {
        if (_dropOverlay == null)
            return;

        double x = groupOrigin.X;
        double y = groupOrigin.Y;
        double w = groupWidth;
        double h = groupHeight;

        switch (zone)
        {
            case DockPosition.Left:
                w = groupWidth * 0.5;
                break;
            case DockPosition.Right:
                x += groupWidth * 0.5;
                w = groupWidth * 0.5;
                break;
            case DockPosition.Top:
                h = groupHeight * 0.5;
                break;
            case DockPosition.Bottom:
                y += groupHeight * 0.5;
                h = groupHeight * 0.5;
                break;
        }

        _dropOverlay.Width = w;
        _dropOverlay.Height = h;
        _dropOverlay.RenderTransform = new TranslateTransform(x, y);
        _dropOverlay.IsVisible = true;
    }

    /// <summary>Returns the <see cref="DockTabGroup"/> whose bounds contain <paramref name="position"/> in root-panel space, or <see langword="null"/> if none.</summary>
    /// <param name="position">The position in root-panel space to test.</param>
    private DockTabGroup? HitTestTabGroup(Point position)
    {
        if (_rootPanel == null || _layout == null)
            return null;

        foreach (var group in _layout.Groups)
        {
            var topLeft = group.TranslatePoint(new Point(0, 0), _rootPanel);
            if (topLeft == null) continue;

            var bounds = new Rect(topLeft.Value, group.Bounds.Size);
            if (bounds.Contains(position))
                return group;
        }

        return null;
    }

    /// <summary>
    /// Finds the group containing the given pane, removes it, and collapses the group if it becomes empty.
    /// </summary>
    /// <param name="pane">The pane to close.</param>
    public void ClosePane(DockPane pane) => _layout?.Close(pane);

    /// <summary>Handles a close request from a tab group by forwarding to <see cref="ClosePane"/>.</summary>
    private void OnPaneCloseRequested(object? sender, DockTabGroupEventArgs e)
    {
        ClosePane(e.Pane);
    }

    /// <summary>Encapsulates the state of an in-progress pane drag operation within the docking host.</summary>
    private class DockDragSession
    {
        /// <summary>Gets the pane being dragged.</summary>
        public DockPane Pane { get; }

        /// <summary>Gets the group from which the pane originated.</summary>
        public DockTabGroup SourceGroup { get; }

        /// <summary>Gets or sets the group currently under the pointer, or <see langword="null"/> if none.</summary>
        public DockTabGroup? TargetGroup { get; set; }

        /// <summary>Gets or sets the drop position relative to the target group.</summary>
        public DockPosition TargetPosition { get; set; } = DockPosition.Center;

        /// <summary>
        /// Initializes a new drag session for the given pane and source group.
        /// </summary>
        /// <param name="pane">The pane being dragged.</param>
        /// <param name="sourceGroup">The group that owns the pane at the start of the drag.</param>
        public DockDragSession(DockPane pane, DockTabGroup sourceGroup)
        {
            Pane = pane;
            SourceGroup = sourceGroup;
        }
    }
}
