using System;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// Adds the regions of a <see cref="ShellWindow"/> one line each: a top menu bar, a navigation bar, a status
/// bar and a right panel.
/// </summary>
/// <remarks>
/// <para>
/// Each method creates the region's control, hands it to the application through an options object, and
/// puts it in the window. Each returns the window, so the calls can be chained. Calling one again replaces
/// the region; not calling one leaves the window without it.
/// </para>
/// <para>
/// They are shortcuts. Every region is a property of the window too (<see cref="ShellWindow.MenuBar"/>,
/// <see cref="ShellWindow.NavigationBar"/>, <see cref="ShellWindow.StatusBar"/>,
/// <see cref="ShellWindow.RightPanel"/>), to set from XAML or to give a control of the application's own.
/// </para>
/// </remarks>
public static class ShellWindowExtensions
{
    extension(ShellWindow shell)
    {
        /// <summary>Gives the window a menu bar, below its title bar or in it.</summary>
        /// <param name="configure">
        /// Fills the menu and chooses its place; it receives the <see cref="ShellMenuBarOptions"/>.
        /// </param>
        /// <returns>The window.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        public ShellWindow AddTopMenuBar(Action<ShellMenuBarOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);

            ShellMenuBarOptions options = new();
            configure(options);

            shell.MenuBarPlacement = options.Placement;
            shell.MenuBar = options.Menu;
            return shell;
        }

        /// <summary>
        /// Gives the window a navigation rail on one side of its content, driven by a navigation service when
        /// one is given.
        /// </summary>
        /// <remarks>
        /// With <see cref="ShellNavigationBarOptions.Service"/>, the window's content becomes the service's
        /// current page, now if it has one and each time it changes. The window lets go of the service, of
        /// its entries and of its page when it closes and when its navigation bar is replaced.
        /// </remarks>
        /// <param name="configure">
        /// Sets the rail up; it receives the <see cref="ShellNavigationBarOptions"/>.
        /// </param>
        /// <returns>The window.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">
        /// The service given does not raise property changes, so the window could not follow it. The window is
        /// left untouched.
        /// </exception>
        public ShellWindow AddNavigationBar(Action<ShellNavigationBarOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);

            ShellNavigationBarOptions options = new();
            configure(options);

            if (options.Service is { } service && !ShellNavigationLink.CanFollow(service))
            {
                throw new ArgumentException(
                    "The navigation service must implement INotifyPropertyChanged, as NavigationService does: " +
                    "the shell follows its SelectedItem and its CurrentPage.",
                    nameof(configure));
            }

            // The bar is replaced first: the link of the previous rail ends on that change, and gives back
            // the entries of its service before this rail takes them.
            shell.NavigationBarPlacement = options.Placement;
            shell.NavigationBar = options.View;
            ShellNavigationLink.Attach(shell, options.View, options.Service);
            return shell;
        }

        /// <summary>Gives the window a status bar along its bottom edge.</summary>
        /// <param name="configure">
        /// Fills the bar; it receives the <see cref="ShellStatusBarOptions"/>.
        /// </param>
        /// <returns>The window.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        public ShellWindow AddStatusBar(Action<ShellStatusBarOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);

            ShellStatusBarOptions options = new();
            configure(options);

            shell.StatusBar = options.StatusBar;
            return shell;
        }

        /// <summary>
        /// Gives the window a panel on the right of its content, which the user opens and closes.
        /// </summary>
        /// <param name="configure">
        /// Sets the panel's content and how it starts; it receives the <see cref="ShellRightPanelOptions"/>.
        /// </param>
        /// <returns>The window.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        public ShellWindow AddRightPanel(Action<ShellRightPanelOptions> configure)
        {
            ArgumentNullException.ThrowIfNull(configure);

            ShellRightPanelOptions options = new();
            configure(options);

            shell.RightPanelTitle = options.Title;
            shell.RightPanelWidth = options.Width;
            shell.IsRightPanelToggleVisible = options.IsToggleVisible;
            shell.RightPanel = options.Content;

            // A binding on the panel's state is kept: the value goes through it.
            shell.SetCurrentValue(ShellWindow.IsRightPanelOpenProperty, options.IsOpen);
            return shell;
        }
    }
}
