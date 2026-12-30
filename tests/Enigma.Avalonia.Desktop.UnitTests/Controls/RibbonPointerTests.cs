using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.Ribbon;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The three ribbon buttons act on the left button only. The clicks go through the headless platform, so
/// they are hit-tested and routed as real ones.
/// </summary>
public sealed class RibbonPointerTests
{
    /// <summary>Clicks the middle of a control, checking the pressed state while the button is down.</summary>
    /// <param name="control">The control to click.</param>
    /// <param name="button">The button to click with.</param>
    /// <param name="acts">Whether the control is expected to react.</param>
    private static void Click(Control control, MouseButton button, bool acts)
    {
        // Left-aligned, so that the control keeps its natural size in the window.
        control.HorizontalAlignment = HorizontalAlignment.Left;
        control.VerticalAlignment = VerticalAlignment.Top;
        var window = ControlCatalog.Realise(control);

        try
        {
            var point = new Point(control.Bounds.Width / 2, control.Bounds.Height / 2);
            window.MouseDown(point, button);
            Assert.Equal(acts, control.Classes.Contains(":pressed"));
            window.MouseUp(point, button);
            Assert.DoesNotContain(":pressed", control.Classes);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A ribbon button runs its command on the left button only.</summary>
    /// <param name="button">The button pressed.</param>
    /// <param name="acts">Whether the button is expected to act.</param>
    [AvaloniaTheory]
    [InlineData(MouseButton.Left, true)]
    [InlineData(MouseButton.Right, false)]
    [InlineData(MouseButton.Middle, false)]
    public void ARibbonButton_ExecutesOnTheLeftButtonOnly(MouseButton button, bool acts)
    {
        var executed = 0;

        Click(new RibbonButton { Header = "Save", Command = new RelayCommand(() => executed++) }, button, acts);

        Assert.Equal(acts ? 1 : 0, executed);
    }

    /// <summary>A ribbon toggle flips and runs its command on the left button only.</summary>
    /// <param name="button">The button pressed.</param>
    /// <param name="acts">Whether the toggle is expected to act.</param>
    [AvaloniaTheory]
    [InlineData(MouseButton.Left, true)]
    [InlineData(MouseButton.Right, false)]
    [InlineData(MouseButton.Middle, false)]
    public void ARibbonToggle_FlipsOnTheLeftButtonOnly(MouseButton button, bool acts)
    {
        var executed = 0;
        RibbonToggleButton toggle = new() { Header = "Bold", Command = new RelayCommand(() => executed++) };

        Click(toggle, button, acts);

        Assert.Equal(acts, toggle.IsChecked);
        Assert.Equal(acts ? 1 : 0, executed);
    }

    /// <summary>A ribbon drop-down opens on the left button only.</summary>
    /// <param name="button">The button pressed.</param>
    /// <param name="acts">Whether the drop-down is expected to act.</param>
    [AvaloniaTheory]
    [InlineData(MouseButton.Left, true)]
    [InlineData(MouseButton.Right, false)]
    [InlineData(MouseButton.Middle, false)]
    public void ARibbonDropDown_OpensOnTheLeftButtonOnly(MouseButton button, bool acts)
    {
        RibbonDropDownButton dropDown = new() { Header = "Paste" };
        var opened = false;
        dropDown.PropertyChanged += (_, change) =>
            opened |= change.Property == RibbonDropDownButton.IsDropDownOpenProperty && change.GetNewValue<bool>();

        Click(dropDown, button, acts);

        Assert.Equal(acts, opened);
    }

    /// <summary>A context menu the application sets opens on right click, and the toggle does not flip.</summary>
    [AvaloniaFact]
    public void ARightClick_OpensTheApplicationsContextFlyout()
    {
        MenuFlyout flyout = new() { Items = { new MenuItem { Header = "Customise" } } };
        RibbonToggleButton toggle = new() { Header = "Bold", ContextFlyout = flyout };
        var opened = false;
        flyout.Opened += (_, _) => opened = true;

        Click(toggle, MouseButton.Right, acts: false);

        Assert.True(opened);
        Assert.False(toggle.IsChecked);
    }
}
