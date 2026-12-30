using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace Enigma.Avalonia.Desktop.Controls.ContentDialog;

/// <summary>
/// Moves the focus into a <see cref="ContentDialog"/> when it opens, and back to where it was when it closes.
/// </summary>
/// <param name="dialog">The dialog.</param>
/// <param name="findMainButton">Finds the button to focus, among those the user can press.</param>
internal sealed class DialogFocus(ContentDialog dialog, Func<Button?> findMainButton)
{
    /// <summary>The element that had the focus before the dialog opened, until it gets it back.</summary>
    private IInputElement? _previousFocus;

    /// <summary>How <see cref="_previousFocus"/> had been focused, so that a visible focus comes back visible.</summary>
    private NavigationMethod _previousFocusMethod;

    /// <summary>Remembers the focused element, then focuses the main button once the dialog is on screen.</summary>
    public void OnOpened()
    {
        if (TopLevel.GetTopLevel(dialog) is not { } topLevel)
            return;

        // Nothing has the focus when this dialog opens right after the previous one on the same host: the
        // element to go back to is then still the one remembered for the previous dialog.
        if (!dialog.IsKeyboardFocusWithin && topLevel.FocusManager?.GetFocusedElement() is { } focused)
        {
            _previousFocus = focused;
            _previousFocusMethod = focused is StyledElement element && element.Classes.Contains(":focus-visible")
                ? NavigationMethod.Tab
                : NavigationMethod.Unspecified;
        }

        Dispatcher.UIThread.Post(FocusTheMainButton, DispatcherPriority.Loaded);
    }

    /// <summary>Plans to give the focus back, if it is in the dialog that closes.</summary>
    public void OnClosing()
    {
        if (!dialog.IsKeyboardFocusWithin)
        {
            _previousFocus = null;
            return;
        }

        // Later, not now: the button that opened the dialog is often disabled until the command that awaits
        // the result has finished.
        Dispatcher.UIThread.Post(RestoreFocus, DispatcherPriority.Loaded);
    }

    /// <summary>Forgets the element to give the focus back to, which belongs to the window the dialog leaves.</summary>
    public void Forget() => _previousFocus = null;

    /// <summary>Focuses the main button, unless something in the dialog has the focus already.</summary>
    private void FocusTheMainButton()
    {
        if (!dialog.IsOpen || !dialog.FocusMainButton || dialog.IsKeyboardFocusWithin)
            return;

        // The first time a dialog opens, its template is only applied by the layout pass.
        dialog.UpdateLayout();

        // Focused as if by Tab, so that the focus is drawn: the user has to see what Enter will press.
        findMainButton()?.Focus(NavigationMethod.Tab);
    }

    /// <summary>Gives the focus back to the element that had it, unless the application moved it since.</summary>
    private void RestoreFocus()
    {
        // Open again: the element is kept for when that dialog closes.
        if (dialog.IsOpen || _previousFocus is not { } previous)
            return;

        _previousFocus = null;

        if (dialog.IsKeyboardFocusWithin || TopLevel.GetTopLevel(dialog)?.FocusManager?.GetFocusedElement() is null)
            previous.Focus(_previousFocusMethod);
    }
}
