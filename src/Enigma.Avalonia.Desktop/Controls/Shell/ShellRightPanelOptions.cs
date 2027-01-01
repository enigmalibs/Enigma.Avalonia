namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// What <c>AddRightPanel</c> hands to the application: the content of the panel on the right of the window,
/// and how it starts.
/// </summary>
public sealed class ShellRightPanelOptions
{
    /// <summary>Gets or sets the content of the panel. Without content the window has no panel.</summary>
    public object? Content { get; set; }

    /// <summary>Gets or sets the title written at the top of the panel, beside its close button.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the width of the panel. Defaults to 320.</summary>
    public double Width { get; set; } = 320d;

    /// <summary>
    /// Gets or sets a value indicating whether the panel is shown from the start. Defaults to
    /// <see langword="false"/>.
    /// </summary>
    public bool IsOpen { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the title bar has a button that opens and closes the panel.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool IsToggleVisible { get; set; } = true;
}
