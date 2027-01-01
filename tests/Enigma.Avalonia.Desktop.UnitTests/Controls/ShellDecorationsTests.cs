using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;
using static Enigma.Avalonia.Desktop.UnitTests.Controls.ShellProbe;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// What Avalonia draws around a shell window where the platform draws none of it: the border and the
/// shadow, themed by the shell. The headless platform draws neither, so these tests read the theme; what
/// it looks like on a real window is recorded in the shell guide.
/// </summary>
public sealed class ShellDecorationsTests
{
    /// <summary>
    /// The theme derives from the platform theme's own decorations, and restyles one part of them: the
    /// border that is drawn around the window.
    /// </summary>
    [AvaloniaFact]
    public void TheTheme_DerivesFromThePlatformThemes_AndRestylesTheWindowBorder()
    {
        var window = Shown(new ShellWindow());

        var theme = window.WindowDecorationsTheme;

        Assert.NotNull(theme);
        Assert.Equal(typeof(WindowDrawnDecorations), theme.TargetType);
        Assert.True(window.TryFindResource(typeof(WindowDrawnDecorations), out var platformTheme));
        Assert.Same(platformTheme, theme.BasedOn);
        Assert.All(theme.Children.OfType<Style>(), style => Assert.Contains("Border#PART_WindowBorder", Selector(style)));
        window.Close();
    }

    /// <summary>The border is drawn in the colour of this library's borders, while there is one.</summary>
    [AvaloniaFact]
    public void TheBorder_TakesTheLibrarysBrush()
    {
        var window = Shown(new ShellWindow());

        var setter = DecorationSetter(window, ":has-border", Border.BorderBrushProperty);

        Assert.NotNull(setter.Value);
        window.Close();
    }

    /// <summary>The shadow is the shell's own, while there is one.</summary>
    [AvaloniaFact]
    public void TheShadow_IsTheShells()
    {
        var window = Shown(new ShellWindow());

        var setter = DecorationSetter(window, ":has-shadow", Border.BoxShadowProperty);

        Assert.Equal(ShellChrome.DrawnShadow, setter.Value);
        window.Close();
    }

    /// <summary>
    /// Decorations styled with the theme keep 24 px for the shadow on every side, where the platform
    /// theme keeps 8; everything the shell does not change still comes from the platform theme.
    /// </summary>
    [AvaloniaFact]
    public void DecorationsStyledWithTheTheme_GiveTheShadowItsRoom()
    {
        var window = Shown(new ShellWindow());
        WindowDrawnDecorations decorations = new() { Theme = window.WindowDecorationsTheme };

        decorations.ApplyStyling();

        Assert.Equal(24d, ShellChrome.DrawnShadowRoom);
        Assert.Equal(new Thickness(ShellChrome.DrawnShadowRoom), decorations.DefaultShadowThickness);
        Assert.Equal(new Thickness(1), decorations.DefaultFrameThickness);
        Assert.NotNull(decorations.Template);
        window.Close();
    }

    /// <summary>
    /// No layer of the shadow is cut off by the edge of the platform window, which is what makes a shadow
    /// look hard: two standard deviations of its blur fit in the room, on the side it is moved towards too.
    /// </summary>
    /// <remarks>
    /// Avalonia's renderer blurs a box shadow with a Gaussian whose deviation is 0.288675 times the blur,
    /// plus a half (read from Avalonia.Skia 12.1.4). Beyond two deviations less than a fortieth of a layer
    /// is left.
    /// </remarks>
    [Fact]
    public void EveryLayerOfTheShadow_EndsInsideItsRoom()
    {
        Assert.True(ShellChrome.DrawnShadow.Count > 0);

        foreach (var layer in ShellChrome.DrawnShadow)
        {
            var deviation = 0.288675 * layer.Blur + 0.5;
            var reach = layer.Spread + Math.Max(Math.Abs(layer.OffsetX), Math.Abs(layer.OffsetY)) + 2 * deviation;

            Assert.False(layer.IsInset);
            Assert.True(reach <= ShellChrome.DrawnShadowRoom, $"The layer {layer} reaches {reach} px; its room is {ShellChrome.DrawnShadowRoom} px.");
        }
    }

    /// <summary>The shadow is faint: no layer is more than a third opaque. The platform theme's is half black.</summary>
    [Fact]
    public void NoLayerOfTheShadow_IsMoreThanAThirdOpaque()
    {
        foreach (var layer in ShellChrome.DrawnShadow)
            Assert.InRange(layer.Color.A, 1, 85);
    }

    /// <summary>A decorations theme the application gave the window is its own: the shell does not replace it.</summary>
    [AvaloniaFact]
    public void ADecorationsThemeTheApplicationSet_IsKept()
    {
        ControlTheme own = new(typeof(WindowDrawnDecorations));
        var window = Shown(new ShellWindow { WindowDecorationsTheme = own });

        Assert.Same(own, window.WindowDecorationsTheme);
        window.Close();
    }

    /// <summary>Writes a style's selector as text.</summary>
    /// <param name="style">The style.</param>
    /// <returns>The selector, or an empty string when the style has none.</returns>
    private static string Selector(Style style) => style.Selector?.ToString() ?? string.Empty;

    /// <summary>
    /// Gets the one setter the window's decorations theme has for a property of the window border, in
    /// the style that applies in a given state of the decorations.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <param name="state">The pseudo-class of the state.</param>
    /// <param name="property">The property that is set.</param>
    /// <returns>The setter.</returns>
    private static Setter DecorationSetter(ShellWindow window, string state, AvaloniaProperty property)
    {
        var theme = window.WindowDecorationsTheme;
        Assert.NotNull(theme);

        var style = Assert.Single(theme.Children.OfType<Style>(), candidate => Selector(candidate).Contains(state, StringComparison.Ordinal));
        var setter = Assert.IsType<Setter>(Assert.Single(style.Setters));
        Assert.Same(property, setter.Property);
        return setter;
    }
}
