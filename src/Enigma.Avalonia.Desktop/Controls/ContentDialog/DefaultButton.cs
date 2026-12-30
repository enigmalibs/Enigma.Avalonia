namespace Enigma.Avalonia.Desktop.Controls.ContentDialog;

/// <summary>
/// Specifies the main button of a <see cref="ContentDialog"/>: the one focused when it opens.
/// </summary>
public enum DefaultButton
{
    /// <summary>The first usable button of primary, secondary and close.</summary>
    None,

    /// <summary>The primary button.</summary>
    Primary,

    /// <summary>The secondary button.</summary>
    Secondary,

    /// <summary>The close button.</summary>
    Close
}
