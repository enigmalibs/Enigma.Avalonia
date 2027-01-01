using Avalonia.Collections;
using Avalonia.Controls;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// What <c>AddStatusBar</c> hands to the application: the status bar the window is about to show.
/// </summary>
public sealed class ShellStatusBarOptions
{
    /// <summary>Gets the status bar the window will show.</summary>
    public ShellStatusBar StatusBar { get; } = new();

    /// <summary>
    /// Gets the items at the left end of the bar: a shortcut for <see cref="ShellStatusBar.LeftItems"/>.
    /// </summary>
    public AvaloniaList<Control> LeftItems => StatusBar.LeftItems;

    /// <summary>
    /// Gets the items at the right end of the bar: a shortcut for <see cref="ShellStatusBar.RightItems"/>.
    /// </summary>
    public AvaloniaList<Control> RightItems => StatusBar.RightItems;

    /// <summary>Adds a piece of text to the bar, and returns it so the application can change it later.</summary>
    /// <param name="text">The text to show first, or <see langword="null"/> for none yet.</param>
    /// <param name="right">
    /// <see langword="true"/> to add the text at the right end of the bar; at the left end otherwise.
    /// </param>
    /// <returns>The <see cref="TextBlock"/> that was added: set or bind its <c>Text</c> to update the bar.</returns>
    public TextBlock AddText(string? text = null, bool right = false)
    {
        TextBlock block = new() { Text = text };
        (right ? RightItems : LeftItems).Add(block);
        return block;
    }
}
