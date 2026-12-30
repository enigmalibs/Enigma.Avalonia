using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Enigma.Avalonia.Desktop.Controls.Docking;

/// <summary>
/// The layout of a docking host: groups of panes, and the splits that share the space between them. Moves and
/// closes panes, and adds and removes the groups and splits this takes.
/// </summary>
/// <param name="host">The control that shows the root of the layout.</param>
/// <param name="groupAdded">Called with every group that joins the layout.</param>
/// <param name="groupRemoved">Called with every group that leaves the layout.</param>
internal sealed class DockLayoutTree(ContentControl host, Action<DockTabGroup> groupAdded, Action<DockTabGroup> groupRemoved)
{
    /// <summary>Gets or sets the root of the layout, without a word to the groups that join or leave it.</summary>
    public Control? Root
    {
        get => host.Content as Control;
        set => host.Content = value;
    }

    /// <summary>Gets the groups in the layout, in visual order.</summary>
    public List<DockTabGroup> Groups
    {
        get
        {
            List<DockTabGroup> groups = [];
            CollectTabGroups(Root, groups);
            return groups;
        }
    }

    /// <summary>Makes the given control the layout, in place of the current one.</summary>
    /// <param name="root">The root of the layout.</param>
    public void Show(Control root)
    {
        Groups.ForEach(groupRemoved);
        Root = root;
        Groups.ForEach(groupAdded);
    }

    /// <summary>
    /// Moves a pane to a group, as a tab when it is dropped on the centre, or into a new group on that side of it.
    /// </summary>
    /// <param name="pane">The pane.</param>
    /// <param name="sourceGroup">The group the pane is in.</param>
    /// <param name="targetGroup">The group the pane is dropped on.</param>
    /// <param name="position">Where on that group it is dropped.</param>
    public void Move(DockPane pane, DockTabGroup sourceGroup, DockTabGroup targetGroup, DockPosition position)
    {
        // Drop on own group at center → no-op
        if (sourceGroup == targetGroup && position == DockPosition.Center)
            return;

        // Drop on own group at edge with single pane → no-op
        if (sourceGroup == targetGroup && sourceGroup.Panes.Count <= 1)
            return;

        TakeOut(pane, sourceGroup);

        if (position == DockPosition.Center)
        {
            // Move to target group as new tab
            targetGroup.Panes.Add(pane);
            targetGroup.SelectedPane = pane;
        }
        else
        {
            // Split target group
            SplitGroup(targetGroup, pane, position);
        }

        // Collapse empty groups
        if (sourceGroup.Panes.Count == 0)
            CollapseEmptyGroup(sourceGroup);
    }

    /// <summary>Removes a pane, and its group when nothing else is in it.</summary>
    /// <param name="pane">The pane. Nothing happens when it is not in the layout.</param>
    public void Close(DockPane pane)
    {
        if (Groups.Find(candidate => candidate.Panes.Contains(pane)) is not { } group)
            return;

        TakeOut(pane, group);

        if (group.Panes.Count == 0)
            CollapseEmptyGroup(group);
    }

    /// <summary>Takes a pane out of its group, and selects a neighbour if it was the selected one.</summary>
    /// <param name="pane">The pane.</param>
    /// <param name="group">The group it is in.</param>
    private static void TakeOut(DockPane pane, DockTabGroup group)
    {
        // Switch selection away first so the ContentPresenter releases the
        // pane from the logical tree before we re-parent it.
        if (group.SelectedPane == pane)
        {
            var idx = group.Panes.IndexOf(pane);
            group.SelectedPane = group.Panes.Count > 1
                ? group.Panes[idx == 0 ? 1 : idx - 1]
                : null;
        }

        group.Panes.Remove(pane);
    }

