using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>What the shell window's tests share: showing a window, reaching its parts, and acting on them.</summary>
internal static class ShellProbe
{
    /// <summary>The width every shell window under test is shown at.</summary>
    public const double Width = 900;

    /// <summary>The height every shell window under test is shown at.</summary>
    public const double Height = 600;

    /// <summary>Shows a shell window at a fixed size and lays it out.</summary>
    /// <typeparam name="T">The window's type.</typeparam>
    /// <param name="window">The window to show.</param>
    /// <returns>The same window.</returns>
    public static T Shown<T>(T window) where T : ShellWindow
    {
        window.Width = Width;
        window.Height = Height;
        window.Show();
        Settle(window);
        return window;
    }

    /// <summary>Lets the window react to a change, and lays it out.</summary>
    /// <param name="window">The window.</param>
    public static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    /// <summary>Gets a named element of the window's own template.</summary>
    /// <typeparam name="T">The element's type.</typeparam>
    /// <param name="window">The window.</param>
    /// <param name="name">The part's name.</param>
    /// <returns>The element.</returns>
    public static T Part<T>(ShellWindow window, string name) where T : Control => window.GetVisualDescendants()
        .OfType<T>()
        .Single(child => ReferenceEquals(child.TemplatedParent, window) && child.Name == name);

    /// <summary>Gets where an element is drawn, in the window's coordinates.</summary>
    /// <param name="window">The window.</param>
    /// <param name="control">The element.</param>
    /// <returns>The element's rectangle.</returns>
    public static Rect Area(ShellWindow window, Control control)
    {
        var origin = control.TranslatePoint(default, window);
        Assert.NotNull(origin);
        return new Rect(origin.Value, control.Bounds.Size);
    }

    /// <summary>Raises a click on one of the buttons of the window's own template.</summary>
    /// <param name="window">The window.</param>
    /// <param name="part">The button's part name.</param>
    public static void ClickButton(ShellWindow window, string part)
    {
        Part<Button>(window, part).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Settle(window);
    }

    /// <summary>Presses and releases the left button at the centre of an element, once or twice.</summary>
    /// <param name="window">The window.</param>
    /// <param name="target">The element to press on.</param>
    /// <param name="times">How many times: 2 is a double-click.</param>
    public static void Press(ShellWindow window, Control target, int times = 1)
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

    /// <summary>Writes a style's selector as text.</summary>
    /// <param name="style">The style.</param>
    /// <returns>The selector, or an empty string when the style has none.</returns>
    public static string SelectorOf(Style style) => style.Selector?.ToString() ?? string.Empty;

    /// <summary>
    /// Gets the one setter the window's decorations theme has for a property of the border Avalonia draws
    /// around a window, in the style that applies in a given state of the decorations.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <param name="state">The pseudo-class of the state.</param>
    /// <param name="property">The property that is set.</param>
    /// <returns>The setter.</returns>
    public static Setter DecorationSetter(ShellWindow window, string state, AvaloniaProperty property)
    {
        var theme = window.WindowDecorationsTheme;
        Assert.NotNull(theme);

        var style = Assert.Single(theme.Children.OfType<Style>(), candidate => SelectorOf(candidate).Contains(state, StringComparison.Ordinal));
        return Assert.Single(style.Setters.OfType<Setter>(), setter => ReferenceEquals(setter.Property, property));
    }
}
