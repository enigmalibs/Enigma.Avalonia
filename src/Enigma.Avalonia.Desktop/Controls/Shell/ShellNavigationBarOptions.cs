using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// What <c>AddNavigationBar</c> hands to the application: the navigation rail the window is about to show,
/// the side it sits on, and the navigation service that drives it.
/// </summary>
public sealed class ShellNavigationBarOptions
{
    /// <summary>
    /// Gets the rail the window will show. <see cref="DisplayMode"/>, <see cref="PaneSize"/> and
    /// <see cref="Logo"/> are shortcuts for its properties; everything else is set on it directly.
    /// </summary>
    /// <remarks>
    /// The window gives the rail the orientation that fits <see cref="Placement"/>, and draws its separator on
    /// the side of the content; both follow <see cref="ShellWindow.NavigationBarPlacement"/> afterwards.
    /// </remarks>
    public NavigationView View { get; } = new();

    /// <summary>
    /// Gets or sets the side of the content the rail sits on. Defaults to <see cref="Dock.Left"/>.
    /// </summary>
    public Dock Placement { get; set; } = Dock.Left;

    /// <summary>
    /// Gets or sets how the entries are drawn: a shortcut for <see cref="NavigationView.DisplayMode"/>.
    /// </summary>
    public NavigationDisplayMode DisplayMode
    {
        get => View.DisplayMode;
        set => View.DisplayMode = value;
    }

    /// <summary>
    /// Gets or sets the width of a rail on the left or on the right, or the greatest height of one at the top
    /// or at the bottom: a shortcut for <see cref="NavigationView.PaneSize"/>. Left unset, the theme gives
    /// the rail the size that fits <see cref="DisplayMode"/>.
    /// </summary>
    public double PaneSize
    {
        get => View.PaneSize;
        set => View.PaneSize = value;
    }

    /// <summary>
    /// Gets or sets what is shown before the entries: a shortcut for <see cref="NavigationView.Logo"/>.
    /// </summary>
    public object? Logo
    {
        get => View.Logo;
        set => View.Logo = value;
    }

    /// <summary>
    /// Gets or sets the navigation service the rail and the window follow. With one, the rail shows the
    /// service's entries, the rail's selection and the service's are the same, and the window's content is
    /// the service's current page. Without one, the rail is the application's to fill and to listen to.
    /// </summary>
    /// <remarks>
    /// The service has to raise <see cref="System.ComponentModel.INotifyPropertyChanged.PropertyChanged"/>
    /// for its selected item and its current page, as <see cref="NavigationService"/> does. The window
    /// stops listening to it when it closes and when its navigation bar is replaced.
    /// </remarks>
    public INavigationService? Service { get; set; }
}
