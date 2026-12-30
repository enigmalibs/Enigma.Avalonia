using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

// Enigma.Avalonia.Mobile compiles this very file as a linked item, so an edit here ships in both
// packages. The namespace is the only difference: an application that references both packages must not
// meet the same type name twice.
#if ENIGMA_AVALONIA_MOBILE
namespace Enigma.Avalonia.Mobile.Theming;
#else
namespace Enigma.Avalonia.Desktop.Theming;
#endif

/// <summary>
/// Re-colours the whole theme from one accent colour: this library's accent, accent-hover and selection
/// colours in both variants, and the accent every FluentTheme control paints with.
/// </summary>
/// <remarks>
/// <para>
/// Merge it into <c>Application.Resources</c> <b>after</b> the theme's <c>Fluent.axaml</c>: the last
/// dictionary that defines a key wins, so placed before it, its <c>Enigma*</c> colours are ignored.
/// </para>
/// <para>
/// <see cref="Accent"/> can be changed at any time, and everything on screen follows. Without an accent
/// it defines nothing, and the theme keeps its own colours.
/// </para>
/// </remarks>
public class AccentPalette : ResourceProvider
{
    /// <summary>Defines the <see cref="Accent"/> property.</summary>
    public static readonly StyledProperty<Color?> AccentProperty =
        AvaloniaProperty.Register<AccentPalette, Color?>(nameof(Accent));

    /// <summary>The WCAG AA contrast ratio for body text.</summary>
    private const double MinimumTextContrast = 4.5;

    /// <summary>The Dark variant's <c>EnigmaForegroundColor</c>: the text drawn on a Dark selection.</summary>
    private static readonly Color DarkForeground = Color.FromRgb(0xBC, 0xBE, 0xC4);

    /// <summary>FluentTheme's accent keys, the same in both variants.</summary>
    private Dictionary<string, Color> _shared = [];

    /// <summary>This library's accent-dependent keys in the Dark variant.</summary>
    private Dictionary<string, Color> _dark = [];

    /// <summary>This library's accent-dependent keys in the Light variant.</summary>
    private Dictionary<string, Color> _light = [];

    /// <summary>
    /// Gets or sets the accent colour, or <see langword="null"/> to keep the theme's own colours. Its
    /// alpha channel is ignored: an accent is opaque.
    /// </summary>
    /// <remarks>
    /// FluentTheme draws white text on accent-filled controls, so choose a colour that carries it.
    /// </remarks>
    public Color? Accent
    {
        get => GetValue(AccentProperty);
        set => SetValue(AccentProperty, value);
    }

    /// <inheritdoc/>
    public override bool HasResources => _shared.Count > 0;

    /// <inheritdoc/>
    public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
    {
        if (key is string name
            && (_shared.TryGetValue(name, out var color) || (ColorsOf(theme)?.TryGetValue(name, out color) ?? false)))
        {
            value = color;
            return true;
        }

        value = null;
        return false;
    }

