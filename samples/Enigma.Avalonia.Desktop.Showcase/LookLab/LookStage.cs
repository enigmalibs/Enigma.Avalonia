using Avalonia.Controls;

namespace Enigma.Avalonia.Desktop.Showcase.LookLab;

/// <summary>A window in miniature: a mock page with one modal surface — a dialog or an overlay — drawn
/// over it.</summary>
/// <remarks>
/// A scrim can only be judged over something. The stage supplies that something, clips what it hosts to
/// its own bounds, and keeps the surface away from the application's own hosts: a preview never covers
/// the real window.
/// </remarks>
public class LookStage : ContentControl;
