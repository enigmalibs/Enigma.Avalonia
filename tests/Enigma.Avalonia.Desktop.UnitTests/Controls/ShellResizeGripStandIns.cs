using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// A layer of eight grips, laid out as Avalonia lays out the ones a window is resized by where it draws
/// the window's frame itself.
/// </summary>
/// <remarks>
/// Avalonia's own layer is of an internal type, and only exists on a platform that draws no frame, which
/// the headless platform is not. This one repeats its layout (read from <c>ResizeGripLayer</c> in
/// Avalonia.Controls 12.1.4, the same in 12.2.2): an edge's grip along its side, between the corners, and
/// a corner's grip as a rectangle in the corner, each as deep as the thickness of its side.
/// </remarks>
internal sealed class ResizeGripLayerStandIn : Control
{
    /// <summary>The roles of the eight grips, in the order Avalonia adds them: the edges, then the corners.</summary>
    public static readonly IReadOnlyList<WindowDecorationsElementRole> Roles =
    [
        WindowDecorationsElementRole.ResizeN, WindowDecorationsElementRole.ResizeS,
        WindowDecorationsElementRole.ResizeW, WindowDecorationsElementRole.ResizeE,
        WindowDecorationsElementRole.ResizeNW, WindowDecorationsElementRole.ResizeNE,
        WindowDecorationsElementRole.ResizeSW, WindowDecorationsElementRole.ResizeSE,
    ];

    /// <summary>The eight grips, by their role.</summary>
    private readonly Dictionary<WindowDecorationsElementRole, Border> _grips = [];

    /// <summary>The depth of the grips on each side.</summary>
    private Thickness _gripThickness;

    /// <summary>Creates the layer and its eight grips.</summary>
    public ResizeGripLayerStandIn()
    {
        foreach (var role in Roles)
        {
            Border grip = new()
            {
                Background = Brushes.Transparent,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch,
            };

            WindowDecorationProperties.SetElementRole(grip, role);
            _grips.Add(role, grip);
            VisualChildren.Add(grip);
        }
    }

    /// <summary>
    /// Gets or sets the depth of the grips on each side: Avalonia gives its layer the thickness of the
    /// frame plus the room of the shadow.
    /// </summary>
    public Thickness GripThickness
    {
        get => _gripThickness;
        set
        {
            _gripThickness = value;
            InvalidateArrange();
        }
    }

    /// <summary>Gets the grip of an edge or a corner.</summary>
    /// <param name="role">The grip's role.</param>
    /// <returns>The grip.</returns>
    public Border Grip(WindowDecorationsElementRole role) => _grips[role];

    /// <summary>Lays the grips out along the sides and in the corners of the layer.</summary>
    /// <param name="finalSize">The layer's size.</param>
    /// <returns>The same size.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var t = _gripThickness;
        var width = finalSize.Width;
        var height = finalSize.Height;
        var along = Math.Max(0, width - t.Left - t.Right);
        var down = Math.Max(0, height - t.Top - t.Bottom);

        Grip(WindowDecorationsElementRole.ResizeN).Arrange(new Rect(t.Left, 0, along, t.Top));
        Grip(WindowDecorationsElementRole.ResizeS).Arrange(new Rect(t.Left, height - t.Bottom, along, t.Bottom));
        Grip(WindowDecorationsElementRole.ResizeW).Arrange(new Rect(0, t.Top, t.Left, down));
        Grip(WindowDecorationsElementRole.ResizeE).Arrange(new Rect(width - t.Right, t.Top, t.Right, down));
        Grip(WindowDecorationsElementRole.ResizeNW).Arrange(new Rect(0, 0, t.Left, t.Top));
        Grip(WindowDecorationsElementRole.ResizeNE).Arrange(new Rect(width - t.Right, 0, t.Right, t.Top));
        Grip(WindowDecorationsElementRole.ResizeSW).Arrange(new Rect(0, height - t.Bottom, t.Left, t.Bottom));
        Grip(WindowDecorationsElementRole.ResizeSE).Arrange(new Rect(width - t.Right, height - t.Bottom, t.Right, t.Bottom));
        return finalSize;
    }
}

