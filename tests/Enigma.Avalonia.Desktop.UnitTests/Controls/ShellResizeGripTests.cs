using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// Where a shell window is resized from, where Avalonia draws its frame: the border and a narrow band
/// next to it, and not the whole room Avalonia keeps for the shadow; and the corners, which reach along
/// the edges.
/// </summary>
/// <remarks>
/// The headless platform has Avalonia draw no frame, and so no grips. These tests narrow the grips of a
/// stand-in laid out as Avalonia's are; the grips of a real window are recorded in the shell guide. The
/// headless platform's geometries also answer a hit only roughly, and wrongly inside the corner of an
/// L: the shape of a corner is checked by its numbers here, and hit on a real renderer for the record.
/// </remarks>
public sealed class ShellResizeGripTests
{
    /// <summary>The room of the shadow, as the shell's theme sets it.</summary>
    private const double Room = ShellChrome.DrawnShadowRoom;

    /// <summary>The depth of the band the window is resized from: the frame, and the band outside it.</summary>
    private const double Band = ShellHostStandIn.Frame + ShellChrome.DrawnResizeBand;

    /// <summary>How far a corner reaches along an edge.</summary>
    private const double Reach = ShellChrome.DrawnResizeCornerReach;

    /// <summary>The four corners' roles.</summary>
    private static readonly WindowDecorationsElementRole[] Corners =
    [
        WindowDecorationsElementRole.ResizeNW, WindowDecorationsElementRole.ResizeNE,
        WindowDecorationsElementRole.ResizeSW, WindowDecorationsElementRole.ResizeSE,
    ];

    /// <summary>The four edges' roles.</summary>
    private static readonly WindowDecorationsElementRole[] Edges =
    [
        WindowDecorationsElementRole.ResizeN, WindowDecorationsElementRole.ResizeS,
        WindowDecorationsElementRole.ResizeW, WindowDecorationsElementRole.ResizeE,
    ];

    /// <summary>The band is 8 px, a fifth of the room the shadow is given, and a corner reaches twice as far.</summary>
    [Fact]
    public void TheBand_IsNarrowerThanTheShadowsRoom()
    {
        Assert.Equal(8d, ShellChrome.DrawnResizeBand);
        Assert.True(ShellChrome.DrawnResizeBand < ShellChrome.DrawnShadowRoom);
        Assert.Equal(16d, ShellChrome.DrawnResizeCornerReach);
    }

    /// <summary>
    /// What is not resized from is what lies further from the border than the band: nothing of a room no
    /// wider than the band, on each side by itself.
    /// </summary>
    /// <param name="room">The room of the shadow on one side.</param>
    /// <param name="expected">The part of it the window is not resized from.</param>
    [Theory]
    [InlineData(40, 32)]
    [InlineData(24, 16)]
    [InlineData(9, 1)]
    [InlineData(8, 0)]
    [InlineData(5, 0)]
    [InlineData(0, 0)]
    public void TheIdlePartOfTheRoom_IsWhatLiesBeyondTheBand(double room, double expected)
    {
        Assert.Equal(new Thickness(expected), ShellChrome.IdleShadowRoom(new Thickness(room)));
        Assert.Equal(new Thickness(expected, 0, 0, 32), ShellChrome.IdleShadowRoom(new Thickness(room, 0, 8, 40)));
    }

    /// <summary>
    /// The band is the border and 8 px of the room next to it, or all of a room that is narrower; where
    /// Avalonia draws neither border nor shadow, there is none.
    /// </summary>
    /// <param name="frame">The border's thickness.</param>
    /// <param name="room">The room of the shadow.</param>
    /// <param name="expected">The depth of the band.</param>
    [Theory]
    [InlineData(1, 40, 9)]
    [InlineData(1, 8, 9)]
    [InlineData(1, 5, 6)]
    [InlineData(2, 40, 10)]
    [InlineData(0, 40, 8)]
    [InlineData(0, 0, 0)]
    public void TheBand_IsTheBorderAndEightPixelsOfTheRoom(double frame, double room, double expected)
    {
        Assert.Equal(new Thickness(expected), ShellChrome.ResizeBand(new Thickness(frame), new Thickness(room)));
    }

