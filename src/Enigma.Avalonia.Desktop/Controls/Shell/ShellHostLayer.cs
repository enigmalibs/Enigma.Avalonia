using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;

// Inside Enigma.Avalonia.Desktop.Controls.*, the names ContentDialog and InfoBar are the namespaces of
// those controls before they are the controls: the aliases are how this file reaches the types.
using ContentDialogControl = Enigma.Avalonia.Desktop.Controls.ContentDialog.ContentDialog;
using InfoBarControl = Enigma.Avalonia.Desktop.Controls.InfoBar.InfoBar;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// The three host controls a <see cref="ShellWindow"/> owns for the dialog, overlay and info bar services,
/// and their places in the window's template.
/// </summary>
internal sealed class ShellHostLayer
{
    /// <summary>The name of the template part that shows <see cref="Dialog"/>.</summary>
    public const string DialogPartName = "PART_DialogHost";

    /// <summary>The name of the template part that shows <see cref="Overlay"/>.</summary>
    public const string OverlayPartName = "PART_OverlayHost";

    /// <summary>The name of the template part that shows <see cref="InfoBar"/>.</summary>
    public const string InfoBarPartName = "PART_InfoBarHost";

    /// <summary>The place of <see cref="Dialog"/> in the current template.</summary>
    private ContentPresenter? _dialogPlace;

    /// <summary>The place of <see cref="Overlay"/> in the current template.</summary>
    private ContentPresenter? _overlayPlace;

    /// <summary>The place of <see cref="InfoBar"/> in the current template.</summary>
    private ContentPresenter? _infoBarPlace;

    /// <summary>Initializes a new instance of the <see cref="ShellHostLayer"/> class, with its three hosts.</summary>
    public ShellHostLayer()
    {
        Dialog.PropertyChanged += OnHostPropertyChanged;
        Overlay.PropertyChanged += OnHostPropertyChanged;
    }

    /// <summary>Raised when a dialog or an overlay opens while none was open, and when the last one closes.</summary>
    public event EventHandler? IsModalChanged;

    /// <summary>Gets the dialog host.</summary>
    public ContentDialogControl Dialog { get; } = new();

    /// <summary>Gets the overlay host.</summary>
    public Overlay Overlay { get; } = new();

    /// <summary>Gets the info bar host.</summary>
    public InfoBarControl InfoBar { get; } = new();

    /// <summary>Gets a value indicating whether a dialog or an overlay is open.</summary>
    public bool IsModal => Dialog.IsOpen || Overlay.IsOpen;

    /// <summary>
    /// Moves the hosts from their places in the previous template to their places in a new one. They are
    /// controls, and a control has one parent: each leaves the old place before it takes the new one.
    /// </summary>
    /// <param name="scope">The names of the new template.</param>
    public void MoveTo(INameScope scope)
    {
        _dialogPlace = Place(_dialogPlace, scope, DialogPartName, Dialog);
        _overlayPlace = Place(_overlayPlace, scope, OverlayPartName, Overlay);
        _infoBarPlace = Place(_infoBarPlace, scope, InfoBarPartName, InfoBar);
    }

    /// <summary>Moves one host from its previous place to its new one.</summary>
    /// <param name="previous">The host's place in the previous template, if any.</param>
    /// <param name="scope">The names of the new template.</param>
    /// <param name="partName">The name of the host's place.</param>
    /// <param name="host">The host control.</param>
    /// <returns>The host's place in the new template, or <see langword="null"/> when the template has none.</returns>
    private static ContentPresenter? Place(ContentPresenter? previous, INameScope scope, string partName, Control host)
    {
        if (previous is not null) previous.Content = null;

        var presenter = scope.Find<ContentPresenter>(partName);
        if (presenter is not null) presenter.Content = host;
        return presenter;
    }

    /// <summary>Follows the dialog and the overlay as they open and close.</summary>
    /// <param name="sender">The dialog host or the overlay host.</param>
    /// <param name="e">Details about the property that changed.</param>
    private void OnHostPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ContentDialogControl.IsOpenProperty || e.Property == Overlay.IsOpenProperty)
            IsModalChanged?.Invoke(this, EventArgs.Empty);
    }
}
