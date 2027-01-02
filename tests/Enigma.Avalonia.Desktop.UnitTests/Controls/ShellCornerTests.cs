using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;
using static Enigma.Avalonia.Desktop.UnitTests.Controls.ShellProbe;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The corners of a shell window: rounded like a card's where Avalonia draws the window's frame itself,
/// square where the system draws it, and square while the window is maximized.
/// </summary>
/// <remarks>
/// The headless platform has Avalonia draw no frame. The tests that need one hand the window decorations
/// of their own, and switch their border on as Avalonia does.
/// </remarks>
public sealed class ShellCornerTests
{
    /// <summary>
    /// The window's radius is 8, the radius of the library's surfaces: a shell and the cards in it turn the
    /// same way, and wider than the editors in them.
    /// </summary>
    [AvaloniaFact]
    public void TheWindow_HasTheCornerRadiusOfACard()
    {
        SettingsCard card = new() { Header = "Card" };
        TextEditor editor = new();
        var window = Shown(new ShellWindow { Content = new StackPanel { Children = { card, editor } } });

        var cardRoot = card.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "PART_Root");

        Assert.Equal(new CornerRadius(8), window.CornerRadius);
        Assert.Equal(cardRoot.CornerRadius, window.CornerRadius);
        Assert.True(window.CornerRadius.TopLeft > editor.CornerRadius.TopLeft);
        window.Close();
    }

    /// <summary>Everything the window draws is inside one element, which clips it to its corners.</summary>
    [AvaloniaFact]
    public void EverythingTheWindowDraws_IsClippedByItsFrame()
    {
        var window = Shown(new ShellWindow());

        var frame = Part<Border>(window, "PART_Frame");

        Assert.Same(frame, Assert.Single(window.GetVisualChildren()));
        Assert.True(frame.ClipToBounds);
        window.Close();
    }

    /// <summary>
    /// Where Avalonia draws no frame, the content keeps its square corners: the frame is the system's, and
    /// a rounded clip inside it would show as notches.
    /// </summary>
    [AvaloniaFact]
    public void WhereAvaloniaDrawsNoFrame_TheContentIsSquare()
    {
        var window = Shown(new ShellWindow());

        Assert.Null(ShellChrome.FindDrawnDecorations(window));
        Assert.Equal(default, Part<Border>(window, "PART_Frame").CornerRadius);
        window.Close();
    }

    /// <summary>
    /// While Avalonia draws a border around the window, the content is rounded to fit inside it; when the
    /// border goes, as it does when the window is maximized, the content is square again.
    /// </summary>
    [AvaloniaFact]
    public void TheContent_IsRoundedWhileAvaloniaDrawsABorder_AndSquareWhenItDoesNot()
    {
        var window = Shown(new ShellWindow());
        var frame = Part<Border>(window, "PART_Frame");
        var decorations = DecorationsThemedBy(window);

        window.FollowDrawnDecorations(decorations);
        Assert.Equal(default, frame.CornerRadius);

        DrawBorder(decorations, true);
        Assert.Equal(new Thickness(1), decorations.FrameThickness);
        Assert.Equal(new CornerRadius(7.5), frame.CornerRadius);

        DrawBorder(decorations, false);
        Assert.Equal(default, frame.CornerRadius);

        DrawBorder(decorations, true);
        Assert.Equal(new CornerRadius(7.5), frame.CornerRadius);
        window.Close();
    }

    /// <summary>The content follows a radius the application changes, and 0 gives square corners.</summary>
    [AvaloniaFact]
    public void TheContent_FollowsTheRadiusTheApplicationSets()
    {
        var window = Shown(new ShellWindow());
        var frame = Part<Border>(window, "PART_Frame");
        var decorations = DecorationsThemedBy(window);
        window.FollowDrawnDecorations(decorations);
        DrawBorder(decorations, true);

        window.CornerRadius = new CornerRadius(12);
        Assert.Equal(new CornerRadius(11.5), frame.CornerRadius);

        window.CornerRadius = default;
        Assert.Equal(default, frame.CornerRadius);
        window.Close();
    }

    /// <summary>Once the window is closed, it has let go of the decorations: they no longer reach it.</summary>
    [AvaloniaFact]
    public void AClosedWindow_NoLongerFollowsTheDecorations()
    {
        var window = Shown(new ShellWindow());
        var frame = Part<Border>(window, "PART_Frame");
        var decorations = DecorationsThemedBy(window);
        window.FollowDrawnDecorations(decorations);

        window.Close();
        DrawBorder(decorations, true);

        Assert.Equal(default, frame.CornerRadius);
    }

    /// <summary>The border Avalonia draws has the window's radius, while there is a border.</summary>
    [AvaloniaFact]
    public void TheBorderAvaloniaDraws_HasTheWindowsRadius()
    {
        var window = Shown(new ShellWindow());

        Assert.Equal(new CornerRadius(8), DrawnBorderRadius(window));
        window.Close();
    }

    /// <summary>
    /// A radius the application changes reaches the border Avalonia draws, and the decorations keep their
    /// theme: Avalonia does not lay them out again when it is replaced on a window that is shown.
    /// </summary>
    [AvaloniaFact]
    public void AChangedRadius_ReachesTheBorderAvaloniaDraws_WithoutANewTheme()
    {
        var window = Shown(new ShellWindow());
        var theme = window.WindowDecorationsTheme;

        window.CornerRadius = new CornerRadius(12);

        Assert.Same(theme, window.WindowDecorationsTheme);
        Assert.Equal(new CornerRadius(12), DrawnBorderRadius(window));
        window.Close();
    }

    /// <summary>A radius set before the window is shown is the one the border is given.</summary>
    [AvaloniaFact]
    public void ARadiusSetBeforeTheWindowIsShown_IsTheBordersFromTheStart()
    {
        var window = Shown(new ShellWindow { CornerRadius = new CornerRadius(2) });

        Assert.Equal(new CornerRadius(2), DrawnBorderRadius(window));
        window.Close();
    }

    /// <summary>A decorations theme of the application's is not replaced when the radius changes.</summary>
    [AvaloniaFact]
    public void AChangedRadius_LeavesTheApplicationsOwnThemeAlone()
    {
        ControlTheme own = new(typeof(WindowDrawnDecorations));
        var window = Shown(new ShellWindow { WindowDecorationsTheme = own });

        window.CornerRadius = new CornerRadius(12);

        Assert.Same(own, window.WindowDecorationsTheme);
        window.Close();
    }

    /// <summary>
    /// A theme the application sets after the shell gave its own wins, and when the application takes it
    /// back the shell's is there again, with the radius of the moment.
    /// </summary>
    [AvaloniaFact]
    public void AThemeTheApplicationSetsLater_WinsUntilItIsTakenBack()
    {
        ControlTheme own = new(typeof(WindowDrawnDecorations));
        var window = Shown(new ShellWindow());
        var shells = window.WindowDecorationsTheme;

        window.WindowDecorationsTheme = own;
        window.CornerRadius = new CornerRadius(12);
        Assert.Same(own, window.WindowDecorationsTheme);

        window.ClearValue(Window.WindowDecorationsThemeProperty);
        window.CornerRadius = new CornerRadius(6);

        Assert.Same(shells, window.WindowDecorationsTheme);
        Assert.Equal(new CornerRadius(6), DrawnBorderRadius(window));
        window.Close();
    }

    /// <summary>
    /// The content's radius is the window's less half the border's thickness, which is where the inner edge
    /// of a border Avalonia strokes turns; it is never negative, and zero without a border.
    /// </summary>
    /// <param name="radius">The window's radius, the same at the four corners.</param>
    /// <param name="hasBorder">Whether Avalonia draws a border.</param>
    /// <param name="frame">The border's thickness, the same on the four sides.</param>
    /// <param name="expected">The expected radius of the content.</param>
    [Theory]
    [InlineData(4, true, 1, 3.5)]
    [InlineData(4, false, 1, 0)]
    [InlineData(4, true, 0, 4)]
    [InlineData(8, true, 2, 7)]
    [InlineData(0, true, 1, 0)]
    [InlineData(0.3, true, 1, 0)]
    public void TheContentsRadius_FitsInsideTheBorder(double radius, bool hasBorder, double frame, double expected)
    {
        var content = ShellChrome.ContentCornerRadius(new CornerRadius(radius), hasBorder, new Thickness(frame));

        Assert.Equal(new CornerRadius(expected), content);
    }

    /// <summary>Each corner is fitted to the thicker of the two sides that meet at it.</summary>
    [Fact]
    public void EachCorner_IsFittedToTheThickerOfItsTwoSides()
    {
        var content = ShellChrome.ContentCornerRadius(new CornerRadius(4, 6, 8, 10), true, new Thickness(1, 2, 3, 4));

        Assert.Equal(new CornerRadius(3, 4.5, 6, 8), content);
    }

    /// <summary>
    /// Reads the radius the window's decorations theme gives the border Avalonia draws: the theme binds it
    /// to the window, so it is read on a border of the test's own.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <returns>The radius a border gets from the theme now.</returns>
    private static CornerRadius DrawnBorderRadius(ShellWindow window)
    {
        var setter = DecorationSetter(window, ":has-border", Border.CornerRadiusProperty);
        var binding = Assert.IsAssignableFrom<BindingBase>(setter.Value);
        Border border = new();

        border.Bind(Border.CornerRadiusProperty, binding);

        return border.CornerRadius;
    }

    /// <summary>Creates decorations as Avalonia would for the window: styled with the window's theme for them.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The decorations, with no part switched on.</returns>
    private static WindowDrawnDecorations DecorationsThemedBy(ShellWindow window)
    {
        WindowDrawnDecorations decorations = new() { Theme = window.WindowDecorationsTheme };
        decorations.ApplyStyling();
        return decorations;
    }

    /// <summary>
    /// Switches the border of some decorations on or off, as Avalonia does when a window is restored or
    /// maximized.
    /// </summary>
    /// <remarks>
    /// The property Avalonia sets is internal, as is its type: it is reached by its registered name, and
    /// the border is the second of its flags (read from Avalonia.Controls 12.1.4).
    /// </remarks>
    /// <param name="decorations">The decorations.</param>
    /// <param name="drawn">Whether the border is drawn.</param>
    private static void DrawBorder(WindowDrawnDecorations decorations, bool drawn)
    {
        var enabledParts = AvaloniaPropertyRegistry.Instance.FindRegistered(decorations, "EnabledParts");
        Assert.NotNull(enabledParts);

        decorations.SetValue(enabledParts, Enum.ToObject(enabledParts.PropertyType, drawn ? 2 : 0));
        Assert.Equal(drawn, decorations.HasBorder);
    }
}
