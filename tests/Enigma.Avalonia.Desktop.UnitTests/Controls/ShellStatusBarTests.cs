using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>The status bar is a thin bar with items at its two ends.</summary>
public sealed class ShellStatusBarTests
{
    /// <summary>Gets where an element is drawn, in the bar's coordinates.</summary>
    /// <param name="bar">The status bar.</param>
    /// <param name="control">The element.</param>
    /// <returns>The element's rectangle.</returns>
    private static Rect Area(ShellStatusBar bar, Control control)
    {
        var origin = control.TranslatePoint(default, bar);
        Assert.NotNull(origin);
        return new Rect(origin.Value, control.Bounds.Size);
    }

    /// <summary>Left items are at the left end and right items at the right end, each group in order.</summary>
    [AvaloniaFact]
    public void TheItems_AreAtTheTwoEndsOfTheBar_InOrder()
    {
        TextBlock ready = new() { Text = "Ready" };
        TextBlock selection = new() { Text = "3 selected" };
        TextBlock encoding = new() { Text = "UTF-8" };
        TextBlock version = new() { Text = "v1" };
        ShellStatusBar bar = new() { LeftItems = { ready, selection }, RightItems = { encoding, version } };
        var window = ControlCatalog.Realise(bar);

        Assert.Equal(26d, bar.Bounds.Height);
        Assert.Equal(12d, Area(bar, ready).Left);
        Assert.True(Area(bar, ready).Right < Area(bar, selection).Left);
        Assert.True(Area(bar, selection).Right < Area(bar, encoding).Left);
        Assert.True(Area(bar, encoding).Right < Area(bar, version).Left);
        Assert.Equal(bar.Bounds.Width - 12, Area(bar, version).Right);
        window.Close();
    }

    /// <summary>Text in the bar is small and in the bar's own tone, unless the item says otherwise.</summary>
    [AvaloniaFact]
    public void AnItem_TakesTheBarsTextStyle_UnlessItHasItsOwn()
    {
        TextBlock plain = new() { Text = "Ready" };
        TextBlock loud = new() { Text = "Offline", Foreground = Brushes.Red, FontSize = 16 };
        ShellStatusBar bar = new() { LeftItems = { plain, loud } };
        var window = ControlCatalog.Realise(bar);

        Assert.Equal(12d, plain.FontSize);
        Assert.Same(bar.Foreground, plain.Foreground);
        Assert.Same(Brushes.Red, loud.Foreground);
        Assert.Equal(16d, loud.FontSize);
        window.Close();
    }

    /// <summary>An item added while the bar is shown appears, and one removed goes.</summary>
    [AvaloniaFact]
    public void TheItems_CanChangeWhileTheBarIsShown()
    {
        TextBlock ready = new() { Text = "Ready" };
        ShellStatusBar bar = new() { LeftItems = { ready } };
        var window = ControlCatalog.Realise(bar);

        TextBlock late = new() { Text = "Late" };
        bar.RightItems.Add(late);
        bar.LeftItems.Remove(ready);
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        Assert.Contains(late, bar.GetVisualDescendants());
        Assert.DoesNotContain(ready, bar.GetVisualDescendants());
        window.Close();
    }

    /// <summary>A long message on the left is cut short: it never runs under the items on the right.</summary>
    [AvaloniaFact]
    public void ALongLeftItem_DoesNotRunUnderTheRightItems()
    {
        TextBlock message = new() { Text = string.Concat(Enumerable.Repeat("A very long status message. ", 40)) };
        TextBlock encoding = new() { Text = "UTF-8" };
        ShellStatusBar bar = new() { LeftItems = { message }, RightItems = { encoding } };
        var window = ControlCatalog.Realise(bar);

        var left = bar.GetVisualDescendants().OfType<ItemsControl>().Single(items => items.Name == "PART_LeftItems");

        Assert.True(left.ClipToBounds);
        Assert.True(Area(bar, left).Right <= Area(bar, encoding).Left);
        window.Close();
    }

    /// <summary>What sits in the bar sees the bar's data context.</summary>
    [AvaloniaFact]
    public void AnItem_InheritsTheBarsDataContext()
    {
        TextBlock left = new();
        TextBlock right = new();
        ShellStatusBar bar = new() { DataContext = "context", LeftItems = { left }, RightItems = { right } };
        var window = ControlCatalog.Realise(bar);

        Assert.Equal("context", left.DataContext);
        Assert.Equal("context", right.DataContext);
        window.Close();
    }
}
