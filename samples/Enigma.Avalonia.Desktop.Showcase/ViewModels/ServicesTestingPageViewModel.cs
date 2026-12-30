namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>Backs the services page, which has one demo each for the content dialog, the overlay and the info bar.</summary>
/// <remarks>
/// All three services follow the same shape — the window registered a host control at startup, and
/// from here a ViewModel just calls <c>ShowAsync</c> and awaits it. The await is the useful part: it
/// completes when the user dismisses the surface, so a decision reads as a return value rather than a
/// callback.
/// </remarks>
public class ServicesTestingPageViewModel
{
    /// <summary>Initializes a new instance of the <see cref="ServicesTestingPageViewModel"/> class.</summary>
    /// <param name="dialogs">The content dialog demo.</param>
    /// <param name="overlay">The overlay demo.</param>
    /// <param name="infoBars">The info bar demo.</param>
    public ServicesTestingPageViewModel(DialogDemoViewModel dialogs, OverlayDemoViewModel overlay, InfoBarDemoViewModel infoBars)
    {
        Dialogs = dialogs;
        Overlay = overlay;
        InfoBars = infoBars;
    }

    /// <summary>Gets the content dialog demo.</summary>
    public DialogDemoViewModel Dialogs { get; }

    /// <summary>Gets the overlay demo.</summary>
    public OverlayDemoViewModel Overlay { get; }

    /// <summary>Gets the info bar demo.</summary>
    public InfoBarDemoViewModel InfoBars { get; }
}
