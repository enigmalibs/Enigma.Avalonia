using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Docking;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Avalonia.Desktop.Controls.Ribbon;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// A control can be given a second template while it is in use. What the user did stays, and the parts of
/// the first template are let go.
/// </summary>
public sealed class SecondTemplateTests
{
    /// <summary>Applies the control's template again, which creates new parts.</summary>
    /// <param name="control">The control.</param>
    /// <param name="window">Its window.</param>
    private static void ApplyAgain(TemplatedControl control, Window window)
    {
        Assert.NotNull(control.Template);
        control.Template = new SameTemplate(control.Template);
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Finds a template part.</summary>
    /// <typeparam name="T">The part's type.</typeparam>
    /// <param name="control">The control.</param>
    /// <param name="name">The part's name.</param>
    /// <returns>The part.</returns>
    private static T Part<T>(Control control, string name)
        where T : Control
        => control.GetVisualDescendants().OfType<T>().Single(part => part.Name == name);

    /// <summary>Gets the headers of the panes shown, by group.</summary>
    /// <param name="host">The docking host.</param>
    private static IEnumerable<string> Layout(DockingHost host) => host.GetVisualDescendants()
        .OfType<DockTabGroup>()
        .Select(group => string.Join('+', group.Panes.Select(pane => pane.Header)));

    /// <summary>The close button of the first template no longer closes the bar, and the new one does.</summary>
    [AvaloniaFact]
    public void AnInfoBar_FollowsItsNewCloseButtonOnly()
    {
        InfoBar bar = new() { Title = "Saved", IsOpen = true };
        var window = ControlCatalog.Realise(bar);
        var first = Part<Button>(bar, "PART_CloseButton");
        ApplyAgain(bar, window);
        var second = Part<Button>(bar, "PART_CloseButton");
        Assert.NotSame(first, second);

        first.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.True(bar.IsOpen);

        second.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.False(bar.IsOpen);
        window.Close();
    }

    /// <summary>The layout the user made stays, whichever way it was first given.</summary>
    /// <param name="fromModel">Whether the layout comes from a model, rather than from the panes.</param>
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void ADockingHost_KeepsTheUsersLayout(bool fromModel)
    {
        DockingHost host = new();
        if (fromModel)
        {
            host.LayoutRoot = new DockSplitModel
            {
                Orientation = Orientation.Horizontal,
                First = new DockTabGroupModel { Panes = { new DockPaneModel { Header = "A" }, new DockPaneModel { Header = "B" } } },
                Second = new DockTabGroupModel { Panes = { new DockPaneModel { Header = "C", Content = new TextBlock { Text = "c" } } } },
            };
        }
        else
        {
            host.Panes.AddRange([new DockPane { Header = "A" }, new DockPane { Header = "B" }]);
        }

        var window = ControlCatalog.Realise(host);
        var group = host.GetVisualDescendants().OfType<DockTabGroup>().First();
        host.ClosePane(group.Panes[0]);
        string[] expected = fromModel ? ["B", "C"] : ["B"];
        Assert.Equal(expected, Layout(host));

        ApplyAgain(host, window);

        Assert.Equal(expected, Layout(host));
        Assert.Contains(group, host.GetVisualDescendants());

        host.ClosePane(group.Panes[0]);
        window.UpdateLayout();
        Assert.Equal(expected.Skip(1), Layout(host));
        window.Close();
    }

    /// <summary>A host whose panes were all closed stays empty.</summary>
    [AvaloniaFact]
    public void AnEmptiedDockingHost_StaysEmpty()
    {
        DockPane pane = new() { Header = "A" };
        DockingHost host = new() { Panes = { pane } };
        var window = ControlCatalog.Realise(host);
        host.ClosePane(pane);

        ApplyAgain(host, window);

        Assert.Empty(Layout(host));
        window.Close();
    }

    /// <summary>
    /// Setting a root again, or reusing its groups in another one, leaves a single subscription on each
    /// group, and none on a group that left the layout.
    /// </summary>
    [AvaloniaFact]
    public void AGroup_IsWiredOnce()
    {
        DockTabGroup left = new() { Panes = { new DockPane { Header = "A" } } };
        DockTabGroup right = new() { Panes = { new DockPane { Header = "B" } } };
        DockingHost host = new();
        var window = ControlCatalog.Realise(host);
        DockSplitContainer split = new() { First = left, Second = right };

        host.SetRootLayout(split);
        host.SetRootLayout(split);
        Assert.Equal((1, 1), (Subscribers(left), Subscribers(right)));

        split.First = null;
        host.SetRootLayout(left);
        Assert.Equal((1, 0), (Subscribers(left), Subscribers(right)));
        window.Close();
    }

    /// <summary>The selected tab stays selected, in a docking group and in a ribbon.</summary>
    [AvaloniaFact]
    public void ATabStrip_KeepsItsSelection()
    {
        DockTabGroup group = new() { Panes = { new DockPane { Header = "A" }, new DockPane { Header = "B" } } };
        Ribbon ribbon = new() { Tabs = { new RibbonTab { Header = "Home" }, new RibbonTab { Header = "View" } } };
        var window = ControlCatalog.Realise(new StackPanel { Children = { group, ribbon } });
        group.SelectedPane = group.Panes[1];
        ribbon.SelectedIndex = 1;

        ApplyAgain(group, window);
        ApplyAgain(ribbon, window);

        Assert.Same(group.Panes[1], group.SelectedPane);
        Assert.Same(group.Panes[1], Part<ListBox>(group, "PART_TabStrip").SelectedItem);
        Assert.Equal(1, ribbon.SelectedIndex);
        Assert.Same(ribbon.Tabs[1], Part<ListBox>(ribbon, "PART_TabStrip").SelectedItem);
        window.Close();
    }

    /// <summary>Counts who listens to a group's close requests. Nothing on screen shows a double subscription.</summary>
    /// <param name="group">The group.</param>
    /// <returns>The number of handlers.</returns>
    private static int Subscribers(DockTabGroup group)
    {
        var field = typeof(DockTabGroup).GetField(nameof(DockTabGroup.PaneCloseRequested), BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(field);
        return (field.GetValue(group) as Delegate)?.GetInvocationList().Length ?? 0;
    }

    /// <summary>Another template that looks the same, as a style that changes the template brings one.</summary>
    /// <param name="template">The template to build from.</param>
    private sealed class SameTemplate(IControlTemplate template) : IControlTemplate
    {
        /// <inheritdoc/>
        public TemplateResult<Control>? Build(TemplatedControl param) => template.Build(param);
    }
}
