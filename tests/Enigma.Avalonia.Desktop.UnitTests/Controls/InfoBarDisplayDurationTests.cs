using System;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// Covers <see cref="InfoBar.DisplayDuration"/>: an info bar never closes on its own by default, closes
/// itself once a duration elapses, and a countdown never outlives the opening it belongs to.
/// </summary>
/// <remarks>
/// The info bars follow a clock the tests advance themselves, except for one that shows the real timer at
/// work.
/// </remarks>
public sealed class InfoBarDisplayDurationTests
{
    /// <summary>The duration most tests give the info bar.</summary>
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(5);

    /// <summary>The smallest step of time.</summary>
    private static readonly TimeSpan Tick = TimeSpan.FromTicks(1);

    /// <summary>The time the info bars follow.</summary>
    private readonly ManualClock _clock = new();

    [AvaloniaFact]
    public void DisplayDuration_DefaultsToNull()
    {
        Assert.Null(new InfoBar().DisplayDuration);
    }

    /// <summary>Without a duration the bar waits to be dismissed.</summary>
    [AvaloniaFact]
    public async Task WithoutADuration_TheInfoBarStaysOpen()
    {
        var bar = _clock.CreateInfoBar();

        Task pending = bar.ShowAsync();
        _clock.Advance(TimeSpan.FromDays(1));

        Assert.True(bar.IsOpen);
        Assert.False(pending.IsCompleted);

        bar.Close();
        await pending;
    }

    /// <summary>The one test in real time: the bar is closed by the timer it really uses.</summary>
    [AvaloniaFact]
    public async Task TheRealTimer_ClosesTheInfoBar()
    {
        InfoBar bar = new() { DisplayDuration = TimeSpan.FromMilliseconds(50) };

        Task pending = bar.ShowAsync();
        Assert.True(bar.IsOpen);

        await TaskAssert.CompletesAsync(pending);
        Assert.False(bar.IsOpen);
    }

    /// <summary>The bar closes when its duration has elapsed, not before, and reports it once.</summary>
    [AvaloniaFact]
    public void WithADuration_TheInfoBarClosesItselfAndCompletesShowAsync()
    {
        var bar = _clock.CreateInfoBar();
        bar.DisplayDuration = Duration;
        var closedCount = 0;
        bar.Closed += (_, _) => closedCount++;

        Task pending = bar.ShowAsync();
        _clock.Advance(Duration - Tick);
        Assert.True(bar.IsOpen);

        _clock.Advance(Tick);

        Assert.True(pending.IsCompletedSuccessfully);
        Assert.False(bar.IsOpen);
        Assert.Equal(1, closedCount);
    }

    /// <summary>Setting <see cref="InfoBar.IsOpen"/> directly starts the countdown too, not only <see cref="InfoBar.ShowAsync"/>.</summary>
    [AvaloniaFact]
    public void OpeningThroughIsOpen_StartsTheCountdown()
    {
        var bar = _clock.CreateInfoBar();
        bar.DisplayDuration = Duration;

        bar.IsOpen = true;
        _clock.Advance(Duration);

        Assert.False(bar.IsOpen);
    }

    /// <summary>
    /// The countdown of a bar dismissed early is cancelled: it must not close the message shown next, which
    /// would come to its own end later.
    /// </summary>
    [AvaloniaFact]
    public void ClosingEarly_CancelsTheCountdown()
    {
        var bar = _clock.CreateInfoBar();
        bar.DisplayDuration = Duration;
        var closedCount = 0;
        bar.Closed += (_, _) => closedCount++;
        bar.IsOpen = true;
        _clock.Advance(Duration / 2);

        bar.Close();
        bar.IsOpen = true;
        _clock.Advance(Duration - Tick);
        Assert.True(bar.IsOpen);
        Assert.Equal(1, closedCount);

        _clock.Advance(Tick);
        Assert.False(bar.IsOpen);
        Assert.Equal(2, closedCount);
    }

    /// <summary>A duration changed while the bar is open counts from the change.</summary>
    [AvaloniaFact]
    public void ChangingTheDurationWhileOpen_RestartsTheCountdownWithTheNewValue()
    {
        var bar = _clock.CreateInfoBar();
        bar.DisplayDuration = Duration;
        bar.IsOpen = true;
        _clock.Advance(Duration / 2);

        bar.DisplayDuration = Duration * 2;
        _clock.Advance((Duration * 2) - Tick);
        Assert.True(bar.IsOpen);

        bar.DisplayDuration = Tick;
        _clock.Advance(Tick);
        Assert.False(bar.IsOpen);
    }

    /// <summary>Taking the duration away while the bar is open leaves it open.</summary>
    [AvaloniaFact]
    public void ClearingTheDurationWhileOpen_StopsTheCountdown()
    {
        var bar = _clock.CreateInfoBar();
        bar.DisplayDuration = Duration;
        bar.IsOpen = true;

        bar.DisplayDuration = null;
        _clock.Advance(TimeSpan.FromDays(1));

        Assert.True(bar.IsOpen);
    }

    /// <summary>
    /// A second <see cref="InfoBar.ShowAsync"/> on an open bar restarts the countdown, so the new message
    /// gets its whole duration rather than whatever was left of the previous one's.
    /// </summary>
    [AvaloniaFact]
    public void ShowAsyncOnAnOpenInfoBar_RestartsTheCountdown()
    {
        var bar = _clock.CreateInfoBar();
        bar.DisplayDuration = Duration;
        Task first = bar.ShowAsync();
        _clock.Advance(Duration - Tick);

        Task second = bar.ShowAsync();
        _clock.Advance(Duration - Tick);
        Assert.True(bar.IsOpen);

        _clock.Advance(Tick);
        Assert.False(bar.IsOpen);
        Assert.True(first.IsCompletedSuccessfully);
        Assert.True(second.IsCompletedSuccessfully);
    }

    /// <summary>Only <see langword="null"/> and strictly positive values up to the timer's ceiling are accepted.</summary>
    /// <param name="milliseconds">The candidate duration, in milliseconds.</param>
    [AvaloniaTheory]
    [InlineData(1d)]
    [InlineData(5000d)]
    [InlineData(2147483647d)]
    public void DisplayDuration_AcceptsPositiveValuesUpToInt32MaxValueMilliseconds(double milliseconds)
    {
        var duration = TimeSpan.FromMilliseconds(milliseconds);

        InfoBar bar = new() { DisplayDuration = duration };

        Assert.Equal(duration, bar.DisplayDuration);
    }

    [AvaloniaFact]
    public void DisplayDuration_AcceptsNull()
    {
        InfoBar bar = new() { DisplayDuration = Duration };

        bar.DisplayDuration = null;

        Assert.Null(bar.DisplayDuration);
    }

    /// <summary>An invalid duration is refused where it is set, not later when a countdown would start.</summary>
    /// <param name="milliseconds">The candidate duration, in milliseconds.</param>
    [AvaloniaTheory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(2147483648d)]
    public void DisplayDuration_RejectsZeroNegativeAndOverlongValues(double milliseconds)
    {
        InfoBar bar = new();

        Assert.ThrowsAny<ArgumentException>(() => bar.DisplayDuration = TimeSpan.FromMilliseconds(milliseconds));
        Assert.Null(bar.DisplayDuration);
    }
}
