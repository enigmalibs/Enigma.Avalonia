using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;

namespace Enigma.Avalonia.Desktop.Showcase.Services;

/// <summary>What a page can change about the main window while the application runs.</summary>
/// <remarks>
/// The main window binds to it and a page sets it, so neither has to know the other: a page ViewModel
/// that took the window's ViewModel would depend on the whole shell to change one value.
/// </remarks>
public class ShellSettings : ObservableObject
{
    /// <summary>Gets or sets how the navigation rail draws its entries.</summary>
    public NavigationDisplayMode NavigationDisplayMode { get; set => SetProperty(ref field, value); }
}
