using System;
using System.Collections.Generic;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Avalonia.Desktop.Showcase.Services;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>Backs the shell page: the regions of the main window, switched while the application runs.</summary>
/// <remarks>
/// The page sets <see cref="ShellSettings"/> and never sees the window: <see cref="ShellRegions"/> applies the
/// settings to it. Every switch is a property of <c>ShellWindow</c>, so an application that wants a fixed
/// shell writes the same values once, at startup.
/// </remarks>
public class ShellDemoPageViewModel : ObservableObject
{
    /// <summary>Initializes a new instance of the <see cref="ShellDemoPageViewModel"/> class.</summary>
    /// <param name="shell">What the pages change about the main window.</param>
    public ShellDemoPageViewModel(ShellSettings shell) => Shell = shell;

    /// <summary>Gets what this page changes about the main window.</summary>
    public ShellSettings Shell { get; }

    /// <summary>Gets the two places of the menu bar.</summary>
    public IReadOnlyList<ShellMenuBarPlacement> MenuBarPlacements { get; } = Enum.GetValues<ShellMenuBarPlacement>();

    /// <summary>Gets the four sides the navigation bar can sit on, clockwise from the left.</summary>
    public IReadOnlyList<Dock> NavigationBarPlacements { get; } = [Dock.Left, Dock.Top, Dock.Right, Dock.Bottom];

    /// <summary>Gets the four display modes of the rail, in the order the enum declares them.</summary>
    public IReadOnlyList<NavigationDisplayMode> DisplayModes { get; } = Enum.GetValues<NavigationDisplayMode>();
}
