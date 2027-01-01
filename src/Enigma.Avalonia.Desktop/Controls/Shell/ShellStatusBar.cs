using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Metadata;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// A thin bar for the bottom of a window, with items at its two ends: what the application is doing on the
/// left, what it is set to on the right.
/// </summary>
/// <remarks>
/// An item is any control. Text in the bar is small and in the secondary text colour unless the item says
/// otherwise.
/// </remarks>
public class ShellStatusBar : TemplatedControl
{
    /// <summary>Gets the items at the left end of the bar, in order.</summary>
    [Content]
    public AvaloniaList<Control> LeftItems { get; } = new();

    /// <summary>Gets the items at the right end of the bar, in order: the last one is at the edge.</summary>
    public AvaloniaList<Control> RightItems { get; } = new();
}
