using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Ribbon;
using Enigma.Avalonia.Desktop.Theming;
using Enigma.Avalonia.Desktop.UnitTests.Controls;
using Enigma.Avalonia.Desktop.UnitTests.Themes;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Theming;

/// <summary>
/// One colour drives every accent-dependent key: this library's, in both variants, and FluentTheme's.
/// </summary>
/// <remarks>
/// The headless session shares one <see cref="Application"/> across the assembly, so every test that
/// merges a palette into it removes it again (<see cref="Merged"/>).
/// </remarks>
public sealed class AccentPaletteTests
{
    private static readonly Color Purple = Color.Parse("#7A5AF8");

    /// <summary>A palette merged into the application for the duration of a test.</summary>
    private sealed class Merged : IDisposable
    {
        /// <summary>Merges a palette after the theme, where an application is documented to put it.</summary>
        /// <param name="accent">The accent colour.</param>
        public Merged(Color? accent)
        {
            Palette = new AccentPalette { Accent = accent };
            Application.Current!.Resources.MergedDictionaries.Add(Palette);
            Dispatcher.UIThread.RunJobs();
        }

        /// <summary>Gets the merged palette.</summary>
        public AccentPalette Palette { get; }

        /// <inheritdoc/>
        public void Dispose()
        {
            Application.Current!.Resources.MergedDictionaries.Remove(Palette);
            Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static Color AppColor(string key, ThemeVariant variant)
    {
        Assert.True(Application.Current!.TryFindResource(key, variant, out var value), $"'{key}' does not resolve.");
        return Assert.IsType<Color>(value);
    }

    private static Color BrushColor(string key)
    {
        Assert.True(Application.Current!.TryFindResource(key, Application.Current!.ActualThemeVariant, out var value));
        return Assert.IsAssignableFrom<ISolidColorBrush>(value).Color;
    }

    private static double Contrast(Color first, Color second)
    {
        double a = Luminance(first), b = Luminance(second);
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);

        static double Luminance(Color color) => (0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));
        static double Linear(byte channel) => channel / 255.0 <= 0.04045 ? channel / 255.0 / 12.92 : Math.Pow(((channel / 255.0) + 0.055) / 1.055, 2.4);
    }

    /// <summary>Every accent-dependent brush of this library, and FluentTheme's accent, take the colour.</summary>
    /// <param name="variantName">The variant to activate.</param>
    [AvaloniaTheory]
    [InlineData("Dark")]
    [InlineData("Light")]
    public void OneColour_RecoloursTheLibraryAndFluentTheme(string variantName)
    {
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;
        var defaultSelection = AppColor("EnigmaSelectionColor", variant);
        var defaultHover = AppColor("EnigmaAccentHoverColor", variant);

        using Merged merged = new(Purple);
        Application.Current!.RequestedThemeVariant = variant;
        Dispatcher.UIThread.RunJobs();

        Assert.Equal(Purple, BrushColor("EnigmaAccentBrush"));
        Assert.Equal(Purple, BrushColor("TextControlBorderBrushFocused"));
        Assert.Equal(Purple, BrushColor("ComboBoxBorderBrushPressed"));
        Assert.NotEqual(defaultHover, BrushColor("EnigmaAccentHoverBrush"));
        Assert.NotEqual(defaultSelection, BrushColor("EnigmaSelectionBrush"));
        Assert.Equal(BrushColor("EnigmaSelectionBrush"), BrushColor("TextControlSelectionHighlightColor"));
        Assert.Equal(Purple, BrushColor("AccentButtonBackground"));
        Assert.Equal(Purple, BrushColor("SystemControlHighlightAccentBrush"));
    }

    /// <summary>
    /// From the theme's own accent, the derivation gives back the theme's own hover and selection — so a
    /// custom accent looks like it was part of the palette.
    /// </summary>
    /// <param name="variantName">The variant to compare.</param>
    [AvaloniaTheory]
    [InlineData("Dark")]
    [InlineData("Light")]
    public void TheDefaultAccent_DerivesTheThemesOwnColours(string variantName)
    {
        var declared = ThemeSource.ColorValues(variantName);
        AccentPalette palette = new() { Accent = Color.Parse(declared["EnigmaAccentColor"]) };
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;

        foreach (var key in new[] { "EnigmaAccentColor", "EnigmaAccentHoverColor", "EnigmaSelectionColor" })
        {
            Assert.True(palette.TryGetResource(key, variant, out var value));
            var derived = Assert.IsType<Color>(value);
            var expected = Color.Parse(declared[key]);
            int[] errors = [Math.Abs(derived.R - expected.R), Math.Abs(derived.G - expected.G), Math.Abs(derived.B - expected.B)];
            Assert.True(errors.Max() <= 6, $"{key}: {derived} is too far from {expected}.");
        }
    }

