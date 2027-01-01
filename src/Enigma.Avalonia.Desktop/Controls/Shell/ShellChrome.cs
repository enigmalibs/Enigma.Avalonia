using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// What a <see cref="ShellWindow"/> has to know about the platform's window chrome: the border Avalonia
/// draws where the platform draws none, and which presses on a title bar are the title bar's.
/// </summary>
internal static class ShellChrome
{
    /// <summary>
    /// Builds the theme that gives the border Avalonia draws itself, where the platform draws none (X11), the
    /// colour of this library's borders. The platform theme's own is a much brighter line.
    /// </summary>
    /// <remarks>
    /// The border is not part of the window's template: it belongs to <see cref="WindowDrawnDecorations"/>,
    /// themed through <see cref="Window.WindowDecorationsTheme"/>. The theme built here derives from the
    /// platform theme's and changes that one brush.
    /// </remarks>
    /// <param name="window">The window, whose resources hold the platform theme's.</param>
    /// <returns>The theme, or <see langword="null"/> when the platform theme has none to derive from.</returns>
    public static ControlTheme? CreateDrawnBorderTheme(Window window)
    {
        if (!window.TryFindResource(typeof(WindowDrawnDecorations), window.ActualThemeVariant, out var found)) return null;
        if (found is not ControlTheme platformTheme) return null;

        // The selector needs its pseudo-class: the template sets the brush itself, and only a style that
        // depends on a state of the control takes precedence over a template's own value.
        Style border = new(x => x.Nesting().Class(":has-border").Template().OfType<Border>().Name("PART_WindowBorder"));
        border.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("EnigmaBorderBrush")));

        ControlTheme theme = new(typeof(WindowDrawnDecorations)) { BasedOn = platformTheme };
        theme.Add(border);
        return theme;
    }

    /// <summary>
    /// Tells a press on the title bar itself, or on something in it that is only drawn, from a press that
    /// belongs to a control in the title bar.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A press that a control marks as handled never reaches the title bar. Several controls act on the
    /// release and leave the press unhandled, though: a menu item without a sub-menu is one. Starting a move
    /// on such a press would hand the pointer to the system, and the control would never see the release. So
    /// a press is left alone when anything between its source and the title bar can take the keyboard focus,
    /// or carries the platform's role for an interactive element.
    /// </para>
    /// <para>
    /// A press in a popup opened from the title bar is routed to the title bar too, through the control that
    /// opened the popup; its source is not drawn in the title bar, which is how it is told apart.
    /// </para>
    /// </remarks>
    /// <param name="source">The element the press was made on.</param>
    /// <param name="titleBar">The title bar.</param>
    /// <returns><see langword="true"/> when the press is one the title bar may act on.</returns>
    public static bool IsPressOnTitleBar(object? source, Visual? titleBar)
    {
        for (var visual = source as Visual; visual is not null; visual = visual.GetVisualParent())
        {
            if (ReferenceEquals(visual, titleBar)) return true;
            if (visual is InputElement { Focusable: true }) return false;

            var role = WindowDecorationProperties.GetElementRole(visual);
            if (role is WindowDecorationsElementRole.User or WindowDecorationsElementRole.DecorationsElement) return false;
        }

        return false;
    }
}
