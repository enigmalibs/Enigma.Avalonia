using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Controls.InfoBar;

namespace Enigma.Avalonia.Desktop.Showcase.LookLab;

/// <summary>Opens a previewed dialog or info bar again as soon as it closes.</summary>
/// <remarks>
/// The previews are live controls, so that their buttons can be hovered, pressed and reached with the
/// keyboard — and a live dialog closes when one of its buttons is pressed. A preview that stayed closed
/// would leave an empty frame. <c>lab:KeepOpen.IsEnabled="True"</c> on the control puts it back.
/// </remarks>
public sealed class KeepOpen
{
    /// <summary>Defines the <c>KeepOpen.IsEnabled</c> attached property.</summary>
    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<KeepOpen, Control, bool>("IsEnabled");

    /// <summary>Starts watching a control when the property is set on it.</summary>
    static KeepOpen() => IsEnabledProperty.Changed.AddClassHandler<Control>(OnIsEnabledChanged);

    /// <summary>Not created: the class only owns the attached property.</summary>
    private KeepOpen()
    {
    }

    /// <summary>Gets whether a previewed control opens again when it closes.</summary>
    /// <param name="control">The dialog or the info bar.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool GetIsEnabled(Control control) => control.GetValue(IsEnabledProperty);

    /// <summary>Sets whether a previewed control opens again when it closes.</summary>
    /// <param name="control">The dialog or the info bar.</param>
    /// <param name="value"><see langword="true"/> to open it again.</param>
    public static void SetIsEnabled(Control control, bool value) => control.SetValue(IsEnabledProperty, value);

    /// <summary>Watches the control's properties, or stops watching them.</summary>
    /// <param name="control">The control the property was set on.</param>
    /// <param name="e">The change.</param>
    private static void OnIsEnabledChanged(Control control, AvaloniaPropertyChangedEventArgs e)
    {
        control.PropertyChanged -= OnPropertyChanged;

        if (e.GetNewValue<bool>())
            control.PropertyChanged += OnPropertyChanged;
    }

    /// <summary>Opens the control again once it has finished closing.</summary>
    /// <param name="sender">The watched control.</param>
    /// <param name="e">The change.</param>
    private static void OnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        var closed = (e.Property == ContentDialog.IsOpenProperty || e.Property == InfoBar.IsOpenProperty)
            && e.NewValue is false;

        if (!closed || sender is not Control control)
            return;

        // Later, not now: the property must not change again while its change is still being delivered.
        Dispatcher.UIThread.Post(() => Reopen(control));
    }

    /// <summary>Opens a dialog or an info bar, unless the preview was turned off in the meantime.</summary>
    /// <param name="control">The control to open.</param>
    private static void Reopen(Control control)
    {
        if (!GetIsEnabled(control))
            return;

        switch (control)
        {
            case ContentDialog dialog:
                dialog.IsOpen = true;
                break;
            case InfoBar bar:
                bar.IsOpen = true;
                break;
        }
    }
}
