using Avalonia.Media;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>An accent colour offered on the settings page.</summary>
/// <param name="Name">The name shown in the picker.</param>
/// <param name="Color">The colour, or <see langword="null"/> for the theme's own.</param>
public record AccentChoice(string Name, Color? Color);