    /// <summary>
    /// A grip gives up the idle part of the room on the sides it touches the outer edge by: one for an
    /// edge, two for a corner. A corner's grip grows by its reach on its two other sides.
    /// </summary>
    /// <param name="role">The grip's role.</param>
    /// <param name="left">The expected margin at the left.</param>
    /// <param name="top">The expected margin at the top.</param>
    /// <param name="right">The expected margin at the right.</param>
    /// <param name="bottom">The expected margin at the bottom.</param>
    [Theory]
    [InlineData(WindowDecorationsElementRole.ResizeN, 0, 2, 0, 0)]
    [InlineData(WindowDecorationsElementRole.ResizeS, 0, 0, 0, 4)]
    [InlineData(WindowDecorationsElementRole.ResizeW, 1, 0, 0, 0)]
    [InlineData(WindowDecorationsElementRole.ResizeE, 0, 0, 3, 0)]
    [InlineData(WindowDecorationsElementRole.ResizeNW, 1, 2, -16, -16)]
    [InlineData(WindowDecorationsElementRole.ResizeNE, -16, 2, 3, -16)]
    [InlineData(WindowDecorationsElementRole.ResizeSW, 1, -16, -16, 4)]
    [InlineData(WindowDecorationsElementRole.ResizeSE, -16, -16, 3, 4)]
    public void AGripsMargin_IsTheIdleRoomOfItsOuterSides_AndTheReachOfACorner(WindowDecorationsElementRole role, double left, double top, double right, double bottom)
    {
        var margin = ShellChrome.ResizeGripMargin(role, new Thickness(1, 2, 3, 4), new Thickness(Band));

        Assert.Equal(new Thickness(left, top, right, bottom), margin);
    }

    /// <summary>Where there is no band, as when the window is maximized, no grip has a margin: a corner has no reach.</summary>
    [Fact]
    public void WithoutABand_NoGripHasAMargin()
    {
        Assert.All(ResizeGripLayerStandIn.Roles, role =>
        {
            var margin = ShellChrome.ResizeGripMargin(role, default, default);

            // Not even a negative zero, which a reach of nothing taken away would leave on a corner.
            Assert.Equal(default, margin);
            Assert.DoesNotContain('-', margin.ToString());
        });
    }

    /// <summary>An element that is no grip gets no margin: a title bar, a button, an item of the application's.</summary>
    /// <param name="role">A role that is not a grip's.</param>
    [Theory]
    [InlineData(WindowDecorationsElementRole.None)]
    [InlineData(WindowDecorationsElementRole.TitleBar)]
    [InlineData(WindowDecorationsElementRole.User)]
    [InlineData(WindowDecorationsElementRole.DecorationsElement)]
    [InlineData(WindowDecorationsElementRole.CloseButton)]
    public void AnElementThatIsNoGrip_GetsNoMarginAndNoOutline(WindowDecorationsElementRole role)
    {
        Assert.Equal(default, ShellChrome.ResizeGripMargin(role, new Thickness(32), new Thickness(Band)));
        Assert.Null(ShellChrome.ResizeCornerOutline(role, new Thickness(Band)));
    }

    /// <summary>
    /// A corner's outline is an L in a square of band plus reach: the band around the corner, and the
    /// reach along each of the two edges. It starts at the corner of the platform window's side.
    /// </summary>
    /// <param name="role">The corner's role.</param>
    /// <param name="expected">The six corners of the L, as x and y in turn.</param>
    [Theory]
    [InlineData(WindowDecorationsElementRole.ResizeNW, new double[] { 0, 0, 25, 0, 25, 9, 9, 9, 9, 25, 0, 25 })]
    [InlineData(WindowDecorationsElementRole.ResizeNE, new double[] { 25, 0, 0, 0, 0, 9, 16, 9, 16, 25, 25, 25 })]
    [InlineData(WindowDecorationsElementRole.ResizeSW, new double[] { 0, 25, 25, 25, 25, 16, 9, 16, 9, 0, 0, 0 })]
    [InlineData(WindowDecorationsElementRole.ResizeSE, new double[] { 25, 25, 0, 25, 0, 16, 16, 16, 16, 0, 25, 0 })]
    public void ACornersOutline_IsAnLOfTheBandAndTheReach(WindowDecorationsElementRole role, double[] expected)
    {
        var outline = ShellChrome.ResizeCornerOutline(role, new Thickness(Band));

        Assert.NotNull(outline);
        Assert.Equal(PointsOf(expected), outline);
    }

