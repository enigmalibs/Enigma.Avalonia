using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.Ribbon;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>A ribbon drop-down closes like any other menu. The clicks are real ones, on the popup's own items.</summary>
public sealed class RibbonDropDownTests
{
    /// <summary>Opens a drop-down with one item in a window.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The drop-down and its window.</returns>
    private static (RibbonDropDownButton DropDown, Window Window) Open(RibbonMenuItem item)
    {
        RibbonDropDownButton dropDown = new()
        {
            Header = "Export",
            Items = { item },
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        var window = ControlCatalog.Realise(dropDown);
        dropDown.IsDropDownOpen = true;
        Dispatcher.UIThread.RunJobs();
        return (dropDown, window);
    }

    /// <summary>Clicks the button the drop-down shows for an item.</summary>
    /// <param name="dropDown">The open drop-down.</param>
    /// <param name="item">The item.</param>
    private static void Click(RibbonDropDownButton dropDown, RibbonMenuItem item)
    {
        var popup = dropDown.GetVisualDescendants().OfType<global::Avalonia.Controls.Primitives.Popup>().Single();
        var button = popup.Child!.GetVisualDescendants().OfType<Button>().Single(b => b.DataContext == item); // Not null: the template sets it.
        var root = TopLevel.GetTopLevel(button)!; // Not null: the popup is open.
        var point = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), root)!.Value; // Not null: same tree.
        root.MouseDown(point, MouseButton.Left);
        root.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Clicking an item runs its command with its parameter, once, and closes the menu.</summary>
    [AvaloniaFact]
    public void ClickingAnItem_RunsItAndClosesTheMenu()
    {
        string? exported = null;
        var executed = 0;
        RibbonMenuItem item = new()
        {
            Header = "PDF",
            CommandParameter = "pdf",
            Command = new RelayCommand<string>(format =>
            {
                exported = format;
                executed++;
            }),
        };
        var (dropDown, window) = Open(item);

        Click(dropDown, item);

        Assert.Equal("pdf", exported);
        Assert.Equal(1, executed);
        Assert.False(dropDown.IsDropDownOpen);
        window.Close();
    }

    /// <summary>A command written for the earlier versions, which had to close the menu itself, still works.</summary>
    [AvaloniaFact]
    public void ACommandThatClosesTheMenu_StillWorks()
    {
        RibbonDropDownButton? opened = null;
        var executed = 0;
        RibbonMenuItem item = new()
        {
            Header = "PDF",
            Command = new RelayCommand(() =>
            {
                executed++;
                opened?.IsDropDownOpen = false;
            }),
        };
        var (dropDown, window) = Open(item);
        opened = dropDown;

        Click(dropDown, item);

        Assert.Equal(1, executed);
        Assert.False(dropDown.IsDropDownOpen);
        window.Close();
    }

    /// <summary>An item that cannot run is not a choice: the menu stays open.</summary>
    [AvaloniaFact]
    public void ClickingADisabledItem_LeavesTheMenuOpen()
    {
        RibbonMenuItem item = new() { Header = "PDF", Command = new RelayCommand(() => { }, () => false) };
        var (dropDown, window) = Open(item);

        Click(dropDown, item);

        Assert.True(dropDown.IsDropDownOpen);
        window.Close();
    }
}
