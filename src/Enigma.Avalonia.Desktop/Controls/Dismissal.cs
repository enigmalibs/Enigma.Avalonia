using System;
using System.Threading.Tasks;
using Avalonia.Threading;

namespace Enigma.Avalonia.Desktop.Controls;

/// <summary>
/// Reports each closing of a surface once, whatever closed it: the surface's own method, or somebody who set its
/// <c>IsOpen</c>.
/// </summary>
/// <typeparam name="T">What the surface reports when it closes.</typeparam>
/// <param name="raiseClosed">Raises the surface's <c>Closed</c> event.</param>
internal sealed class Dismissal<T>(Action<T> raiseClosed)
{
    /// <summary>What <see cref="Task"/> gives out, or <see langword="null"/> when nobody awaits the surface.</summary>
    private TaskCompletionSource<T>? _pending;

    /// <summary>
    /// Gets a value indicating whether <see cref="Close"/> is the one closing the surface, and reports it.
    /// </summary>
    public bool IsClosing { get; private set; }

    /// <summary>Gets the task that completes when the surface closes next.</summary>
    public Task<T> Task => (_pending ??= new TaskCompletionSource<T>()).Task;

    /// <summary>Closes the surface and reports it before returning.</summary>
    /// <param name="result">What to report.</param>
    /// <param name="close">Closes the surface.</param>
    public void Close(T result, Action close)
    {
        IsClosing = true;
        try
        {
            close();
        }
        finally
        {
            IsClosing = false;
        }

        Report(result, TakePending());
    }

    /// <summary>
    /// Reports a closing that came from <c>IsOpen</c>. Later, not now: code that awaits the surface may open it
    /// again, and the property must not change again while its change is still being delivered.
    /// </summary>
    /// <param name="result">What to report.</param>
    public void ReportLater(T result)
    {
        var pending = TakePending();
        Dispatcher.UIThread.Post(() => Report(result, pending));
    }

    /// <summary>Takes the pending task, so that a surface opened from now on gets its own.</summary>
    /// <returns>The pending task, or <see langword="null"/>.</returns>
    private TaskCompletionSource<T>? TakePending()
    {
        var pending = _pending;
        _pending = null;
        return pending;
    }

    /// <summary>Raises the event, then completes the task.</summary>
    /// <param name="result">What to report.</param>
    /// <param name="pending">The pending task, or <see langword="null"/>.</param>
    private void Report(T result, TaskCompletionSource<T>? pending)
    {
        raiseClosed(result);
        pending?.SetResult(result);
    }
}
