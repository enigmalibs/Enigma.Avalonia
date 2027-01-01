using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// What a <see cref="ShellWindow"/> has to know about the platform's window chrome: the border and the
/// shadow Avalonia draws where the platform draws none, the corners that go with them, and which presses
/// on a title bar are the title bar's.
/// </summary>
internal static class ShellChrome
{
    /// <summary>
    /// The room Avalonia keeps on every side of the window for the shadow it draws itself: about what a
    /// desktop gives the shadow of its own windows. The platform theme keeps 8, which its own shadow does
    /// not fit in.
    /// </summary>
    /// <remarks>
    /// The room is part of the platform window: the X11 backend does not tell the window manager where the
    /// shadow is, so the window is resized from anywhere in it, and snaps by its outer edge. A wider
    /// shadow needs a wider room, at that price.
    /// </remarks>
    public const double DrawnShadowRoom = 40;

    /// <summary>
    /// The shadow Avalonia draws itself: a faint one close to the edge, and a wide one that falls below the
    /// window, about as dark at the window's edge as the shadow a desktop draws. Each ends inside
    /// <see cref="DrawnShadowRoom"/>, so neither is cut off by the edge of the platform window, which is
    /// what makes a shadow look hard.
    /// </summary>
    public static readonly BoxShadows DrawnShadow = new(
        new BoxShadow { OffsetY = 2, Blur = 8, Color = Color.FromArgb(0x26, 0, 0, 0) },
        [new BoxShadow { OffsetY = 8, Blur = 48, Color = Color.FromArgb(0x66, 0, 0, 0) }]);

    /// <summary>
    /// Builds the theme of what Avalonia draws itself around the window, where the platform draws none of
    /// it (X11): the border in the colour of this library's borders and with the window's corners, and a
    /// shadow the size of the ones a desktop gives its windows. The platform theme's own are a much
    /// brighter, square line, and a small, hard shadow.
    /// </summary>
    /// <remarks>
    /// Neither is part of the window's template: they belong to <see cref="WindowDrawnDecorations"/>,
    /// themed through <see cref="Window.WindowDecorationsTheme"/>. The theme built here derives from the
    /// platform theme's, and changes the border's brush and radius, the shadow and the room the shadow is
    /// given. The radius is bound to the window's: a window is given one theme, once, because Avalonia
    /// does not lay its decorations out again when their theme is replaced after the window is shown, and
    /// then draws neither border nor shadow.
    /// </remarks>
    /// <param name="window">
    /// The window, whose resources hold the platform theme's and whose corner radius the border takes.
    /// </param>
    /// <returns>The theme, or <see langword="null"/> when the platform theme has none to derive from.</returns>
    public static ControlTheme? CreateDrawnDecorationsTheme(Window window)
    {
        if (!window.TryFindResource(typeof(WindowDrawnDecorations), window.ActualThemeVariant, out var found)) return null;
        if (found is not ControlTheme platformTheme) return null;

        // The selector needs its pseudo-class: the template sets the brush itself, and only a style that
        // depends on a state of the control takes precedence over a template's own value.
        Style border = new(x => x.Nesting().Class(":has-border").Template().OfType<Border>().Name("PART_WindowBorder"));
        border.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("EnigmaBorderBrush")));
        border.Setters.Add(new Setter(Border.CornerRadiusProperty, window.GetObservable(TemplatedControl.CornerRadiusProperty).ToBinding()));

        // The same selector as the platform theme's own shadow: of two styles that depend on the same
        // state, the derived theme's is the one applied.
        Style shadow = new(x => x.Nesting().Class(":has-shadow").Template().OfType<Border>().Name("PART_WindowBorder"));
        shadow.Setters.Add(new Setter(Border.BoxShadowProperty, DrawnShadow));

        ControlTheme theme = new(typeof(WindowDrawnDecorations)) { BasedOn = platformTheme };
        theme.Setters.Add(new Setter(WindowDrawnDecorations.DefaultShadowThicknessProperty, new Thickness(DrawnShadowRoom)));
        theme.Add(border);
        theme.Add(shadow);
        return theme;
    }

    /// <summary>
    /// Finds what Avalonia draws itself around a window, when it draws anything: the decorations are a
    /// logical child of the window's host, which is the window's visual parent.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <returns>
    /// The decorations, or <see langword="null"/> where the platform draws the window's frame itself, and
    /// on a window that is not shown.
    /// </returns>
    public static WindowDrawnDecorations? FindDrawnDecorations(Window window) =>
        window.GetVisualParent() is ILogical host
            ? host.LogicalChildren.OfType<WindowDrawnDecorations>().FirstOrDefault()
            : null;

    /// <summary>
    /// Computes the radius the window's content is clipped to, so that it fits inside the border Avalonia
    /// draws around it. Where Avalonia draws no border, the content keeps its square corners: the frame is
    /// the system's, or there is none.
    /// </summary>
    /// <remarks>
    /// Avalonia strokes a border along its centre line, which is where the border's radius applies: its
    /// inner edge, where the content starts, turns with half the border's thickness less.
    /// </remarks>
    /// <param name="radius">The window's corner radius, which the drawn border has.</param>
    /// <param name="hasDrawnBorder">Whether Avalonia draws a border around the window.</param>
    /// <param name="frame">The thickness of that border.</param>
    /// <returns>The radius of the content's corners, never negative.</returns>
    public static CornerRadius ContentCornerRadius(CornerRadius radius, bool hasDrawnBorder, Thickness frame)
    {
        if (!hasDrawnBorder) return default;

        return new CornerRadius(
            Inner(radius.TopLeft, frame.Left, frame.Top),
            Inner(radius.TopRight, frame.Right, frame.Top),
            Inner(radius.BottomRight, frame.Right, frame.Bottom),
            Inner(radius.BottomLeft, frame.Left, frame.Bottom));

        static double Inner(double corner, double side, double otherSide) =>
            Math.Max(0, corner - Math.Max(side, otherSide) / 2);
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
