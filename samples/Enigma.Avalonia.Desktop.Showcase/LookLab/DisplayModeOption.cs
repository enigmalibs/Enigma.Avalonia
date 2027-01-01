using Enigma.Avalonia.Desktop.Controls.Navigation;

namespace Enigma.Avalonia.Desktop.Showcase.LookLab;

/// <summary>One choice of the navigation tab's selector: a display mode and the words it is offered under.</summary>
/// <param name="Label">What the selector shows.</param>
/// <param name="Mode">The display mode every previewed rail takes.</param>
public sealed record DisplayModeOption(string Label, NavigationDisplayMode Mode);
