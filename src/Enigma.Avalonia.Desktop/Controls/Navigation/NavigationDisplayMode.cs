namespace Enigma.Avalonia.Desktop.Controls.Navigation;

/// <summary>
/// Specifies how a <see cref="NavigationView"/> draws its entries: the size of the icon, and where the
/// title goes.
/// </summary>
public enum NavigationDisplayMode
{
    /// <summary>A large icon with the title below it. The default.</summary>
    LargeIconWithTitleBelow,

    /// <summary>A large icon alone; the title is its tooltip.</summary>
    LargeIconWithTooltip,

    /// <summary>A small icon with the title beside it, on one line.</summary>
    SmallIconWithTitleBeside,

    /// <summary>A small icon alone; the title is its tooltip.</summary>
    SmallIconWithTooltip
}
