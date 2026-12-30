using Avalonia.Controls;

namespace Enigma.Avalonia.Desktop.Controls.Docking;

/// <summary>Builds the controls of a docking layout from its model.</summary>
internal static class DockLayoutBuilder
{
    /// <summary>Recursively converts a <see cref="DockLayoutNode"/> model into the corresponding visual control.</summary>
    /// <param name="node">The model node to convert.</param>
    /// <returns>The visual control, or <see langword="null"/> for unrecognised node types.</returns>
    public static Control? Build(DockLayoutNode node)
    {
        return node switch
        {
            DockPaneModel paneModel => BuildPane(paneModel),
            DockTabGroupModel groupModel => BuildTabGroup(groupModel),
            DockSplitModel splitModel => BuildSplit(splitModel),
            _ => null
        };
    }

    /// <summary>Creates a <see cref="DockPane"/> from the given <see cref="DockPaneModel"/>.</summary>
    /// <param name="model">The pane model to convert.</param>
    /// <returns>A new <see cref="DockPane"/> populated with model data.</returns>
    private static DockPane BuildPane(DockPaneModel model)
    {
        return new DockPane
        {
            Header = model.Header,
            PaneContent = model.Content,
            CanClose = model.CanClose,
            CanMove = model.CanMove
        };
    }

    /// <summary>Creates a <see cref="DockTabGroup"/> from the given <see cref="DockTabGroupModel"/>, building each pane and setting the initial selection.</summary>
    /// <param name="model">The tab group model to convert.</param>
    /// <returns>A new <see cref="DockTabGroup"/> populated with model data.</returns>
    private static DockTabGroup BuildTabGroup(DockTabGroupModel model)
    {
        var group = new DockTabGroup();

        foreach (var paneModel in model.Panes)
        {
            var pane = BuildPane(paneModel);
            group.Panes.Add(pane);

            if (paneModel == model.SelectedPane)
                group.SelectedPane = pane;
        }

        return group;
    }

    /// <summary>Creates a <see cref="DockSplitContainer"/> from the given <see cref="DockSplitModel"/>, recursively building each child.</summary>
    /// <param name="model">The split model to convert.</param>
    /// <returns>A new <see cref="DockSplitContainer"/> populated with model data.</returns>
    private static DockSplitContainer BuildSplit(DockSplitModel model)
    {
        var split = new DockSplitContainer
        {
            Orientation = model.Orientation,
            FirstSize = model.FirstSize,
            SecondSize = model.SecondSize
        };

        if (model.First != null)
            split.First = Build(model.First);

        if (model.Second != null)
            split.Second = Build(model.Second);

        return split;
    }
}