/// <summary>
/// What a window's host holds where Avalonia draws the window's frame itself, rebuilt from elements a test
/// can create: the window's place, inside the frame and the room of the shadow, a layer of decorations,
/// and the layer of grips above both.
/// </summary>
internal sealed class ShellHostStandIn
{
    /// <summary>The frame Avalonia draws by default, on every side.</summary>
    public const double Frame = 1;

    /// <summary>Creates the stand-in, and shows it in a window of its own.</summary>
    /// <param name="shadow">The room kept for the shadow on every side.</param>
    public ShellHostStandIn(double shadow)
    {
        Host = new Panel { Children = { Content, Decorations, Grips } };
        Window = new Window { Width = 480, Height = 360, Content = Host };
        SetRoom(new Thickness(shadow));
        Window.Show();
        Settle();
    }

    /// <summary>Gets the window the stand-in is shown in.</summary>
    public Window Window { get; }

    /// <summary>Gets what stands in for the host: every child is laid out over the whole of it.</summary>
    public Panel Host { get; }

    /// <summary>Gets what stands in for the window: laid out inside the frame and the room of the shadow.</summary>
    public Border Content { get; } = new() { Background = Brushes.Gray };

    /// <summary>Gets a layer of decorations that are no grips.</summary>
    public Panel Decorations { get; } = new();

    /// <summary>Gets the layer of grips.</summary>
    public ResizeGripLayerStandIn Grips { get; } = new();

    /// <summary>Gets the thickness of the frame: none while there is no room for the shadow either.</summary>
    public Thickness FrameThickness { get; private set; }

    /// <summary>Gets the room kept for the shadow.</summary>
    public Thickness Shadow { get; private set; }

    /// <summary>Gets the depth Avalonia gives the grips: the frame plus the room of the shadow.</summary>
    public Thickness GripThickness => Grips.GripThickness;

    /// <summary>
    /// Changes the room of the shadow as Avalonia does: the window's place and the depth of the grips
    /// follow, and a room of zero takes the frame away too, as when a window is maximized.
    /// </summary>
    /// <param name="shadow">The new room.</param>
    public void SetRoom(Thickness shadow)
    {
        FrameThickness = shadow == default ? default : new Thickness(Frame);
        Shadow = shadow;
        Grips.GripThickness = FrameThickness + shadow;
        Content.Margin = FrameThickness + shadow;
    }

    /// <summary>Narrows the grips as a shell window does for the frame and the room of the moment.</summary>
    public void Narrow()
    {
        ShellChrome.NarrowResizeGrips(Host, Content, FrameThickness, Shadow);
        Settle();
    }

    /// <summary>Lets the layout follow a change, and the renderer with it: a hit test reads what was rendered.</summary>
    public void Settle()
    {
        Dispatcher.UIThread.RunJobs();
        Window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Gets where a grip is, in the host's coordinates.</summary>
    /// <param name="role">The grip's role.</param>
    /// <returns>The grip's rectangle.</returns>
    public Rect Area(WindowDecorationsElementRole role) => Grips.Grip(role).Bounds;

    /// <summary>
    /// Finds the role a press at a point of the host would have, as Avalonia's platforms do: the role of
    /// the element that is hit, or of the first of its parents that has one.
    /// </summary>
    /// <param name="x">The point's distance from the host's left edge.</param>
    /// <param name="y">The point's distance from the host's top edge.</param>
    /// <returns>The role, <see cref="WindowDecorationsElementRole.None"/> when nothing with a role is hit.</returns>
    public WindowDecorationsElementRole RoleAt(double x, double y)
    {
        var point = Host.TranslatePoint(new Point(x, y), Window);
        if (point is null) return WindowDecorationsElementRole.None;

        var hit = Window.InputHitTest(point.Value) as Visual;

        return (hit?.GetSelfAndVisualAncestors() ?? [])
            .Select(WindowDecorationProperties.GetElementRole)
            .FirstOrDefault(role => role != WindowDecorationsElementRole.None);
    }
}
