using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The settings cards act on the left button only, and leave the right one to the application's context
/// menu. The clicks go through the headless platform, so they are hit-tested and routed as real ones.
/// </summary>
public sealed class SettingsCardPointerTests
{
    /// <summary>Returns a point well inside a control's top row, in window coordinates.</summary>
    /// <param name="control">The control to click.</param>
    /// <param name="window">The window it is in.</param>
    private static Point InsideHeader(Visual control, Window window)
        => control.TranslatePoint(new Point(20, 20), window)!.Value; // Never null: both are in one visual tree.

    /// <summary>Only the left button executes the command and shows the pressed state.</summary>
    /// <param name="button">The button pressed.</param>
    /// <param name="acts">Whether the card is expected to act.</param>
    [AvaloniaTheory]
    [InlineData(MouseButton.Left, true)]
    [InlineData(MouseButton.Right, false)]
    [InlineData(MouseButton.Middle, false)]
    public void ACard_ExecutesItsCommandOnTheLeftButtonOnly(MouseButton button, bool acts)
    {
        var executed = 0;
        SettingsCard card = new() { Header = "Language", Command = new RelayCommand(() => executed++) };
        var window = ControlCatalog.Realise(card);

        try
        {
            var point = InsideHeader(card, window);
            window.MouseDown(point, button);
            Assert.Equal(acts, card.Classes.Contains(":pressed"));
            window.MouseUp(point, button);

            Assert.Equal(acts ? 1 : 0, executed);
            Assert.DoesNotContain(":pressed", card.Classes);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Only the left button on the header expands the card and shows the pressed state.</summary>
    /// <param name="button">The button pressed.</param>
    /// <param name="acts">Whether the card is expected to act.</param>
    [AvaloniaTheory]
    [InlineData(MouseButton.Left, true)]
    [InlineData(MouseButton.Right, false)]
    [InlineData(MouseButton.Middle, false)]
    public void AnExpander_TogglesOnTheLeftButtonOnly(MouseButton button, bool acts)
    {
        SettingsCardExpander card = new() { Header = "Advanced", Content = new TextBlock { Text = "Body" } };
        var window = ControlCatalog.Realise(card);

        try
        {
            var point = InsideHeader(card, window);
            window.MouseDown(point, button);
            Assert.Equal(acts, card.Classes.Contains(":pressed"));
            window.MouseUp(point, button);

            Assert.Equal(acts, card.IsExpanded);
            Assert.DoesNotContain(":pressed", card.Classes);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A context menu the application sets opens on right click, and the card does not act.</summary>
    /// <param name="expander">Whether to test the expander rather than the plain card.</param>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void ARightClick_OpensTheApplicationsContextFlyout(bool expander)
    {
        var executed = 0;
        Control card = expander
            ? new SettingsCardExpander { Header = "Advanced", Content = new TextBlock { Text = "Body" } }
            : new SettingsCard { Header = "Language", Command = new RelayCommand(() => executed++) };
        MenuFlyout flyout = new() { Items = { new MenuItem { Header = "Reset" } } };
        card.ContextFlyout = flyout;
        var window = ControlCatalog.Realise(card);

        try
        {
            var point = InsideHeader(card, window);
            window.MouseDown(point, MouseButton.Right);
            window.MouseUp(point, MouseButton.Right);
            Dispatcher.UIThread.RunJobs();

            Assert.True(flyout.IsOpen);
            Assert.Equal(0, executed);
            Assert.False(card is SettingsCardExpander { IsExpanded: true });
        }
        finally
        {
            flyout.Hide();
            window.Close();
        }
    }
}
