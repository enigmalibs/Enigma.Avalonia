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
/// next to it, and not the whole room Avalonia keeps for the shadow.
/// </summary>
/// <remarks>
/// The headless platform has Avalonia draw no frame, and so no grips. These tests narrow the grips of a
/// stand-in laid out as Avalonia's are; the grips of a real window are recorded in the shell guide.
/// </remarks>
public sealed class ShellResizeGripTests
{
    /// <summary>The room of the shadow, as the shell's theme sets it.</summary>
    private const double Room = ShellChrome.DrawnShadowRoom;

    /// <summary>The depth of the band the window is resized from: the frame, and the band outside it.</summary>
    private const double Band = ShellHostStandIn.Frame + ShellChrome.DrawnResizeBand;

    /// <summary>The band is 8 px, a fifth of the room the shadow is given.</summary>
    [Fact]
    public void TheBand_IsNarrowerThanTheShadowsRoom()
    {
        Assert.Equal(8d, ShellChrome.DrawnResizeBand);
        Assert.True(ShellChrome.DrawnResizeBand < ShellChrome.DrawnShadowRoom);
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
    /// A grip gives up the idle part of the room on the sides it touches the outer edge by: one for an
    /// edge, two for a corner.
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
    [InlineData(WindowDecorationsElementRole.ResizeNW, 1, 2, 0, 0)]
    [InlineData(WindowDecorationsElementRole.ResizeNE, 0, 2, 3, 0)]
    [InlineData(WindowDecorationsElementRole.ResizeSW, 1, 0, 0, 4)]
    [InlineData(WindowDecorationsElementRole.ResizeSE, 0, 0, 3, 4)]
    public void AGripsMargin_IsTheIdleRoomOfItsOuterSides(WindowDecorationsElementRole role, double left, double top, double right, double bottom)
    {
        var margin = ShellChrome.ResizeGripMargin(role, new Thickness(1, 2, 3, 4));

        Assert.Equal(new Thickness(left, top, right, bottom), margin);
    }

    /// <summary>An element that is no grip gets no margin: a title bar, a button, an item of the application's.</summary>
    /// <param name="role">A role that is not a grip's.</param>
    [Theory]
    [InlineData(WindowDecorationsElementRole.None)]
    [InlineData(WindowDecorationsElementRole.TitleBar)]
    [InlineData(WindowDecorationsElementRole.User)]
    [InlineData(WindowDecorationsElementRole.DecorationsElement)]
    [InlineData(WindowDecorationsElementRole.CloseButton)]
    public void AnElementThatIsNoGrip_GetsNoMargin(WindowDecorationsElementRole role)
    {
        Assert.Equal(default, ShellChrome.ResizeGripMargin(role, new Thickness(32)));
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
    /// Narrowed, every grip ends 8 px outside the border and still reaches the edge of the content: the
    /// edges keep their length, and the corners are the squares between them.
    /// </summary>
    [AvaloniaFact]
    public void Narrowed_EveryGripIsTheBorderAndTheBandNextToIt()
    {
        ShellHostStandIn standIn = new(Room);
        var size = standIn.Host.Bounds.Size;
        var grip = Room + ShellHostStandIn.Frame;
        var near = grip - Band;
        var along = size.Width - 2 * grip;
        var down = size.Height - 2 * grip;

        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        Assert.Equal(new Rect(grip, near, along, Band), standIn.Area(WindowDecorationsElementRole.ResizeN));
        Assert.Equal(new Rect(grip, size.Height - grip, along, Band), standIn.Area(WindowDecorationsElementRole.ResizeS));
        Assert.Equal(new Rect(near, grip, Band, down), standIn.Area(WindowDecorationsElementRole.ResizeW));
        Assert.Equal(new Rect(size.Width - grip, grip, Band, down), standIn.Area(WindowDecorationsElementRole.ResizeE));
        Assert.Equal(new Rect(near, near, Band, Band), standIn.Area(WindowDecorationsElementRole.ResizeNW));
        Assert.Equal(new Rect(size.Width - grip, near, Band, Band), standIn.Area(WindowDecorationsElementRole.ResizeNE));
        Assert.Equal(new Rect(near, size.Height - grip, Band, Band), standIn.Area(WindowDecorationsElementRole.ResizeSW));
        Assert.Equal(new Rect(size.Width - grip, size.Height - grip, Band, Band), standIn.Area(WindowDecorationsElementRole.ResizeSE));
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

        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, 2));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, beyond));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, size.Height - beyond));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(beyond, centreY));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(size.Width - beyond, centreY));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(beyond, beyond));

        Assert.Equal(WindowDecorationsElementRole.ResizeN, standIn.RoleAt(centreX, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeN, standIn.RoleAt(centreX, onBorder));
        Assert.Equal(WindowDecorationsElementRole.ResizeS, standIn.RoleAt(centreX, size.Height - inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeW, standIn.RoleAt(inBand, centreY));
        Assert.Equal(WindowDecorationsElementRole.ResizeE, standIn.RoleAt(size.Width - inBand, centreY));
        Assert.Equal(WindowDecorationsElementRole.ResizeNW, standIn.RoleAt(inBand, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeNE, standIn.RoleAt(size.Width - inBand, inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeSW, standIn.RoleAt(inBand, size.Height - inBand));
        Assert.Equal(WindowDecorationsElementRole.ResizeSE, standIn.RoleAt(size.Width - inBand, size.Height - inBand));

        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(grip + 1, grip + 1));
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(centreX, centreY));
        standIn.Window.Close();
    }

    /// <summary>
    /// A room no wider than the band is left as Avalonia lays it out: the band is never wider than the
    /// room it is in. The platform theme's own room is 8 px.
    /// </summary>
    /// <param name="room">The room of the shadow.</param>
    [AvaloniaTheory]
    [InlineData(8)]
    [InlineData(3)]
    public void ARoomNoWiderThanTheBand_IsLeftWhole(double room)
    {
        ShellHostStandIn standIn = new(room);
        var size = standIn.Host.Bounds.Size;
        var grip = room + ShellHostStandIn.Frame;

        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        Assert.All(ResizeGripLayerStandIn.Roles, role => Assert.Equal(default, standIn.Grips.Grip(role).Margin));
        Assert.Equal(new Rect(grip, 0, size.Width - 2 * grip, grip), standIn.Area(WindowDecorationsElementRole.ResizeN));
        Assert.Equal(new Rect(0, 0, grip, grip), standIn.Area(WindowDecorationsElementRole.ResizeNW));
        standIn.Window.Close();
    }

    /// <summary>
    /// The band follows the room: maximized, Avalonia keeps neither frame nor room, and the grips are
    /// empty, with no margin left on them; restored, the band is there again.
    /// </summary>
    [AvaloniaFact]
    public void TheBand_FollowsTheRoomAsItGoesAndComesBack()
    {
        ShellHostStandIn standIn = new(Room);
        var grip = Room + ShellHostStandIn.Frame;
        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        standIn.SetRoom(default);
        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        Assert.All(ResizeGripLayerStandIn.Roles, role =>
        {
            Assert.Equal(default, standIn.Grips.Grip(role).Margin);
            Assert.True(standIn.Area(role).Width == 0 || standIn.Area(role).Height == 0);
        });
        Assert.Equal(WindowDecorationsElementRole.None, standIn.RoleAt(2, 2));

        standIn.SetRoom(new Thickness(Room));
        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        Assert.Equal(new Rect(grip - Band, grip - Band, Band, Band), standIn.Area(WindowDecorationsElementRole.ResizeNW));
        standIn.Window.Close();
    }

    /// <summary>A room that changes is followed on each side by itself.</summary>
    [AvaloniaFact]
    public void TheBand_FollowsARoomThatChanges()
    {
        ShellHostStandIn standIn = new(Room);
        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        standIn.SetRoom(new Thickness(24, 40, 8, 16));
        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        var size = standIn.Host.Bounds.Size;
        var top = standIn.Area(WindowDecorationsElementRole.ResizeN);
        var left = standIn.Area(WindowDecorationsElementRole.ResizeW);
        var right = standIn.Area(WindowDecorationsElementRole.ResizeE);
        var bottom = standIn.Area(WindowDecorationsElementRole.ResizeS);

        Assert.Equal((32d, Band), (top.Y, top.Height));
        Assert.Equal((16d, Band), (left.X, left.Width));
        Assert.Equal((size.Width - 9, Band), (right.X, right.Width));
        Assert.Equal((size.Height - 17, Band), (bottom.Y, bottom.Height));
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
        Border ownGrip = new() { Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.TopSide) };
        WindowDecorationProperties.SetElementRole(titleBar, WindowDecorationsElementRole.TitleBar);
        WindowDecorationProperties.SetElementRole(ownGrip, WindowDecorationsElementRole.ResizeN);
        standIn.Decorations.Children.Add(titleBar);
        standIn.Decorations.Children.Add(plain);
        standIn.Content.Child = ownGrip;
        var place = standIn.Content.Margin;
        standIn.Settle();

        ShellChrome.NarrowResizeGrips(standIn.Host, standIn.Content, standIn.Shadow);
        standIn.Settle();

        Assert.Equal(place, standIn.Content.Margin);
        Assert.Equal(default, titleBar.Margin);
        Assert.Equal(default, plain.Margin);
        Assert.Equal(default, ownGrip.Margin);
        Assert.Equal(default, standIn.Grips.Margin);
        standIn.Window.Close();
    }

    /// <summary>A host with nothing around the window, as where the system draws the frame, is left alone.</summary>
    [AvaloniaFact]
    public void WhereThereIsNoGrip_NothingChanges()
    {
        Border content = new();
        Panel host = new() { Children = { content } };

        ShellChrome.NarrowResizeGrips(host, content, new Thickness(Room));
        ShellChrome.NarrowResizeGrips(new Panel(), null, new Thickness(Room));

        Assert.Equal(default, content.Margin);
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
        window.Close();
    }
}
