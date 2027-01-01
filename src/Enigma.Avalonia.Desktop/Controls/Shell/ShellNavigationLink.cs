using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// Keeps a navigation rail added with <c>AddNavigationBar</c> in step with its window: the rail's shape with
/// the side it sits on and, when there is a navigation service, the rail and the window's content with it.
/// </summary>
/// <remarks>
/// <para>
/// The link looks after itself. It ends when the window closes and when the window's navigation bar is no
/// longer its rail, and then lets go of everything the service owns: the service's entries leave the rail
/// and its page leaves the window. They are controls, and a control in a closed window would keep that
/// window alive, and could not be shown in another.
/// </para>
/// </remarks>
internal sealed class ShellNavigationLink
{
    /// <summary>The thickness of the line between the rail and the content: the one the rail's theme gives it.</summary>
    private const double SeparatorThickness = 2;

    /// <summary>The window the rail is in.</summary>
    private readonly ShellWindow _window;

    /// <summary>The rail.</summary>
    private readonly NavigationView _view;

    /// <summary>The service the rail and the window follow, if any.</summary>
    private readonly INavigationService? _service;

    /// <summary>Whether the link has ended.</summary>
    private bool _isReleased;

    /// <summary>Initializes a new instance of the <see cref="ShellNavigationLink"/> class.</summary>
    /// <param name="window">The window the rail is in.</param>
    /// <param name="view">The rail.</param>
    /// <param name="service">The service the rail and the window follow, if any.</param>
    private ShellNavigationLink(ShellWindow window, NavigationView view, INavigationService? service)
    {
        _window = window;
        _view = view;
        _service = service;
    }

    /// <summary>Tells whether a service can be followed: it has to say when its properties change.</summary>
    /// <param name="service">The service.</param>
    /// <returns><see langword="true"/> when the service raises property changes.</returns>
    public static bool CanFollow(INavigationService service) => service is INotifyPropertyChanged;

    /// <summary>
    /// Links a rail that is the window's navigation bar to the window, and to a navigation service if one is
    /// given.
    /// </summary>
    /// <param name="window">The window; its navigation bar is <paramref name="view"/> already.</param>
    /// <param name="view">The rail.</param>
    /// <param name="service">The service the rail and the window follow, or <see langword="null"/>.</param>
    public static void Attach(ShellWindow window, NavigationView view, INavigationService? service)
    {
        ShellNavigationLink link = new(window, view, service);
        link.Start();
    }

    /// <summary>Gives the rail its shape, fills it from the service and starts listening.</summary>
    private void Start()
    {
        Shape();
        _window.PropertyChanged += OnWindowPropertyChanged;
        _window.Closed += OnWindowClosed;

        if (_service is null) return;

        _view.Items = _service.Items;
        _view.FooterItems = _service.FooterItems;
        _view.SelectedItem = _service.SelectedItem;
        _view.PropertyChanged += OnViewPropertyChanged;
        if (_service is INotifyPropertyChanged notifier) notifier.PropertyChanged += OnServicePropertyChanged;

        // A placeholder the application put in the window stays until the service has a page to show.
        if (_service.CurrentPage is { } page) _window.Content = page;
    }

    /// <summary>
    /// Gives the rail the orientation that fits the side it sits on, and draws its separator on the side of
    /// the content.
    /// </summary>
    private void Shape()
    {
        var placement = _window.NavigationBarPlacement;

        _view.Orientation = placement is Dock.Top or Dock.Bottom
            ? NavigationOrientation.Horizontal
            : NavigationOrientation.Vertical;
        _view.BorderThickness = placement switch
        {
            Dock.Left => new Thickness(0, 0, SeparatorThickness, 0),
            Dock.Right => new Thickness(SeparatorThickness, 0, 0, 0),
            Dock.Top => new Thickness(0, 0, 0, SeparatorThickness),
            _ => new Thickness(0, SeparatorThickness, 0, 0),
        };
    }

    /// <summary>Ends the link, and takes what the service owns out of the rail and out of the window.</summary>
    private void Release()
    {
        if (_isReleased) return;

        _isReleased = true;
        _window.PropertyChanged -= OnWindowPropertyChanged;
        _window.Closed -= OnWindowClosed;

        if (_service is null) return;

        _view.PropertyChanged -= OnViewPropertyChanged;
        if (_service is INotifyPropertyChanged notifier) notifier.PropertyChanged -= OnServicePropertyChanged;

        _view.SelectedItem = null;
        _view.Items = null;
        _view.FooterItems = null;
        if (_service.CurrentPage is { } page && ReferenceEquals(_window.Content, page)) _window.Content = null;
    }

    /// <summary>Follows the window: the rail changes shape with its side, and the link ends with its rail.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">Details about the property that changed.</param>
    private void OnWindowPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ShellWindow.NavigationBarPlacementProperty)
            Shape();
        else if (e.Property == ShellWindow.NavigationBarProperty && !ReferenceEquals(_window.NavigationBar, _view))
            Release();
    }

    /// <summary>Ends the link when the window has closed.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The event data.</param>
    private void OnWindowClosed(object? sender, EventArgs e) => Release();

    /// <summary>Hands the entry the user selected in the rail to the service.</summary>
    /// <param name="sender">The rail.</param>
    /// <param name="e">Details about the property that changed.</param>
    private void OnViewPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != NavigationView.SelectedItemProperty || _service is null) return;

        if (!ReferenceEquals(_service.SelectedItem, _view.SelectedItem))
            _service.SelectedItem = _view.SelectedItem;
    }

    /// <summary>Follows the service: its selected entry is the rail's, and its page is the window's content.</summary>
    /// <param name="sender">The service.</param>
    /// <param name="e">The name of the property that changed, or none when several did.</param>
    private void OnServicePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // A service is free to navigate from another thread; the rail and the window are not.
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => OnServicePropertyChanged(sender, e));
            return;
        }

        if (_isReleased || _service is null) return;

        var all = string.IsNullOrEmpty(e.PropertyName);
        if (all || e.PropertyName == nameof(INavigationService.SelectedItem))
            _view.SelectedItem = _service.SelectedItem;
        if (all || e.PropertyName == nameof(INavigationService.CurrentPage))
            _window.Content = _service.CurrentPage;
    }
}
