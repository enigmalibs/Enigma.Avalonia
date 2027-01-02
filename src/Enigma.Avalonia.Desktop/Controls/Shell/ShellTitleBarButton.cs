using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// A button of the application's for the title bar of a <see cref="ShellWindow"/>: flat, and as high as
/// the bar, like the window's own buttons beside it.
/// </summary>
/// <remarks>
/// <para>
/// Put one, or a horizontal panel of several, in <see cref="ShellWindow.TitleBarLeadingContent"/> or
/// <see cref="ShellWindow.TitleBarTrailingContent"/>. It is a <see cref="Button"/> in everything but its
/// look and its height: the command, the content, the click and the flyout are the button's.
/// </para>
/// <para>
/// The title bar centres what the application puts in it, so a control there is as high as it asks to be.
/// This button asks for all the height it is offered, as long as its
/// <see cref="Layoutable.VerticalAlignment"/> is <see cref="VerticalAlignment.Stretch"/>, which is the
/// default: it fills the bar whatever the bar's height. With another alignment, or where no height is set
/// to it, it is as high as its content. <see cref="Layoutable.Height"/>,
/// <see cref="Layoutable.MinHeight"/> and <see cref="Layoutable.MaxHeight"/> apply as for any control.
/// </para>
/// <para>
/// Like the window's own buttons, it is not a tab stop, and a click on it leaves the keyboard focus where
/// it is. Set <see cref="InputElement.Focusable"/> to make it one.
/// </para>
/// </remarks>
public class ShellTitleBarButton : Button
{
    /// <summary>
    /// Gets the key the theme is looked up with: <see cref="ShellTitleBarButton"/>, and not the
    /// <see cref="Button"/> it derives from, whose look it does not share.
    /// </summary>
    protected override Type StyleKeyOverride => typeof(ShellTitleBarButton);

    /// <summary>
    /// Measures the button, and asks for the whole height it is offered while it stretches vertically.
    /// </summary>
    /// <param name="availableSize">The size the parent offers.</param>
    /// <returns>The size of the content, as high as the room offered when the button stretches.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = base.MeasureOverride(availableSize);

        // A parent that centres its child arranges it at the height it asked for, and the title bar's
        // slots do: asking for the whole height is what makes the button as high as the bar. Where the
        // height is not limited there is nothing to fill.
        if (VerticalAlignment != VerticalAlignment.Stretch || double.IsInfinity(availableSize.Height)) return desired;

        return desired.WithHeight(Math.Max(desired.Height, availableSize.Height));
    }
}