    /// <summary>Each arm of the L is as deep as the band of its own side.</summary>
    [Fact]
    public void ACornersOutline_FollowsTheBandOfEachOfItsTwoSides()
    {
        Thickness band = new(9, 5, 3, 7);

        Assert.Equal(PointsOf(0, 0, 25, 0, 25, 5, 9, 5, 9, 21, 0, 21), ShellChrome.ResizeCornerOutline(WindowDecorationsElementRole.ResizeNW, band));
        Assert.Equal(PointsOf(19, 23, 0, 23, 0, 16, 16, 16, 16, 0, 19, 0), ShellChrome.ResizeCornerOutline(WindowDecorationsElementRole.ResizeSE, band));
    }

    /// <summary>An edge has no outline, and neither has a corner one of whose sides has no band.</summary>
    [Fact]
    public void AnEdge_AndACornerWithoutABand_HaveNoOutline()
    {
        Assert.All(Edges, role => Assert.Null(ShellChrome.ResizeCornerOutline(role, new Thickness(Band))));
        Assert.All(Corners, role => Assert.Null(ShellChrome.ResizeCornerOutline(role, default)));
        Assert.Null(ShellChrome.ResizeCornerOutline(WindowDecorationsElementRole.ResizeNW, new Thickness(0, 9, 9, 9)));
        Assert.Null(ShellChrome.ResizeCornerOutline(WindowDecorationsElementRole.ResizeSE, new Thickness(9, 9, 9, 0)));
    }

    /// <summary>
    /// The L holds the band around the corner and the two arms, to the end of the reach, and leaves out
    /// the square over the corner of the window's content.
    /// </summary>
    /// <param name="role">The corner's role.</param>
    /// <param name="left">Whether the corner is at the left.</param>
    /// <param name="top">Whether the corner is at the top.</param>
    [Theory]
    [InlineData(WindowDecorationsElementRole.ResizeNW, true, true)]
    [InlineData(WindowDecorationsElementRole.ResizeNE, false, true)]
    [InlineData(WindowDecorationsElementRole.ResizeSW, true, false)]
    [InlineData(WindowDecorationsElementRole.ResizeSE, false, false)]
    public void ACornersOutline_HoldsTheArms_AndNotTheContentsCorner(WindowDecorationsElementRole role, bool left, bool top)
    {
        var outline = ShellChrome.ResizeCornerOutline(role, new Thickness(Band));
        Assert.NotNull(outline);

        // Distances from the corner of the platform window's side, mirrored into the grip's coordinates.
        const double size = Band + Reach;
        bool Holds(double across, double down) => Contains(outline, new Point(left ? across : size - across, top ? down : size - down));

        Assert.True(Holds(0.5, 0.5));
        Assert.True(Holds(Band - 0.5, Band - 0.5));
        Assert.True(Holds(size - 0.5, 0.5));
        Assert.True(Holds(size - 0.5, Band - 0.5));
        Assert.True(Holds(0.5, size - 0.5));
        Assert.True(Holds(Band - 0.5, size - 0.5));

        Assert.False(Holds(Band + 0.5, Band + 0.5));
        Assert.False(Holds(size - 0.5, Band + 0.5));
        Assert.False(Holds(Band + 0.5, size - 0.5));
        Assert.False(Holds(size - 0.5, size - 0.5));
    }

