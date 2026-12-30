using System;
using System.Collections.Generic;
using System.Linq;
using Enigma.Avalonia.Desktop.Controls.InfoBar;

namespace Enigma.Avalonia.Desktop.UnitTests;

/// <summary>A clock that stands still until a test advances it, for the countdowns of an info bar.</summary>
internal sealed class ManualClock
{
    /// <summary>The running countdowns, with the time they elapse at.</summary>
    private readonly List<Countdown> _countdowns = [];

    /// <summary>The time since the clock was created.</summary>
    private TimeSpan _now;

    /// <summary>Creates an info bar that follows this clock.</summary>
    /// <returns>The info bar.</returns>
    public InfoBar CreateInfoBar() => new() { StartCountdown = Start };

    /// <summary>Lets time pass. The countdowns that elapse meanwhile run their action, in order.</summary>
    /// <param name="period">The period.</param>
    public void Advance(TimeSpan period)
    {
        var end = _now + period;

        while (_countdowns.Where(countdown => countdown.Deadline <= end).MinBy(countdown => countdown.Deadline) is { } next)
        {
            _now = next.Deadline;
            next.Dispose();
            next.Elapsed();
        }

        _now = end;
    }

    /// <summary>Starts a countdown.</summary>
    /// <param name="elapsed">What to run when it elapses.</param>
    /// <param name="duration">Its duration.</param>
    /// <returns>The countdown, to dispose to cancel it.</returns>
    private Countdown Start(Action elapsed, TimeSpan duration)
    {
        Countdown countdown = new(_countdowns, elapsed, _now + duration);
        _countdowns.Add(countdown);
        return countdown;
    }

    /// <summary>A running countdown.</summary>
    /// <param name="running">The running countdowns, which it leaves when disposed.</param>
    /// <param name="elapsed">What to run when it elapses.</param>
    /// <param name="deadline">When it elapses.</param>
    private sealed class Countdown(List<Countdown> running, Action elapsed, TimeSpan deadline) : IDisposable
    {
        /// <summary>Gets what to run when it elapses.</summary>
        public Action Elapsed { get; } = elapsed;

        /// <summary>Gets when it elapses.</summary>
        public TimeSpan Deadline { get; } = deadline;

        /// <inheritdoc />
        public void Dispose() => running.Remove(this);
    }
}
