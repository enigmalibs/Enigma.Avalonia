using Avalonia.Controls;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// What <c>AddTopMenuBar</c> hands to the application: the menu the window is about to show, and where.
/// </summary>
public sealed class ShellMenuBarOptions
{
    /// <summary>
    /// Gets the menu the window will show. It is an ordinary Avalonia <c>Menu</c>:
    /// bind it, style it or fill it as any other.
    /// </summary>
    public Menu Menu { get; } = new();

    /// <summary>Gets the top-level entries of <see cref="Menu"/>: a shortcut for <c>Menu.Items</c>.</summary>
    public ItemCollection Items => Menu.Items;

    /// <summary>
    /// Gets or sets where the menu is shown. Defaults to <see cref="ShellMenuBarPlacement.BelowTitleBar"/>.
    /// </summary>
    public ShellMenuBarPlacement Placement { get; set; } = ShellMenuBarPlacement.BelowTitleBar;
}