    /// <summary>The theme's text stays readable on a selection, however light or dark the accent is.</summary>
    /// <param name="accent">The accent colour.</param>
    [AvaloniaTheory]
    [InlineData("#FFD400")]
    [InlineData("#A4DE02")]
    [InlineData("#FF8C00")]
    [InlineData("#00A38C")]
    [InlineData("#E5484D")]
    [InlineData("#FFFFFF")]
    [InlineData("#000000")]
    public void TheSelection_CarriesTheThemesTextInBothVariants(string accent)
    {
        using Merged merged = new(Color.Parse(accent));

        foreach (var variant in new[] { ThemeVariant.Dark, ThemeVariant.Light })
        {
            var contrast = Contrast(AppColor("EnigmaForegroundColor", variant), AppColor("EnigmaSelectionColor", variant));
            Assert.True(contrast >= 4.5, $"{accent} in {variant}: {contrast:0.00}");
        }
    }

    /// <summary>Changing the property at runtime repaints; clearing it gives the theme's colours back.</summary>
    [AvaloniaFact]
    public void ChangingTheAccent_RepaintsAndNullRestoresTheTheme()
    {
        var themeAccent = BrushColor("EnigmaAccentBrush");
        var themeSelection = BrushColor("EnigmaSelectionBrush");
        var fluentAccent = BrushColor("AccentButtonBackground");

        using Merged merged = new(null);
        Assert.False(merged.Palette.HasResources);
        Assert.Equal(themeAccent, BrushColor("EnigmaAccentBrush"));

        merged.Palette.Accent = Purple;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(Purple, BrushColor("EnigmaAccentBrush"));

        merged.Palette.Accent = Colors.Teal;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(Colors.Teal, BrushColor("EnigmaAccentBrush"));
        Assert.Equal(Colors.Teal, BrushColor("AccentButtonBackground"));

        merged.Palette.Accent = null;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(themeAccent, BrushColor("EnigmaAccentBrush"));
        Assert.Equal(themeSelection, BrushColor("EnigmaSelectionBrush"));
        Assert.Equal(fluentAccent, BrushColor("AccentButtonBackground"));
    }

    /// <summary>
    /// The end-to-end proof, on controls already on screen: a framework accent button and a checked
    /// ribbon toggle both follow the property.
    /// </summary>
    [AvaloniaFact]
    public void LiveControls_FollowTheAccent()
    {
        Button button = new() { Content = "Save", Classes = { "accent" } };
        RibbonToggleButton toggle = new() { Header = "Bold", IsChecked = true };
        var window = ControlCatalog.Realise(new StackPanel { Children = { button, toggle } });

        try
        {
            using Merged merged = new(Purple);

            var presenter = button.GetVisualDescendants().OfType<ContentPresenter>().First();
            Assert.Equal(Purple, Assert.IsAssignableFrom<ISolidColorBrush>(presenter.Background).Color);
            Assert.Contains(
                toggle.GetVisualDescendants().OfType<Border>(),
                border => border.BorderBrush is ISolidColorBrush brush && brush.Color == Purple);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>The accent is opaque whatever the alpha channel says: it fills buttons that carry text.</summary>
    [AvaloniaFact]
    public void TheAlphaChannel_IsIgnored()
    {
        AccentPalette palette = new() { Accent = Color.FromArgb(0x40, 0x7A, 0x5A, 0xF8) };

        Assert.True(palette.TryGetResource("SystemAccentColor", ThemeVariant.Dark, out var system));
        Assert.True(palette.TryGetResource("EnigmaAccentColor", ThemeVariant.Dark, out var enigma));
        Assert.Equal(Purple, system);
        Assert.Equal(Purple, enigma);
    }

    /// <summary>
    /// A custom variant takes the colours of the built-in one it inherits from, and a lookup without a
    /// variant finds none of the variant-dependent keys — as with the theme's own <c>Colors.axaml</c>.
    /// </summary>
    [AvaloniaFact]
    public void AVariant_ResolvesThroughTheOneItInheritsFrom()
    {
        AccentPalette palette = new() { Accent = Purple };
        ThemeVariant dim = new("Dim", ThemeVariant.Light);

        Assert.True(palette.TryGetResource("EnigmaSelectionColor", ThemeVariant.Light, out var light));
        Assert.True(palette.TryGetResource("EnigmaSelectionColor", dim, out var inherited));
        Assert.Equal(light, inherited);
        Assert.False(palette.TryGetResource("EnigmaSelectionColor", null, out _));
    }

    /// <summary>The severity colours carry a meaning of their own, so the palette leaves them alone.</summary>
    [AvaloniaFact]
    public void TheSeverityColours_DoNotFollowTheAccent()
    {
        using Merged merged = new(Purple);

        foreach (var (key, literal) in ThemeSource.ColorValues("Dark")
                     .Where(pair => pair.Key is not ("EnigmaAccentColor" or "EnigmaAccentHoverColor" or "EnigmaSelectionColor")))
        {
            Assert.Equal(Color.Parse(literal), AppColor(key, ThemeVariant.Dark));
        }
    }
}
