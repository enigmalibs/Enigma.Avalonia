using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Enigma.Avalonia.Mobile.Theming;
using Xunit;

namespace Enigma.Avalonia.Mobile.UnitTests.Theming;

/// <summary>
/// The accent in the mobile package. The derivation itself is covered by the desktop tests, on the same
/// source file; these check that the mobile assembly ships it and that it reaches the mobile theme.
/// </summary>
public sealed class AccentPaletteTests
{
    private static readonly Color Purple = Color.Parse("#7A5AF8");

    /// <summary>The type lives in the package's own namespace, and is the only one it exports.</summary>
    [AvaloniaFact]
    public void TheMobileAssembly_ExportsTheAccentPaletteOnly()
    {
        var exported = typeof(AccentPalette).Assembly.GetExportedTypes()
            .Where(type => type.Namespace?.StartsWith("Enigma.", StringComparison.Ordinal) == true)
            .Select(type => type.FullName);

        Assert.Equal(["Enigma.Avalonia.Mobile.Theming.AccentPalette"], exported);
    }

    /// <summary>Merged after the theme, it re-colours the shared brushes and FluentTheme's accent.</summary>
    [AvaloniaFact]
    public void TheAccent_RecoloursTheMobileThemeAndFluentTheme()
    {
        var resources = Application.Current!.Resources;
        AccentPalette palette = new() { Accent = Purple };
        resources.MergedDictionaries.Add(palette);

        try
        {
            Dispatcher.UIThread.RunJobs();

            foreach (var key in new[] { "EnigmaAccentBrush", "TextControlBorderBrushFocused", "AccentButtonBackground" })
            {
                Assert.True(Application.Current!.TryFindResource(key, ThemeVariant.Dark, out var value), $"'{key}' does not resolve.");
                Assert.Equal(Purple, Assert.IsAssignableFrom<ISolidColorBrush>(value).Color);
            }
        }
        finally
        {
            resources.MergedDictionaries.Remove(palette);
            Dispatcher.UIThread.RunJobs();
        }
    }

    /// <summary>The documented XAML form compiles, and wins over the theme merged before it.</summary>
    /// <param name="variantName">The variant to resolve against.</param>
    [AvaloniaTheory]
    [InlineData("Dark")]
    [InlineData("Light")]
    public void TheXamlForm_OverridesTheThemeMergedBeforeIt(string variantName)
    {
        AccentedTheme theme = new();
        var variant = variantName == "Dark" ? ThemeVariant.Dark : ThemeVariant.Light;

        Assert.True(theme.TryGetResource("EnigmaAccentColor", variant, out var accent));
        Assert.Equal(Purple, accent);
        Assert.True(theme.TryGetResource("EnigmaSurfaceColor", variant, out _));
    }
}
