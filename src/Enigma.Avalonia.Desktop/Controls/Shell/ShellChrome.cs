using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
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
    /// shadow is, so a press in it does not reach a window behind, and the window snaps by its outer edge.
    /// A wider shadow needs a wider room, at that price. Only <see cref="DrawnResizeBand"/> of it resizes
    /// the window.
    /// </remarks>
    public const double DrawnShadowRoom = 40;

    /// <summary>
    /// How far outside the border Avalonia draws the window is resized from: about what a desktop gives
    /// its own windows. The border resizes it too. Avalonia resizes it from the whole room of the shadow.
    /// </summary>
    public const double DrawnResizeBand = 8;

    /// <summary>
    /// How far the grip of a corner reaches along each of the two edges that meet at it, from the corner
    /// of the window's content: twice the band, so that a pointer coming along an edge finds the corner
    /// before it is past it.
    /// </summary>
    public const double DrawnResizeCornerReach = 16;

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
    /// Computes the part of the shadow's room the window is not resized from: on each side, what is
    /// further from the border than <see cref="DrawnResizeBand"/>.
    /// </summary>
    /// <param name="shadow">The room Avalonia keeps for the shadow.</param>
    /// <returns>The depth of that part on each side, zero where the room is no wider than the band.</returns>
    public static Thickness IdleShadowRoom(Thickness shadow)
    {
        return new Thickness(Idle(shadow.Left), Idle(shadow.Top), Idle(shadow.Right), Idle(shadow.Bottom));

        static double Idle(double room) => Math.Max(0, room - DrawnResizeBand);
    }

    /// <summary>
    /// Computes how deep the band the window is resized from is on each side, going out from the
    /// window's content: the border, and <see cref="DrawnResizeBand"/> of the shadow's room or all of a
    /// room that is narrower.
    /// </summary>
    /// <param name="frame">The thickness of the border Avalonia draws.</param>
    /// <param name="shadow">The room Avalonia keeps for the shadow.</param>
    /// <returns>The depth of the band on each side; zero where Avalonia draws neither.</returns>
    public static Thickness ResizeBand(Thickness frame, Thickness shadow) => frame + shadow - IdleShadowRoom(shadow);

    /// <summary>
    /// Computes the margin that keeps one of the grips Avalonia resizes the window by out of the part of
    /// the shadow's room the window is not resized from, and lets the grip of a corner reach along the
    /// two edges that meet at it.
    /// </summary>
    /// <remarks>
    /// Avalonia lays a grip out over the border and the whole room of the shadow: an edge's grip along its
    /// side, a corner's in the corner. Each stretches in the rectangle it is given, so a margin on the
    /// sides that touch the outer edge of the platform window leaves the part next to the border. On
    /// the two other sides of a corner's grip a negative margin enlarges it by
    /// <see cref="DrawnResizeCornerReach"/>, over the ends of the two edges' bands; the part that then
    /// lies over the window's content is taken out by <see cref="ResizeCornerOutline"/>.
    /// </remarks>
    /// <param name="role">The grip's role, which says the edge or the corner it is at.</param>
    /// <param name="idle">The part of the shadow's room the window is not resized from, on each side.</param>
    /// <param name="band">The depth of the band the window is resized from, on each side.</param>
    /// <returns>The grip's margin; none for a role that is not a grip's.</returns>
    public static Thickness ResizeGripMargin(WindowDecorationsElementRole role, Thickness idle, Thickness band)
    {
        // A negative margin enlarges: by the reach where the corner has an outline, by nothing elsewhere.
        var grown = ResizeCornerOutline(role, band) is null ? 0 : -DrawnResizeCornerReach;

        return role switch
        {
            WindowDecorationsElementRole.ResizeN => new Thickness(0, idle.Top, 0, 0),
            WindowDecorationsElementRole.ResizeS => new Thickness(0, 0, 0, idle.Bottom),
            WindowDecorationsElementRole.ResizeW => new Thickness(idle.Left, 0, 0, 0),
            WindowDecorationsElementRole.ResizeE => new Thickness(0, 0, idle.Right, 0),
            WindowDecorationsElementRole.ResizeNW => new Thickness(idle.Left, idle.Top, grown, grown),
            WindowDecorationsElementRole.ResizeNE => new Thickness(grown, idle.Top, idle.Right, grown),
            WindowDecorationsElementRole.ResizeSW => new Thickness(idle.Left, grown, grown, idle.Bottom),
            WindowDecorationsElementRole.ResizeSE => new Thickness(grown, grown, idle.Right, idle.Bottom),
            _ => default,
        };
    }

    /// <summary>
    /// Computes the outline of the grip of a corner, in the grip's own coordinates once it has the margin
    /// <see cref="ResizeGripMargin"/> gives it: an L, which is the band around the corner and
    /// <see cref="DrawnResizeCornerReach"/> of the band of each of the two edges.
    /// </summary>
    /// <remarks>
    /// The grip itself is a rectangle, and the rectangle around the L covers the corner of the window's
    /// content. The grip is clipped to this outline, and a hit test honours a clip: the content's corner
    /// stays the content's.
    /// </remarks>
    /// <param name="role">The grip's role.</param>
    /// <param name="band">The depth of the band the window is resized from, on each side.</param>
    /// <returns>
    /// The six corners of the L, starting at the corner of the platform window's side; or
    /// <see langword="null"/> for a role that is no corner's, and where one of the two sides has no band.
    /// </returns>
    public static IReadOnlyList<Point>? ResizeCornerOutline(WindowDecorationsElementRole role, Thickness band)
    {
        (bool Left, bool Top)? corner = role switch
        {
            WindowDecorationsElementRole.ResizeNW => (true, true),
            WindowDecorationsElementRole.ResizeNE => (false, true),
            WindowDecorationsElementRole.ResizeSW => (true, false),
            WindowDecorationsElementRole.ResizeSE => (false, false),
            _ => null,
        };

        if (corner is not var (left, top)) return null;

        var across = left ? band.Left : band.Right;
        var down = top ? band.Top : band.Bottom;
        if (across <= 0 || down <= 0) return null;

        var width = across + DrawnResizeCornerReach;
        var height = down + DrawnResizeCornerReach;

        // Written for the top-left corner, and mirrored for the three others.
        return [At(0, 0), At(width, 0), At(width, down), At(across, down), At(across, height), At(0, height)];

        Point At(double x, double y) => new(left ? x : width - x, top ? y : height - y);
    }

    /// <summary>
    /// Narrows the band the window is resized from to the border and <see cref="DrawnResizeBand"/> next to
    /// it, where Avalonia draws the window's frame and resizes the window from the whole room of the
    /// shadow, and gives the corners their reach along the edges.
    /// </summary>
    /// <remarks>
    /// The grips are Avalonia's, and of a type it keeps to itself: eight elements in a layer above the
    /// window, each with the role of an edge or a corner (read from Avalonia.Controls 12.1.4 and 12.2.2).
    /// They are found by that role, among the children of the host's children. Where there is none, as
    /// on a platform that draws the frame itself, nothing is changed. The corners' grips come after the
    /// edges' in their layer: where both are, the corner's is the one a press meets.
    /// </remarks>
    /// <param name="host">The window's visual parent, which holds what Avalonia draws around the window.</param>
    /// <param name="window">The window, which is one of the host's children and holds no grip.</param>
    /// <param name="frame">The thickness of the border Avalonia draws now.</param>
    /// <param name="shadow">The room Avalonia keeps for the shadow now.</param>
    public static void NarrowResizeGrips(Visual host, Visual? window, Thickness frame, Thickness shadow)
    {
        var idle = IdleShadowRoom(shadow);
        var band = ResizeBand(frame, shadow);

        foreach (var layer in host.GetVisualChildren())
        {
            if (ReferenceEquals(layer, window)) continue;

            foreach (var child in layer.GetVisualChildren())
            {
                if (child is not Layoutable grip) continue;

                var role = WindowDecorationProperties.GetElementRole(grip);
                if (!IsResizeGrip(role)) continue;

                grip.Margin = ResizeGripMargin(role, idle, band);
                ClipTo(grip, ResizeCornerOutline(role, band));
            }
        }
    }

    /// <summary>
    /// Clips a grip to an outline, or to nothing. A grip that already has that outline keeps its clip:
    /// this runs each time the window's bounds change, and a new clip is a new thing to render.
    /// </summary>
    /// <param name="grip">The grip.</param>
    /// <param name="outline">The outline in the grip's own coordinates, or <see langword="null"/> for none.</param>
    private static void ClipTo(Visual grip, IReadOnlyList<Point>? outline)
    {
        if (outline is null)
        {
            grip.Clip = null;
            return;
        }

        if (grip.Clip is PolylineGeometry current && current.Points.SequenceEqual(outline)) return;

        grip.Clip = new PolylineGeometry(outline, true);
    }

    /// <summary>Tells the roles of the grips a window is resized by from every other role.</summary>
    /// <param name="role">The role of an element of the window's decorations.</param>
    /// <returns><see langword="true"/> for the role of an edge's or a corner's grip.</returns>
    private static bool IsResizeGrip(WindowDecorationsElementRole role) => role is
        WindowDecorationsElementRole.ResizeN or WindowDecorationsElementRole.ResizeS or
        WindowDecorationsElementRole.ResizeW or WindowDecorationsElementRole.ResizeE or
        WindowDecorationsElementRole.ResizeNW or WindowDecorationsElementRole.ResizeNE or
        WindowDecorationsElementRole.ResizeSW or WindowDecorationsElementRole.ResizeSE;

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