    /// <summary>Derives every colour again when <see cref="Accent"/> changes.</summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == AccentProperty)
        {
            Derive(change.GetNewValue<Color?>());
            RaiseResourcesChanged();
        }
    }

    /// <summary>Finds the colours of a variant, or of the built-in variant it inherits from.</summary>
    /// <param name="theme">The variant a resource is looked up for.</param>
    /// <returns>The variant's colours, or <see langword="null"/> when it is neither Dark nor Light.</returns>
    private Dictionary<string, Color>? ColorsOf(ThemeVariant? theme)
    {
        for (var variant = theme; variant is not null; variant = variant.InheritVariant)
        {
            if (variant == ThemeVariant.Dark) return _dark;
            if (variant == ThemeVariant.Light) return _light;
        }

        return null;
    }

    /// <summary>Fills the three colour sets from an accent, or empties them.</summary>
    /// <param name="accent">The accent colour.</param>
    /// <remarks>
    /// The amounts are calibrated on the theme's own accent: <c>#3574F0</c> gives back, within a few
    /// units per channel, the hover and selection colours <c>Colors.axaml</c> declares.
    /// </remarks>
    private void Derive(Color? accent)
    {
        if (accent is not { } value)
        {
            (_shared, _dark, _light) = ([], [], []);
            return;
        }

        var opaque = Color.FromRgb(value.R, value.G, value.B);

        // The lightness steps FluentTheme applies to the operating system's accent.
        _shared = new Dictionary<string, Color>(StringComparer.Ordinal)
        {
            ["SystemAccentColor"] = opaque,
            ["SystemAccentColorDark1"] = Lighten(opaque, -28.5 / 255),
            ["SystemAccentColorDark2"] = Lighten(opaque, -49.0 / 255),
            ["SystemAccentColorDark3"] = Lighten(opaque, -74.5 / 255),
            ["SystemAccentColorLight1"] = Lighten(opaque, 39.0 / 255),
            ["SystemAccentColorLight2"] = Lighten(opaque, 70.0 / 255),
            ["SystemAccentColorLight3"] = Lighten(opaque, 103.0 / 255),
        };
        _dark = new Dictionary<string, Color>(StringComparer.Ordinal)
        {
            ["EnigmaAccentColor"] = opaque,
            ["EnigmaAccentHoverColor"] = Mix(opaque, Colors.White, 0.11),
            ["EnigmaSelectionColor"] = DarkSelection(opaque),
        };
        _light = new Dictionary<string, Color>(StringComparer.Ordinal)
        {
            ["EnigmaAccentColor"] = opaque,
            ["EnigmaAccentHoverColor"] = Mix(opaque, Colors.Black, 0.12),
            ["EnigmaSelectionColor"] = Mix(opaque, Colors.White, 0.70),
        };
    }

    /// <summary>
    /// Darkens an accent into a Dark selection fill, further for a light accent, until the theme's text
    /// is readable on it. The Light selection needs no such care: it is pale whatever the accent.
    /// </summary>
    /// <param name="accent">The accent colour.</param>
    /// <returns>The selection colour.</returns>
    private static Color DarkSelection(Color accent)
    {
        var amount = 0.44;
        var selection = Mix(accent, Colors.Black, amount);

        while (Contrast(DarkForeground, selection) < MinimumTextContrast)
        {
            amount += 0.02;
            selection = Mix(accent, Colors.Black, amount);
        }

        return selection;
    }

    /// <summary>Moves a colour's HSL lightness, keeping its hue and saturation.</summary>
    /// <param name="color">The colour.</param>
    /// <param name="step">The lightness to add, negative to darken.</param>
    /// <returns>The new colour.</returns>
    private static Color Lighten(Color color, double step)
    {
        var hsl = color.ToHsl();
        return new HslColor(hsl.A, hsl.H, hsl.S, Math.Clamp(hsl.L + step, 0, 1)).ToRgb();
    }

    /// <summary>Blends a colour towards another.</summary>
    /// <param name="color">The starting colour.</param>
    /// <param name="target">The colour to blend towards.</param>
    /// <param name="amount">How far to go, from 0 to 1.</param>
    /// <returns>The blended colour.</returns>
    private static Color Mix(Color color, Color target, double amount)
    {
        return Color.FromRgb(Channel(color.R, target.R), Channel(color.G, target.G), Channel(color.B, target.B));

        byte Channel(byte from, byte to) => (byte)Math.Round(from + ((to - from) * amount));
    }

    /// <summary>Computes the WCAG contrast ratio between a light and a darker colour.</summary>
    /// <param name="light">The lighter colour.</param>
    /// <param name="dark">The darker colour.</param>
    /// <returns>The ratio; below 1 when the colours are the other way round.</returns>
    private static double Contrast(Color light, Color dark)
    {
        return (Luminance(light) + 0.05) / (Luminance(dark) + 0.05);

        static double Luminance(Color color)
            => (0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));

        static double Linear(byte channel)
        {
            var value = channel / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
