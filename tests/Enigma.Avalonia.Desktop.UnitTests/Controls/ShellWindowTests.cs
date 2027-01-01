using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The shell window draws its own title bar: the title, an icon, two slots for the application, and the
/// three window buttons. Everything below is the application's content.
/// </summary>
public sealed class ShellWindowTests
{
    /// <summary>Shows a shell window at a fixed size and lays it out.</summary>
    /// <param name="window">The window to show.</param>
    /// <returns>The same window.</returns>
    private static ShellWindow Shown(ShellWindow window)
    {
        window.Width = 900;
        window.Height = 600;
        window.Show();
        Settle(window);
        return window;
    }

    /// <summary>Lets the window react to a change, and lays it out.</summary>
    /// <param name="window">The window.</param>
    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    /// <summary>Gets a named element of the window's own template.</summary>
    /// <typeparam name="T">The element's type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="name">The part's name.</param>
    /// <returns>The element.</returns>
    private static T Part<T>(ShellWindow window, string name) where T : Control => window.GetVisualDescendants()
        .OfType<T>()
        .Single(child => ReferenceEquals(child.TemplatedParent, window) && child.Name == name);

    /// <summary>Raises a click on one of the window buttons.</summary>
    /// <param name="window">The window.</param>
    /// <param name="part">The button's part name.</param>
    private static void ClickButton(ShellWindow window, string part)
    {
        Part<Button>(window, part).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Settle(window);
    }

    /// <summary>Presses and releases the left button at the centre of an element, once or twice.</summary>
    /// <param name="window">The window.</param>
    /// <param name="target">The element to press on.</param>
    /// <param name="times">How many times: 2 is a double-click.</param>
    private static void Press(ShellWindow window, Control target, int times = 1)
    {
        var point = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window);
        Assert.NotNull(point);

        for (var i = 0; i < times; i++)
        {
            window.MouseDown(point.Value, MouseButton.Left);
            window.MouseUp(point.Value, MouseButton.Left);
        }

