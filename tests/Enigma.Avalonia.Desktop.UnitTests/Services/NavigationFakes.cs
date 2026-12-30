using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Logging;
using Enigma.Avalonia.Desktop.Services;

namespace Enigma.Avalonia.Desktop.UnitTests.Services;

/// <summary>A stand-in page view. Needs a public parameterless constructor for the default factory.</summary>
internal sealed class TestPageA : ContentControl;

/// <summary>A second stand-in page view, so page-type matching has something to distinguish.</summary>
internal sealed class TestPageB : ContentControl;

/// <summary>A stand-in page ViewModel for the default factory to instantiate.</summary>
internal sealed class TestPageViewModel;

/// <summary>
/// A configurable <see cref="INavigationViewModel"/> that records what the service called and can
/// be told to block, stall, or throw.
/// </summary>
internal sealed class RecordingNavigationViewModel : INavigationViewModel
{
    /// <summary>Gets the number of times <see cref="OnAppearingAsync"/> was called.</summary>
    public int AppearingCalls { get; private set; }

    /// <summary>Gets the number of times <see cref="OnDisappearingAsync"/> was called.</summary>
    public int DisappearingCalls { get; private set; }

    /// <summary>Gets the parameter the last <see cref="OnAppearingAsync"/> call received.</summary>
    public object? LastParameter { get; private set; }

    /// <summary>Gets or sets what <see cref="OnDisappearingAsync"/> answers. Defaults to allowing the navigation.</summary>
    public bool AllowDisappearing { get; set; } = true;

    /// <summary>Gets or sets a task that <see cref="OnAppearingAsync"/> waits on, to hold a navigation in flight.</summary>
    public Task? AppearingGate { get; set; }

    /// <summary>Gets or sets what <see cref="OnAppearingAsync"/> does first.</summary>
    public Action? Appearing { get; set; }

    /// <summary>Gets or sets a task that <see cref="OnDisappearingAsync"/> takes its answer from, to hold a navigation in flight.</summary>
    public Task<bool>? DisappearingGate { get; set; }

    /// <summary>Gets or sets an exception <see cref="OnAppearingAsync"/> throws instead of completing.</summary>
    public Exception? AppearingException { get; set; }

    /// <summary>Gets or sets an exception <see cref="OnDisappearingAsync"/> throws instead of answering.</summary>
    public Exception? DisappearingException { get; set; }

    /// <inheritdoc />
    public async Task OnAppearingAsync(object? parameter = null)
    {
        AppearingCalls++;
        LastParameter = parameter;
        Appearing?.Invoke();

        if (AppearingException is not null)
            throw AppearingException;

        if (AppearingGate is not null)
            await AppearingGate;
    }

    /// <inheritdoc />
    public Task<bool> OnDisappearingAsync()
    {
        DisappearingCalls++;

        if (DisappearingException is not null)
            throw DisappearingException;

        return DisappearingGate ?? Task.FromResult(AllowDisappearing);
    }
}

/// <summary>Records what is written to Avalonia's log in the area the library writes to.</summary>
internal sealed class RecordingLogSink : ILogSink
{
    /// <summary>Gets the entries, with the values of their placeholders.</summary>
    public List<(LogEventLevel Level, object? Source, object?[] Values)> Entries { get; } = [];

    /// <inheritdoc />
    public bool IsEnabled(LogEventLevel level, string area) => area == LogArea.Control;

    /// <inheritdoc />
    public void Log(LogEventLevel level, string area, object? source, string messageTemplate)
        => Entries.Add((level, source, []));

    /// <inheritdoc />
    public void Log(LogEventLevel level, string area, object? source, string messageTemplate, params object?[] propertyValues)
        => Entries.Add((level, source, propertyValues));
}
