using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;
using static Enigma.Avalonia.Desktop.UnitTests.Controls.ShellProbe;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The button an application puts in a shell window's title bar: as high as the bar and flat, like the
/// window's own buttons beside it, without a style of the application's.
/// </summary>
/// <remarks>
/// The window's panel button is the reference: it is one of the window's own, and it is only there while
/// the window has a right panel, so every window under test has one.
/// </remarks>
public sealed class ShellTitleBarButtonTests
{
    /// <summary>Creates a shell window with a right panel, so that its title bar has the panel button.</summary>
    /// <returns>The window, not shown yet.</returns>
    private static ShellWindow Shell() => new() { Title = "Shell", RightPanel = new TextBlock { Text = "Panel" } };

    /// <summary>Gets where the window's own panel button is drawn.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The panel button's rectangle, in the window's coordinates.</returns>
    private static Rect PanelButton(ShellWindow window) => Area(window, Part<Button>(window, "PART_RightPanelToggleButton"));

    /// <summary>Gets the part of a title bar button that is filled under the pointer.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The presenter of the button's own template.</returns>
    private static ContentPresenter Fill(ShellTitleBarButton button) => button.GetVisualDescendants()
        .OfType<ContentPresenter>()
        .Single(presenter => ReferenceEquals(presenter.TemplatedParent, button) && presenter.Name == "PART_ContentPresenter");

    /// <summary>Gets the colour of one of the theme's brushes, in the window's variant.</summary>
    /// <param name="window">The window.</param>
    /// <param name="key">The brush's resource key.</param>
    /// <returns>The brush's colour.</returns>
    private static Color ThemeColor(ShellWindow window, string key)
    {
        Assert.True(window.TryFindResource(key, window.ActualThemeVariant, out var brush), $"'{key}' does not resolve.");
        return Assert.IsAssignableFrom<ISolidColorBrush>(brush).Color;
    }

    /// <summary>Gets the colour a brush paints with.</summary>
    /// <param name="brush">The brush.</param>
    /// <returns>Its colour.</returns>
    private static Color ColorOf(IBrush? brush) => Assert.IsAssignableFrom<ISolidColorBrush>(brush).Color;

    /// <summary>Gets the centre of a button, in the window's coordinates.</summary>
    /// <param name="window">The window.</param>
    /// <param name="button">The button.</param>
    /// <returns>The point.</returns>
    private static Point Centre(ShellWindow window, Control button) => Area(window, button).Center;

    /// <summary>
    /// In either slot of the title bar the button starts where the panel button starts and is as high: the
    /// whole height of the bar, above its separator.
    /// </summary>
    /// <param name="trailing">Whether the button is in the trailing slot; the leading one otherwise.</param>
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void InEitherSlot_TheButtonHasTheTopAndTheHeightOfThePanelButton(bool trailing)
    {
        ShellTitleBarButton button = new() { Content = "Help" };
        var shell = Shell();
        if (trailing) shell.TitleBarTrailingContent = button;
        else shell.TitleBarLeadingContent = button;
        var window = Shown(shell);

        var reference = PanelButton(window);
        var area = Area(window, button);

        Assert.Equal(43d, reference.Height);
        Assert.Equal(reference.Top, area.Top);
        Assert.Equal(reference.Height, area.Height);
        window.Close();
    }

    /// <summary>Several buttons in a horizontal panel are each as high as the bar, and touch.</summary>
    [AvaloniaFact]
    public void SeveralButtonsInAHorizontalPanel_AreEachAsHighAsTheBar()
    {
        ShellTitleBarButton first = new() { Content = "Help" };
        ShellTitleBarButton second = new() { Content = "Account" };
        var shell = Shell();
        shell.TitleBarTrailingContent = new StackPanel { Orientation = Orientation.Horizontal, Children = { first, second } };
        var window = Shown(shell);

        var reference = PanelButton(window);

        Assert.All(new[] { first, second }, button =>
        {
            Assert.Equal(reference.Top, Area(window, button).Top);
            Assert.Equal(reference.Height, Area(window, button).Height);
        });
        Assert.Equal(Area(window, first).Right, Area(window, second).Left);
        window.Close();
    }

    /// <summary>The button follows the height of the bar, also when it changes while the window is shown.</summary>
    [AvaloniaFact]
    public void TheButton_FollowsTheHeightOfTheBar()
    {
        ShellTitleBarButton button = new() { Content = "Help" };
        var shell = Shell();
        shell.TitleBarHeight = 56;
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);

        Assert.Equal(55d, Area(window, button).Height);

        window.TitleBarHeight = 36;
        Settle(window);