    /// <summary>As Avalonia lays them out, the grips cover the frame and the whole room of the shadow.</summary>
    [AvaloniaFact]
    public void AsAvaloniaLaysThemOut_TheGripsCoverTheWholeRoom()
    {
        ShellHostStandIn standIn = new(Room);
        var size = standIn.Host.Bounds.Size;
        var grip = Room + ShellHostStandIn.Frame;

        Assert.Equal(new Rect(grip, 0, size.Width - 2 * grip, grip), standIn.Area(WindowDecorationsElementRole.ResizeN));
        Assert.Equal(new Rect(0, 0, grip, grip), standIn.Area(WindowDecorationsElementRole.ResizeNW));
        Assert.Equal(WindowDecorationsElementRole.ResizeN, standIn.RoleAt(size.Width / 2, 2));
        Assert.Equal(WindowDecorationsElementRole.ResizeNW, standIn.RoleAt(2, 2));
        standIn.Window.Close();
    }

    /// <summary>
    /// Narrowed, every edge's grip ends 8 px outside the border and still reaches the edge of the
    /// content, at its full length.
    /// </summary>
    [AvaloniaFact]
    public void Narrowed_AnEdgesGripIsTheBorderAndTheBandNextToIt()
    {
        ShellHostStandIn standIn = new(Room);
        var size = standIn.Host.Bounds.Size;
        var grip = Room + ShellHostStandIn.Frame;
        var near = grip - Band;
        var along = size.Width - 2 * grip;
        var down = size.Height - 2 * grip;

        standIn.Narrow();

        Assert.Equal(new Rect(grip, near, along, Band), standIn.Area(WindowDecorationsElementRole.ResizeN));
        Assert.Equal(new Rect(grip, size.Height - grip, along, Band), standIn.Area(WindowDecorationsElementRole.ResizeS));
        Assert.Equal(new Rect(near, grip, Band, down), standIn.Area(WindowDecorationsElementRole.ResizeW));
        Assert.Equal(new Rect(size.Width - grip, grip, Band, down), standIn.Area(WindowDecorationsElementRole.ResizeE));
        Assert.All(Edges, role => Assert.Null(standIn.Grips.Grip(role).Clip));
        standIn.Window.Close();
    }

    /// <summary>
    /// Narrowed, a corner's grip starts 8 px outside the border and reaches 16 px past the corner of the
    /// content along both edges; it is clipped to its L, so the content's corner is not under it.
    /// </summary>
    [AvaloniaFact]
    public void Narrowed_ACornersGripReachesAlongBothEdges_AndIsClippedToItsL()
    {
        ShellHostStandIn standIn = new(Room);
        var size = standIn.Host.Bounds.Size;
        var grip = Room + ShellHostStandIn.Frame;
        var near = grip - Band;
        var side = Band + Reach;
        var farX = size.Width - grip - Reach;
        var farY = size.Height - grip - Reach;

        standIn.Narrow();

        Assert.Equal(new Rect(near, near, side, side), standIn.Area(WindowDecorationsElementRole.ResizeNW));
        Assert.Equal(new Rect(farX, near, side, side), standIn.Area(WindowDecorationsElementRole.ResizeNE));
        Assert.Equal(new Rect(near, farY, side, side), standIn.Area(WindowDecorationsElementRole.ResizeSW));
        Assert.Equal(new Rect(farX, farY, side, side), standIn.Area(WindowDecorationsElementRole.ResizeSE));
        Assert.All(Corners, role =>
        {
            var clip = Assert.IsType<PolylineGeometry>(standIn.Grips.Grip(role).Clip);
            Assert.True(clip.IsFilled);
            Assert.Equal(ShellChrome.ResizeCornerOutline(role, new Thickness(Band)), clip.Points);
        });
        standIn.Window.Close();
    }

