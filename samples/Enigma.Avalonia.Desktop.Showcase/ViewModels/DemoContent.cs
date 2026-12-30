using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>Content the services demos build in code, for surfaces that are configured from a view model.</summary>
internal static class DemoContent
{
    /// <summary>Creates a wrapping text block whose foreground follows a theme brush.</summary>
    /// <param name="text">The text to show.</param>
    /// <param name="brushKey">The theme resource key supplying the foreground.</param>
    /// <returns>The text block, bound to the brush as a dynamic resource.</returns>
    public static TextBlock ThemedText(string text, string brushKey)
    {
        var block = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap };

        // A dynamic resource, not a fixed brush: content built in code follows a runtime theme switch
        // exactly like content declared in XAML.
        block[!TextBlock.ForegroundProperty] = new DynamicResourceExtension(brushKey);
        return block;
    }
}