        Assert.Equal(35d, Area(window, button).Height);
        Assert.Equal(PanelButton(window).Height, Area(window, button).Height);
        window.Close();
    }

    /// <summary>
    /// A button with little in it is as wide as a window button, so a row of icon buttons has their pitch;
    /// one with more in it is as wide as it needs.
    /// </summary>
    [AvaloniaFact]
    public void TheButton_IsAtLeastAsWideAsAWindowButton()
    {
        ShellTitleBarButton small = new() { Content = "?" };
        ShellTitleBarButton large = new() { Content = "A button with a long text" };
        var shell = Shell();
        shell.TitleBarTrailingContent = new StackPanel { Orientation = Orientation.Horizontal, Children = { small, large } };
        var window = Shown(shell);

        Assert.Equal(PanelButton(window).Width, Area(window, small).Width);
        Assert.Equal(46d, Area(window, small).Width);
        Assert.True(Area(window, large).Width > 100);
        window.Close();
    }

    /// <summary>
    /// In the leading slot, which takes all the room the title bar has left, the button is as wide as its
    /// content: the rest of the bar is still the title bar, and a double-click there maximizes the window.
    /// </summary>
    [AvaloniaFact]
    public void InTheLeadingSlot_TheButtonLeavesTheRestOfTheBarToTheTitleBar()
    {
        ShellTitleBarButton button = new() { Content = "Help" };
        var shell = Shell();
        shell.TitleBarLeadingContent = button;
        var window = Shown(shell);
        var slot = Part<ContentPresenter>(window, "PART_TitleBarLeadingContent");

        Assert.True(slot.Bounds.Width > 300);
        Assert.True(Area(window, button).Width < 100);
        Assert.Equal(Area(window, slot).Left, Area(window, button).Left);

        Press(window, slot, times: 2);

        Assert.Equal(WindowState.Maximized, window.WindowState);
        window.Close();
    }

    /// <summary>
    /// With a vertical alignment other than the default, the button is as high as its content, as any
    /// control in the bar; it fills the bar again when it is told to stretch.
    /// </summary>
    [AvaloniaFact]
    public void WithAnotherVerticalAlignment_TheButtonIsAsHighAsItsContent()
    {
        ShellTitleBarButton button = new() { Content = "Help", VerticalAlignment = VerticalAlignment.Center };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);
        var reference = PanelButton(window);

        var area = Area(window, button);
        Assert.InRange(area.Height, 10, 30);
        Assert.Equal(reference.Center.Y, area.Center.Y, 0.51);

        button.VerticalAlignment = VerticalAlignment.Stretch;
        Settle(window);

        Assert.Equal(reference.Height, Area(window, button).Height);
        window.Close();
    }

    /// <summary>Where no height is set to it, as in a vertical stack, the button is as high as its content.</summary>
    [AvaloniaFact]
    public void OfferedNoHeightLimit_TheButtonIsAsHighAsItsContent()
    {
        ShellTitleBarButton stretching = new() { Content = "Help" };
        ShellTitleBarButton natural = new() { Content = "Help", VerticalAlignment = VerticalAlignment.Top };
        var window = ControlCatalog.Realise(new StackPanel { Children = { stretching, natural } });

        Assert.InRange(natural.Bounds.Height, 10, 30);
        Assert.Equal(natural.Bounds.Height, stretching.Bounds.Height);
        window.Close();
    }

    /// <summary>A height the application sets is the button's, whatever the bar's.</summary>
    [AvaloniaFact]
    public void AHeightTheApplicationSets_IsKept()
    {
        ShellTitleBarButton button = new() { Content = "Help", Height = 28 };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);

        var area = Area(window, button);

        Assert.Equal(28d, area.Height);
        Assert.Equal(PanelButton(window).Center.Y, area.Center.Y, 0.51);
        window.Close();
    }

    /// <summary>
    /// The button needs no style of the application's: it has no fill at rest, the hover fill of the
    /// window's buttons under the pointer, and their pressed fill while it is pressed.
    /// </summary>
    [AvaloniaFact]
    public void TheButton_IsFlat_AndAnswersToThePointerLikeAWindowButton()
    {
        ShellTitleBarButton button = new() { Content = "Help" };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);
        var fill = Fill(button);
        var point = Centre(window, button);

        Assert.Equal(Colors.Transparent, ColorOf(fill.Background));
        Assert.Equal(ThemeColor(window, "EnigmaForegroundBrush"), ColorOf(button.Foreground));
        Assert.Equal(default, button.BorderThickness);
        Assert.Equal(default, button.CornerRadius);

        window.MouseMove(point);
        Settle(window);
        Assert.Equal(ThemeColor(window, "EnigmaHoverBrush"), ColorOf(fill.Background));

        window.MouseDown(point, MouseButton.Left);
        Settle(window);
        Assert.Equal(ThemeColor(window, "EnigmaPressedBrush"), ColorOf(fill.Background));

        window.MouseUp(point, MouseButton.Left);
        window.MouseMove(Centre(window, Part<TextBlock>(window, "PART_Title")));
        Settle(window);
        Assert.Equal(Colors.Transparent, ColorOf(fill.Background));
        window.Close();
    }

    /// <summary>The fill fills the button: the whole height of the bar answers to the pointer, not a box in it.</summary>
    [AvaloniaFact]
    public void TheFill_IsAsLargeAsTheButton()
    {
        ShellTitleBarButton button = new() { Content = "Help" };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);

        Assert.Equal(Area(window, button), Area(window, Fill(button)));
        window.Close();
    }

    /// <summary>Disabled, the button keeps no fill and its content takes the colour of disabled text.</summary>
    [AvaloniaFact]
    public void ADisabledButton_StaysFlat_AndItsContentStepsBack()
    {
        ShellTitleBarButton button = new() { Content = "Help", IsEnabled = false };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);

        Assert.Equal(Colors.Transparent, ColorOf(Fill(button).Background));
        Assert.Equal(ThemeColor(window, "EnigmaForegroundTertiaryBrush"), ColorOf(button.Foreground));
        Assert.NotEqual(ThemeColor(window, "EnigmaForegroundBrush"), ColorOf(button.Foreground));
        window.Close();
    }

    /// <summary>
    /// A colour the application gives the button is its colour at rest, and the button still answers to the
    /// pointer.
    /// </summary>
    [AvaloniaFact]
    public void ABackgroundTheApplicationSets_IsKeptAtRest_AndThePointerStillShows()
    {
        ShellTitleBarButton button = new() { Content = "Sign in", Background = Brushes.Teal };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);
        var fill = Fill(button);

        Assert.Equal(Colors.Teal, ColorOf(fill.Background));

        window.MouseMove(Centre(window, button));
        Settle(window);

        Assert.Equal(ThemeColor(window, "EnigmaHoverBrush"), ColorOf(fill.Background));
        window.Close();
    }

    /// <summary>
    /// The button is not a tab stop, as the window's own buttons are not, and a click on it leaves the
    /// keyboard focus where it is.
    /// </summary>
    [AvaloniaFact]
    public void TheButton_IsNotATabStop_AndAClickLeavesTheFocusAlone()
    {
        ShellTitleBarButton button = new() { Content = "Help" };
        TextBox editor = new();
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        shell.Content = editor;
        var window = Shown(shell);
        editor.Focus();

        Press(window, button);

        Assert.False(button.Focusable);
        Assert.Equal(button.Focusable, Part<Button>(window, "PART_RightPanelToggleButton").Focusable);
        Assert.True(editor.IsFocused);
        window.Close();
    }

    /// <summary>
    /// A click runs the button's command, and a double-click runs it twice: it never reaches the title bar,
    /// which would maximize the window.
    /// </summary>
    [AvaloniaFact]
    public void AClickRunsTheCommand_AndADoubleClickIsNotTheTitleBars()
    {
        var executed = 0;
        ShellTitleBarButton button = new() { Content = "Help", Command = new RelayCommand(() => executed++) };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);

        Press(window, button);
        Assert.Equal(1, executed);

        Press(window, button, times: 2);

        Assert.Equal(3, executed);
        Assert.Equal(WindowState.Normal, window.WindowState);
        window.Close();
    }

    /// <summary>While a dialog is open the button waits, as everything the application put in the title bar.</summary>
    [AvaloniaFact]
    public void WhileADialogIsOpen_TheButtonIsDisabled()
    {
        var executed = 0;
        ShellTitleBarButton button = new() { Content = "Help", Command = new RelayCommand(() => executed++) };
        var shell = Shell();
        shell.TitleBarTrailingContent = button;
        var window = Shown(shell);

        window.DialogHost.IsOpen = true;
        Settle(window);

        Assert.False(button.IsEffectivelyEnabled);
        Assert.Equal(ThemeColor(window, "EnigmaForegroundTertiaryBrush"), ColorOf(button.Foreground));
        Assert.Equal(Colors.Transparent, ColorOf(Fill(button).Background));

        window.DialogHost.IsOpen = false;
        Settle(window);
        Press(window, button);

        Assert.True(button.IsEffectivelyEnabled);
        Assert.Equal(1, executed);
        window.Close();
    }

    /// <summary>
    /// The slots are as they were: text in one is as high as its line and centred in the bar, not
    /// stretched over it.
    /// </summary>
    [AvaloniaFact]
    public void TextInASlot_IsStillCentredAtItsOwnHeight()
    {
        TextBlock text = new() { Text = "Trailing" };
        var shell = Shell();
        shell.TitleBarTrailingContent = text;
        var window = Shown(shell);
        var reference = PanelButton(window);

        var area = Area(window, text);

        Assert.True(area.Height < reference.Height - 10, $"The text is {area.Height} high in a bar of {reference.Height}.");
        Assert.Equal(reference.Center.Y, area.Center.Y, 0.51);
        window.Close();
    }
}