    /// <summary>Narrowing again with nothing changed keeps the clips it gave: a new one is a new thing to render.</summary>
    [AvaloniaFact]
    public void NarrowedAgain_TheCornersKeepTheirClips()
    {
        ShellHostStandIn standIn = new(Room);
        standIn.Narrow();
        var clip = standIn.Grips.Grip(WindowDecorationsElementRole.ResizeSE).Clip;

        standIn.Narrow();

        Assert.NotNull(clip);
        Assert.Same(clip, standIn.Grips.Grip(WindowDecorationsElementRole.ResizeSE).Clip);
        standIn.Window.Close();
    }

    /// <summary>
    /// A press in the room beyond the band meets no grip, on any side; in the band and on the border it
    /// meets the grip of that side; on the content it meets the content.
    /// </summary>
    [AvaloniaFact]
    public void Narrowed_OnlyTheBandAnswersAPress()
    {
        ShellHostStandIn standIn = new(Room);
        var size = standIn.Host.Bounds.Size;
        var grip = Room + ShellHostStandIn.Frame;
        var beyond = grip - Band - 1;
        var inBand = grip - Band + 1;
        var onBorder = grip - 0.5;
        var centreX = size.Width / 2;
        var centreY = size.Height / 2;

        standIn.Narrow();

        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, 2));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, beyond));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, size.Height - beyond));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(beyond, centreY));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(size.Width - beyond, centreY));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(beyond, beyond));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(grip + Reach / 2, beyond));

        Assert.Equal(WindowDecorationsElementRole.ResizeN, standIn.RoleAt(centreX, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeN, standIn.RoleAt(centreX, onBorder));
        Assert.Equal(WindowDecorationsElementRole.ResizeS, standIn.RoleAt(centreX, size.Height - inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeW, standIn.RoleAt(inBand, centreY));
        Assert.Equal(WindowDecorationsElementRole.ResizeE, standIn.RoleAt(size.Width - inBand, centreY));
        Assert.Equal(WindowDecorationsElementRole.ResizeNW, standIn.RoleAt(inBand, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeNE, standIn.RoleAt(size.Width - inBand, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeSW, standIn.RoleAt(inBand, size.Height - inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeSE, standIn.RoleAt(size.Width - inBand, size.Height - inBand));

        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, centreY));
        standIn.Window.Close();
    }

    /// <summary>
    /// Along an edge, the corner answers up to its reach from the corner of the content, and the edge
    /// beyond it: the corner's grip lies over the end of the edge's.
    /// </summary>
    [AvaloniaFact]
    public void Narrowed_ACornerAnswersAlongItsEdges_UpToItsReach()
    {
        ShellHostStandIn standIn = new(Room);
        var size = standIn.Host.Bounds.Size;
        var grip = Room + ShellHostStandIn.Frame;
        var inBand = grip - Band + 1;
        var within = grip + Reach - 1;
        var past = grip + Reach + 1;

        standIn.Narrow();

        Assert.Equal(WindowDecorationsElementRole.ResizeNW, standIn.RoleAt(within, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeNW, standIn.RoleAt(inBand, within));
        Assert.Equal(WindowDecorationsElementRole.ResizeN, standIn.RoleAt(past, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeW, standIn.RoleAt(inBand, past));

        Assert.Equal(WindowDecorationsElementRole.ResizeSE, standIn.RoleAt(size.Width - within, size.Height - inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeSE, standIn.RoleAt(size.Width - inBand, size.Height - within));
        Assert.Equal(WindowDecorationsElementRole.ResizeS, standIn.RoleAt(size.Width - past, size.Height - inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeE, standIn.RoleAt(size.Width - inBand, size.Height - past));

        Assert.Equal(WindowDecorationsElementRole.ResizeNE, standIn.RoleAt(size.Width - within, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeSW, standIn.RoleAt(inBand, size.Height - within));
        standIn.Window.Close();
    }

    /// <summary>
    /// A room no wider than the band is resized from as a whole: the edges' grips are left as Avalonia
    /// lays them out, and the corners still get their reach. The platform theme's own room is 8 px.
    /// </summary>
    /// <param name="room">The room of the shadow.</param>
    [AvaloniaTheory]
    [InlineData(8)]
    [InlineData(3)]
    public void ARoomNoWiderThanTheBand_IsResizedFromAsAWhole(double room)
    {
        ShellHostStandIn standIn = new(room);
        var size = standIn.Host.Bounds.Size;
        var grip = room + ShellHostStandIn.Frame;

        standIn.Narrow();

        Assert.All(Edges, role => Assert.Equal(default, standIn.Grips.Grip(role).Margin));
        Assert.Equal(new Rect(grip, 0, size.Width - 2 * grip, grip), standIn.Area(WindowDecorationsElementRole.ResizeN));
        Assert.Equal(new Rect(0, 0, grip + Reach, grip + Reach), standIn.Area(WindowDecorationsElementRole.ResizeNW));
        Assert.Equal(ShellChrome.ResizeCornerOutline(WindowDecorationsElementRole.ResizeNW, new Thickness(grip)), Assert.IsType<PolylineGeometry>(standIn.Grips.Grip(WindowDecorationsElementRole.ResizeNW).Clip).Points);
        standIn.Window.Close();
    }

    /// <summary>
    /// The band follows the room: maximized, Avalonia keeps neither frame nor room, and the grips are
    /// empty, with no margin and no clip left on them; restored, the band and the corners are there again.
    /// </summary>
    [AvaloniaFact]
    public void TheBand_FollowsTheRoomAsItGoesAndComesBack()
    {
        ShellHostStandIn standIn = new(Room);
        var grip = Room + ShellHostStandIn.Frame;
        standIn.Narrow();

        standIn.SetRoom(default);
        standIn.Narrow();

        Assert.All(ResizeGripLayerStandIn.Roles, role =>
        {
            Assert.Equal(default, standIn.Grips.Grip(role).Margin);
            Assert.Null(standIn.Grips.Grip(role).Clip);
            Assert.True(standIn.Area(role).Width == 0 || standIn.Area(role).Height == 0);
        });
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(2, 2));

        standIn.SetRoom(new Thickness(Room));
        standIn.Narrow();

        Assert.Equal(new Rect(grip - Band, grip - Band, Band + Reach, Band + Reach), standIn.Area(WindowDecorationsElementRole.ResizeNW));
        Assert.NotNull(standIn.Grips.Grip(WindowDecorationsElementRole.ResizeNW).Clip);
        standIn.Window.Close();
    }

    /// <summary>A room that changes is followed on each side by itself, by the edges and by the corners.</summary>
    [AvaloniaFact]
    public void TheBand_FollowsARoomThatChanges()
    {
        ShellHostStandIn standIn = new(Room);
        standIn.Narrow();
        var before = standIn.Grips.Grip(WindowDecorationsElementRole.ResizeSE).Clip;

        standIn.SetRoom(new Thickness(24, 40, 5, 16));
        standIn.Narrow();

        var size = standIn.Host.Bounds.Size;
        var top = standIn.Area(WindowDecorationsElementRole.ResizeN);
        var left = standIn.Area(WindowDecorationsElementRole.ResizeW);
        var right = standIn.Area(WindowDecorationsElementRole.ResizeE);
        var bottom = standIn.Area(WindowDecorationsElementRole.ResizeS);
        var corner = standIn.Area(WindowDecorationsElementRole.ResizeSE);
        var clip = Assert.IsType<PolylineGeometry>(standIn.Grips.Grip(WindowDecorationsElementRole.ResizeSE).Clip);

        Assert.Equal((32d, Band), (top.Y, top.Height));
        Assert.Equal((16d, Band), (left.X, left.Width));
        Assert.Equal((size.Width - 6, 6d), (right.X, right.Width));
        Assert.Equal((size.Height - 17, Band), (bottom.Y, bottom.Height));
        Assert.Equal(new Rect(size.Width - 6 - Reach, size.Height - 17 - Reach, 6 + Reach, Band + Reach), corner);
        Assert.NotSame(before, clip);
        Assert.Equal(ShellChrome.ResizeCornerOutline(WindowDecorationsElementRole.ResizeSE, new Thickness(9, 9, 6, 9)), clip.Points);
        standIn.Window.Close();
    }

    /// <summary>
    /// Only the grips are touched: not the window's place, not a decoration with another role, and not
    /// an element the application gave a grip's role inside the window.
    /// </summary>
    [AvaloniaFact]
    public void OnlyTheGripsAroundTheWindow_AreNarrowed()
    {
        ShellHostStandIn standIn = new(Room);
        Border titleBar = new() { Background = Brushes.Transparent };
        Border plain = new();
        Border ownGrip = new() { Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.TopLeftCorner) };
        WindowDecorationProperties.SetElementRole(titleBar, WindowDecorationsElementRole.TitleBar);
        WindowDecorationProperties.SetElementRole(ownGrip, WindowDecorationsElementRole.ResizeNW);
        standIn.Decorations.Children.Add(titleBar);
        standIn.Decorations.Children.Add(plain);
        standIn.Content.Child = ownGrip;
        var place = standIn.Content.Margin;
        standIn.Settle();

        standIn.Narrow();

        Assert.Equal(place, standIn.Content.Margin);
        Assert.All(new Control[] { titleBar, plain, ownGrip, standIn.Grips, standIn.Content }, control => Assert.Null(control.Clip));
        Assert.All(new Control[] { titleBar, plain, ownGrip, standIn.Grips }, control => Assert.Equal(default, control.Margin));
        standIn.Window.Close();
    }

    /// <summary>A host with nothing around the window, as where the system draws the frame, is left alone.</summary>
    [AvaloniaFact]
    public void WhereThereIsNoGrip_NothingChanges()
    {
        Border content = new();
        Panel host = new() { Children = { content } };

        ShellChrome.NarrowResizeGrips(host, content, new Thickness(1), new Thickness(Room));
        ShellChrome.NarrowResizeGrips(new Panel(), null, new Thickness(1), new Thickness(Room));

        Assert.Equal(default, content.Margin);
        Assert.Null(content.Clip);
    }

    /// <summary>
    /// A shell window on a platform that draws no frame of Avalonia's has no grip to narrow: following
    /// decorations there changes nothing around the window, and throws nothing.
    /// </summary>
    [AvaloniaFact]
    public void AShellWindowWithoutDrawnGrips_FollowsItsDecorationsAsBefore()
    {
        var window = ShellProbe.Shown(new ShellWindow());
        WindowDrawnDecorations decorations = new() { Theme = window.WindowDecorationsTheme };
        decorations.ApplyStyling();

        window.FollowDrawnDecorations(decorations);
        window.FollowDrawnDecorations(null);

        Assert.Equal(default, window.Margin);
        Assert.Null(window.Clip);
        window.Close();
    }

    /// <summary>Reads a list of points written as x and y in turn.</summary>
    /// <param name="coordinates">The coordinates.</param>
    /// <returns>The points.</returns>
    private static List<Point> PointsOf(params double[] coordinates)
    {
        List<Point> points = [];

        for (var i = 0; i + 1 < coordinates.Length; i += 2)
            points.Add(new Point(coordinates[i], coordinates[i + 1]));

        return points;
    }

    /// <summary>
    /// Tells whether a point is inside an outline, by counting the sides a line going right from the point
    /// crosses: the headless platform's own answer is not exact for an outline with an inside corner.
    /// </summary>
    /// <param name="outline">The corners of the outline, in turn.</param>
    /// <param name="point">The point, which is on none of the sides.</param>
    /// <returns><see langword="true"/> when the point is inside.</returns>
    private static bool Contains(IReadOnlyList<Point> outline, Point point)
    {
        var inside = false;

        for (int i = 0, j = outline.Count - 1; i < outline.Count; j = i++)
        {
            var (a, b) = (outline[i], outline[j]);
            var crosses = a.Y > point.Y != b.Y > point.Y && point.X < (b.X - a.X) * (point.Y - a.Y) / (b.Y - a.Y) + a.X;
            if (crosses) inside = !inside;
        }

        return inside;
    }
}
