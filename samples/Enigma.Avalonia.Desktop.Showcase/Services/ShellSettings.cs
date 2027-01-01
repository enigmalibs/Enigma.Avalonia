using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;

namespace Enigma.Avalonia.Desktop.Showcase.Services;

/// <summary>What a page can change about the main window while the application runs.</summary>
/// <remarks>
/// A page sets it and <see cref="ShellRegions"/> applies it to the window, so neither has to know the
/// other: a page ViewModel that took the window would depend on the whole shell to change one value.
/// </remarks>
public class ShellSettings : ObservableObject
{
    /// <summary>Gets or sets how the navigation rail draws its entries.</summary>
    public NavigationDisplayMode NavigationDisplayMode { get; set => SetProperty(ref field, value); }

    /// <summary>Gets or sets the side of the content the navigation rail sits on.</summary>
    public Dock NavigationBarPlacement { get; set => SetProperty(ref field, value); } = Dock.Left;

    /// <summary>Gets or sets a value indicating whether the window has a menu bar.</summary>
    public bool IsMenuBarVisible { get; set => SetProperty(ref field, value); } = true;

    /// <summary>Gets or sets where the menu bar is shown.</summary>
    public ShellMenuBarPlacement MenuBarPlacement { get; set => SetProperty(ref field, value); } = ShellMenuBarPlacement.InTitleBar;

    /// <summary>Gets or sets a value indicating whether the window has a status bar.</summary>
    public bool IsStatusBarVisible { get; set => SetProperty(ref field, value); } = true;

    /// <summary>Gets or sets a value indicating whether the window has a right panel, open or not.</summary>
    public bool HasRightPanel { get; set => SetProperty(ref field, value); } = true;

    /// <summary>
    /// Gets or sets a value indicating whether the right panel is open. The main window binds to it two-way:
    /// the panel's own buttons change it too.
    /// </summary>
    public bool IsRightPanelOpen { get; set => SetProperty(ref field, value); }
}