    /// <summary>
    /// Splits <paramref name="targetGroup"/> by inserting a new <see cref="DockTabGroup"/> containing <paramref name="pane"/>
    /// on the side indicated by <paramref name="position"/>, wrapping both in a new <see cref="DockSplitContainer"/>.
    /// </summary>
    private void SplitGroup(DockTabGroup targetGroup, DockPane pane, DockPosition position)
    {
        var newGroup = new DockTabGroup();
        newGroup.Panes.Add(pane);
        newGroup.SelectedPane = pane;
        groupAdded(newGroup);

        var orientation = position is DockPosition.Left or DockPosition.Right
            ? Orientation.Horizontal
            : Orientation.Vertical;

        var split = new DockSplitContainer { Orientation = orientation };

        bool newIsFirst = position is DockPosition.Left or DockPosition.Top;

        if (newIsFirst)
        {
            split.First = newGroup;
            split.Second = targetGroup;
        }
        else
        {
            split.First = targetGroup;
            split.Second = newGroup;
        }

        ReplaceInParent(targetGroup, split);
    }

    /// <summary>
    /// Removes an empty <see cref="DockTabGroup"/> from the layout tree. If it was the root content it is simply cleared;
    /// otherwise the parent <see cref="DockSplitContainer"/> is replaced by its surviving child.
    /// </summary>
    private void CollapseEmptyGroup(DockTabGroup emptyGroup)
    {
        groupRemoved(emptyGroup);

        // If the empty group is the root content
        if (Root == emptyGroup)
        {
            Root = null;
            return;
        }

        // Find parent DockSplitContainer
        var parent = FindParentSplit(emptyGroup);
        if (parent == null)
            return;

        // Get the surviving child
        Control? survivor = null;
        if (parent.First == emptyGroup)
            survivor = parent.Second;
        else if (parent.Second == emptyGroup)
            survivor = parent.First;

        if (survivor == null)
            return;

        // Detach survivor from the split
        parent.First = null;
        parent.Second = null;

        // Replace the split with the survivor
        ReplaceInParent(parent, survivor);
    }

    /// <summary>Replaces <paramref name="target"/> with <paramref name="replacement"/> in the layout tree, either at the root or inside its parent split container.</summary>
    private void ReplaceInParent(Control target, Control replacement)
    {
        if (Root == target)
        {
            Root = replacement;
            return;
        }

        var parent = FindParentSplit(target);
        if (parent == null)
            return;

        if (parent.First == target)
            parent.First = replacement;
        else if (parent.Second == target)
            parent.Second = replacement;
    }

    /// <summary>Finds the <see cref="DockSplitContainer"/> that directly contains <paramref name="child"/> in the layout tree.</summary>
    /// <param name="child">The control whose parent split container is sought.</param>
    /// <returns>The parent <see cref="DockSplitContainer"/>, or <see langword="null"/> if not found.</returns>
    private DockSplitContainer? FindParentSplit(Control child)
        => Root is { } root ? FindParentSplitRecursive(root, child) : null;

    /// <summary>Recursively searches the layout tree for the <see cref="DockSplitContainer"/> that directly contains <paramref name="target"/>.</summary>
    /// <param name="current">The current node being examined.</param>
    /// <param name="target">The control to find a parent for.</param>
    /// <returns>The containing split container, or <see langword="null"/> if not found.</returns>
    private static DockSplitContainer? FindParentSplitRecursive(Control current, Control target)
    {
        if (current is DockSplitContainer split)
        {
            if (split.First == target || split.Second == target)
                return split;

            if (split.First != null)
            {
                var result = FindParentSplitRecursive(split.First, target);
                if (result != null) return result;
            }

            if (split.Second != null)
            {
                var result = FindParentSplitRecursive(split.Second, target);
                if (result != null) return result;
            }
        }

        return null;
    }

    /// <summary>Recursively collects all <see cref="DockTabGroup"/> instances in the layout tree into <paramref name="groups"/>.</summary>
    private static void CollectTabGroups(Control? control, List<DockTabGroup> groups)
    {
        if (control is DockTabGroup group)
        {
            groups.Add(group);
            return;
        }

        if (control is DockSplitContainer split)
        {
            if (split.First != null) CollectTabGroups(split.First, groups);
            if (split.Second != null) CollectTabGroups(split.Second, groups);
        }
    }
}