        Settle(window);
    }

    /// <summary>The theme asks for a border and no system title bar, whatever the platform.</summary>
    [AvaloniaFact]
    public void TheWindow_AsksThePlatformForABorderAndNoTitleBar()
    {
        var window = Shown(new ShellWindow { Title = "Shell" });

        Assert.Equal(WindowDecorations.BorderOnly, window.WindowDecorations);
        Assert.True(window.ExtendClientAreaToDecorationsHint);
        window.Close();
    }

    /// <summary>The two settings are the theme's: an application that sets its own keeps it.</summary>
    [AvaloniaFact]
    public void DecorationsTheApplicationChose_AreKept()
    {
        var window = Shown(new ShellWindow { WindowDecorations = WindowDecorations.None });

        Assert.Equal(WindowDecorations.None, window.WindowDecorations);
        window.Close();
    }

    /// <summary>
    /// Where Avalonia draws the window's border itself, it is themed from the platform theme's own
    /// decorations, with one change: the border's colour.
    /// </summary>
    [AvaloniaFact]
    public void TheBorderAvaloniaDraws_IsThemedFromThePlatformThemes()
    {
        var window = Shown(new ShellWindow());

        var theme = window.WindowDecorationsTheme;

        Assert.NotNull(theme);
        Assert.Equal(typeof(WindowDrawnDecorations), theme.TargetType);
        Assert.True(window.TryFindResource(typeof(WindowDrawnDecorations), out var platformTheme));
        Assert.Same(platformTheme, theme.BasedOn);
        var style = Assert.IsType<Style>(Assert.Single(theme.Children));
        var setter = Assert.IsType<Setter>(Assert.Single(style.Setters));
        Assert.Same(Border.BorderBrushProperty, setter.Property);
        window.Close();
    }

    /// <summary>A decorations theme the application gave the window is its own: the shell does not replace it.</summary>
    [AvaloniaFact]
    public void ADecorationsThemeTheApplicationSet_IsKept()
    {
        ControlTheme own = new(typeof(WindowDrawnDecorations));
        var window = Shown(new ShellWindow { WindowDecorationsTheme = own });

        Assert.Same(own, window.WindowDecorationsTheme);
        window.Close();
    }

    /// <summary>A window derived by an application is themed as a shell window.</summary>
    [AvaloniaFact]
    public void AWindowDerivedFromTheShell_GetsTheShellTheme()
    {
        var window = Shown(new DerivedShellWindow { Title = "Derived" });

        Assert.Equal("Derived", Part<TextBlock>(window, "PART_Title").Text);
        window.Close();
    }

    /// <summary>The theme keeps what the platform theme gives every window: the font of the pages.</summary>
    [AvaloniaFact]
    public void TheWindow_HasTheFontOfAPlainWindow()
    {
        Window plain = new();
        plain.Show();
        var window = Shown(new ShellWindow());

        Assert.Equal(plain.FontFamily, window.FontFamily);
        Assert.Equal(plain.FontSize, window.FontSize);
        plain.Close();
        window.Close();
    }

    /// <summary>With a title and content only: the title is written, and the content is below the title bar.</summary>
    [AvaloniaFact]
    public void AWindowWithATitleAndContent_ShowsBoth()
    {
        TextBlock content = new() { Text = "Page" };
        var window = Shown(new ShellWindow { Title = "Shell", Content = content });

        var titleBar = Part<Border>(window, "PART_TitleBar");
        var title = Part<TextBlock>(window, "PART_Title");

        Assert.Equal("Shell", title.Text);
        Assert.True(title.IsVisible);
        Assert.Equal(40d, titleBar.Bounds.Height);
        Assert.Equal(900d, titleBar.Bounds.Width);
        var top = content.TranslatePoint(default, window);
        Assert.NotNull(top);
        Assert.True(top.Value.Y >= titleBar.Bounds.Bottom);
        window.Close();
    }

    /// <summary>The title follows <see cref="Window.Title"/>, and is not written when the application says so.</summary>
    [AvaloniaFact]
    public void TheTitle_FollowsTheWindow_AndCanBeHidden()
    {
        var window = Shown(new ShellWindow { Title = "Shell" });
        var title = Part<TextBlock>(window, "PART_Title");

        window.Title = "Renamed";
        Assert.Equal("Renamed", title.Text);

        window.IsTitleVisible = false;
        Settle(window);
        Assert.False(title.IsVisible);
        window.Close();
    }

    /// <summary>The title bar is as high as the application asks.</summary>
    [AvaloniaFact]
    public void TheTitleBar_HasTheHeightTheApplicationSets()
    {
        var window = Shown(new ShellWindow { TitleBarHeight = 56 });

        Assert.Equal(56d, Part<Border>(window, "PART_TitleBar").Bounds.Height);
        window.Close();
    }

    /// <summary>The icon and the two slots are drawn in this order: icon, title, leading items, trailing items, buttons.</summary>
    [AvaloniaFact]
    public void TheIconAndTheTwoSlots_AreDrawnInOrder()
    {
        TextBlock icon = new() { Text = "◆" };
        TextBlock leading = new() { Text = "Leading", HorizontalAlignment = HorizontalAlignment.Left };
        TextBlock trailing = new() { Text = "Trailing" };
        var window = Shown(new ShellWindow
        {
            Title = "Shell",
            TitleBarIcon = icon,
            TitleBarLeadingContent = leading,
            TitleBarTrailingContent = trailing,
        });

        double Left(Control control) => control.TranslatePoint(default, window)!.Value.X;

        Assert.True(Left(icon) < Left(Part<TextBlock>(window, "PART_Title")));
        Assert.True(Left(Part<TextBlock>(window, "PART_Title")) < Left(leading));
        Assert.True(Left(leading) < Left(trailing));
        Assert.True(Left(trailing) < Left(Part<Button>(window, "PART_MinimizeButton")));
        Assert.True(Left(Part<Button>(window, "PART_MinimizeButton")) < Left(Part<Button>(window, "PART_MaximizeButton")));
        Assert.True(Left(Part<Button>(window, "PART_MaximizeButton")) < Left(Part<Button>(window, "PART_CloseButton")));
        window.Close();
    }

    /// <summary>An icon or a slot the application leaves empty takes no room.</summary>
    /// <param name="part">The presenter's part name.</param>
    [AvaloniaTheory]
    [InlineData("PART_TitleBarIcon")]
    [InlineData("PART_TitleBarLeadingContent")]
    [InlineData("PART_TitleBarTrailingContent")]
    public void AnEmptySlot_TakesNoRoom(string part)
    {
        var window = Shown(new ShellWindow { Title = "Shell" });

        var presenter = Part<ContentPresenter>(window, part);

        Assert.False(presenter.IsVisible);
        Assert.Equal(default, presenter.Bounds.Size);
        window.Close();
    }

    /// <summary>What sits in a slot sees the window's data context, as the content does.</summary>
    [AvaloniaFact]
    public void ASlot_InheritsTheWindowsDataContext()
    {
        TextBlock leading = new();
        var window = Shown(new ShellWindow { DataContext = "context", TitleBarLeadingContent = leading });

        Assert.Equal("context", leading.DataContext);
        window.Close();
    }

    /// <summary>The minimize button minimizes.</summary>
    [AvaloniaFact]
    public void TheMinimizeButton_MinimizesTheWindow()
    {
        var window = Shown(new ShellWindow());

        ClickButton(window, "PART_MinimizeButton");

        Assert.Equal(WindowState.Minimized, window.WindowState);
        window.Close();
    }

    /// <summary>The maximize button maximizes, then restores; the window says which through <c>:maximized</c>.</summary>
    [AvaloniaFact]
    public void TheMaximizeButton_MaximizesThenRestores()
    {
        var window = Shown(new ShellWindow());
        var button = Part<Button>(window, "PART_MaximizeButton");
        var maximize = button.GetVisualDescendants().OfType<Path>().Single(path => path.Classes.Contains("maximize"));
        var restore = button.GetVisualDescendants().OfType<Path>().Single(path => path.Classes.Contains("restore"));
        Assert.True(maximize.IsVisible);
        Assert.False(restore.IsVisible);

        ClickButton(window, "PART_MaximizeButton");

        Assert.Equal(WindowState.Maximized, window.WindowState);
        Assert.Contains(":maximized", window.Classes);
        Assert.False(maximize.IsVisible);
        Assert.True(restore.IsVisible);
        Assert.Equal("Restore", AutomationProperties.GetName(button));

        ClickButton(window, "PART_MaximizeButton");

        Assert.Equal(WindowState.Normal, window.WindowState);
        Assert.DoesNotContain(":maximized", window.Classes);
        Assert.True(maximize.IsVisible);
        Assert.False(restore.IsVisible);
        Assert.Equal("Maximize", AutomationProperties.GetName(button));
        window.Close();
    }

    /// <summary>A window shown maximized starts with the restore glyph.</summary>
    [AvaloniaFact]
    public void AWindowShownMaximized_IsMarkedMaximizedFromTheStart()
    {
        var window = Shown(new ShellWindow { WindowState = WindowState.Maximized });

        Assert.Contains(":maximized", window.Classes);
        window.Close();
    }

    /// <summary>The close button closes the window, and a handler can still refuse.</summary>
    [AvaloniaFact]
    public void TheCloseButton_ClosesTheWindow_UnlessTheApplicationRefuses()
    {
        var window = Shown(new ShellWindow());
        var refuse = true;
        var closed = false;
        window.Closing += (_, e) => e.Cancel = refuse;
        window.Closed += (_, _) => closed = true;

        ClickButton(window, "PART_CloseButton");
        Assert.False(closed);
        Assert.True(window.IsVisible);

        refuse = false;
        ClickButton(window, "PART_CloseButton");
        Assert.True(closed);
    }

    /// <summary>A window that cannot be minimized, or maximized, does not offer the button.</summary>
    [AvaloniaFact]
    public void AButtonTheWindowCannotHonour_IsNotShown()
    {
        var window = Shown(new ShellWindow { CanMinimize = false, CanMaximize = false });

        Assert.False(Part<Button>(window, "PART_MinimizeButton").IsVisible);
        Assert.False(Part<Button>(window, "PART_MaximizeButton").IsVisible);
        Assert.True(Part<Button>(window, "PART_CloseButton").IsVisible);

        window.CanMinimize = true;
        window.CanMaximize = true;
        Settle(window);

        Assert.True(Part<Button>(window, "PART_MinimizeButton").IsVisible);
        Assert.True(Part<Button>(window, "PART_MaximizeButton").IsVisible);
        window.Close();
    }

    /// <summary>A window that cannot be resized cannot be maximized either, and shows no maximize button.</summary>
    [AvaloniaFact]
    public void AWindowThatCannotBeResized_HasNoMaximizeButton()
    {
        var window = Shown(new ShellWindow { CanResize = false });

        Assert.False(Part<Button>(window, "PART_MaximizeButton").IsVisible);
        window.Close();
    }

    /// <summary>The three buttons tell the platform what they are, and assistive technology their name.</summary>
    /// <param name="part">The button's part name.</param>
    /// <param name="role">The role the platform is told.</param>
    /// <param name="name">The name assistive technology reads.</param>
    [AvaloniaTheory]
    [InlineData("PART_MinimizeButton", WindowDecorationsElementRole.MinimizeButton, "Minimize")]
    [InlineData("PART_MaximizeButton", WindowDecorationsElementRole.MaximizeButton, "Maximize")]
    [InlineData("PART_CloseButton", WindowDecorationsElementRole.CloseButton, "Close")]
    public void EachWindowButton_HasItsRoleAndItsName(string part, WindowDecorationsElementRole role, string name)
    {
        var window = Shown(new ShellWindow());
        var button = Part<Button>(window, part);

        Assert.Equal(role, WindowDecorationProperties.GetElementRole(button));
        Assert.Equal(name, AutomationProperties.GetName(button));
        Assert.False(button.Focusable);
        window.Close();
    }

    /// <summary>The title bar itself has no platform role: the window handles the drag and the double-click.</summary>
    [AvaloniaFact]
    public void TheTitleBar_HasNoPlatformRole()
    {
        var window = Shown(new ShellWindow());

        Assert.Equal(WindowDecorationsElementRole.None, WindowDecorationProperties.GetElementRole(Part<Border>(window, "PART_TitleBar")));
        window.Close();
    }

    /// <summary>A double-click on the title bar maximizes, and another restores.</summary>
    [AvaloniaFact]
    public void ADoubleClickOnTheTitleBar_MaximizesThenRestores()
    {
        var window = Shown(new ShellWindow { Title = "Shell" });
        var title = Part<TextBlock>(window, "PART_Title");

        Press(window, title, times: 2);
        Assert.Equal(WindowState.Maximized, window.WindowState);

        Press(window, title, times: 2);
        Assert.Equal(WindowState.Normal, window.WindowState);
        window.Close();
    }

    /// <summary>A single press starts a move and changes nothing else.</summary>
    [AvaloniaFact]
    public void ASinglePressOnTheTitleBar_LeavesTheStateAlone()
    {
        var window = Shown(new ShellWindow { Title = "Shell" });

        Press(window, Part<TextBlock>(window, "PART_Title"));

        Assert.Equal(WindowState.Normal, window.WindowState);
        window.Close();
    }

    /// <summary>A double-click does not maximize a window that cannot be.</summary>
    [AvaloniaFact]
    public void ADoubleClickOnTheTitleBar_DoesNothingWhenTheWindowCannotBeMaximized()
    {
        var window = Shown(new ShellWindow { Title = "Shell", CanMaximize = false });

        Press(window, Part<TextBlock>(window, "PART_Title"), times: 2);

        Assert.Equal(WindowState.Normal, window.WindowState);
        window.Close();
    }

    /// <summary>A control in a slot that handles the press keeps it: double-clicking a button does not maximize.</summary>
    [AvaloniaFact]
    public void AControlInASlot_KeepsItsOwnPresses()
    {
        var clicks = 0;
        Button button = new() { Content = "Search" };
        button.Click += (_, _) => clicks++;
        var window = Shown(new ShellWindow { TitleBarLeadingContent = button });

        Press(window, button, times: 2);

        Assert.Equal(2, clicks);
        Assert.Equal(WindowState.Normal, window.WindowState);
        window.Close();
    }

    /// <summary>
    /// Applying another template moves the handlers to the new parts: the old buttons do nothing any more, and
    /// the new ones act once.
    /// </summary>
    [AvaloniaFact]
    public void ApplyingATemplateAgain_MovesTheHandlersToTheNewParts()
    {
        var window = Shown(new ShellWindow());
        var oldMaximize = Part<Button>(window, "PART_MaximizeButton");
        var oldClose = Part<Button>(window, "PART_CloseButton");
        var closing = 0;
        window.Closing += (_, _) => closing++;

        window.Template = new FuncControlTemplate<ShellWindow>((_, scope) => new StackPanel
        {
            Children =
            {
                new Border { Name = "PART_TitleBar" }.RegisterInNameScope(scope),
                new Button { Name = "PART_MinimizeButton" }.RegisterInNameScope(scope),
                new Button { Name = "PART_MaximizeButton" }.RegisterInNameScope(scope),
                new Button { Name = "PART_CloseButton" }.RegisterInNameScope(scope),
            },
        });
        Settle(window);

        oldMaximize.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        oldClose.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(WindowState.Normal, window.WindowState);
        Assert.Equal(0, closing);

        ClickButton(window, "PART_MaximizeButton");
        Assert.Equal(WindowState.Maximized, window.WindowState);

        ClickButton(window, "PART_CloseButton");
        Assert.Equal(1, closing);
    }

    /// <summary>A window an application derives from the shell, as it would for its main window.</summary>
    private sealed class DerivedShellWindow : ShellWindow;
}
