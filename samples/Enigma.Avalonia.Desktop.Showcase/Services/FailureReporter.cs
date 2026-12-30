using System;
using System.Threading.Tasks;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Avalonia.Desktop.Services;
using Microsoft.Extensions.Logging;

namespace Enigma.Avalonia.Desktop.Showcase.Services;

/// <summary>Makes sure that no failure goes unnoticed: navigation failures, and whatever nothing else caught.</summary>
/// <param name="navigation">The navigation service, which reports its failures instead of throwing.</param>
/// <param name="infoBarService">Tells the user that a page failed.</param>
/// <param name="loggerFactory">Written out to the end before a crash.</param>
/// <param name="logger">Records the details.</param>
public class FailureReporter(
    INavigationService navigation,
    IInfoBarService infoBarService,
    ILoggerFactory loggerFactory,
    ILogger<FailureReporter> logger)
{
    /// <summary>The exception the UI thread did not handle, which reaches the domain's handler next.</summary>
    private Exception? _unhandled;

    /// <summary>Starts reporting. Called once at startup, before the first page is opened.</summary>
    /// <remarks>
    /// The three global handlers are the last resort. None marks its exception as handled: the application's
    /// state is unknown by then, so it is logged and the application ends, as it would without them.
    /// </remarks>
    public void Attach()
    {
        navigation.NavigationFailed += OnNavigationFailed;
        Dispatcher.UIThread.UnhandledException += OnUnhandledUiException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
    }

    /// <summary>Logs a navigation failure and shows it in the info bar.</summary>
    /// <param name="sender">The navigation service.</param>
    /// <param name="e">The exception and the phase it was thrown in.</param>
    private void OnNavigationFailed(object? sender, NavigationFailedEventArgs e)
    {
        logger.LogError(e.Exception, "Navigation failed in phase {Phase}", e.Phase);

        // Posted: the first page opens before the info bar is registered with its service.
        Dispatcher.UIThread.Post(() => _ = ShowNavigationFailureAsync(e.Phase));
    }

    /// <summary>Shows a navigation failure in the info bar.</summary>
    /// <param name="phase">The phase that failed.</param>
    /// <returns>A task completing when the info bar is closed.</returns>
    private async Task ShowNavigationFailureAsync(string phase)
    {
        try
        {
            await infoBarService.ShowAsync(bar =>
            {
                bar.Title = phase == "PageFactory" ? "This page could not be opened" : "This page reported a problem";
                bar.Message = "The details are in the application's log.";
                bar.Severity = InfoBarSeverity.Error;
            });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The failure of a page could not be shown");
        }
    }

    /// <summary>Logs an exception that nothing handled on the UI thread.</summary>
    /// <param name="sender">The dispatcher.</param>
    /// <param name="e">The exception.</param>
    private void OnUnhandledUiException(object? sender, DispatcherUnhandledExceptionEventArgs e)
    {
        _unhandled = e.Exception;
        logger.LogCritical(e.Exception, "Unhandled exception on the UI thread");
    }

    /// <summary>Logs the exception of a task nobody awaited. The application goes on, as it does by default.</summary>
    /// <param name="sender">The task.</param>
    /// <param name="e">The exception.</param>
    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        => logger.LogCritical(e.Exception, "Unobserved exception in a task");

    /// <summary>Logs an exception that ends the process, and writes the log out first.</summary>
    /// <param name="sender">The application domain.</param>
    /// <param name="e">The exception.</param>
    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        // The UI thread's exception has been logged on its way here.
        if (!ReferenceEquals(e.ExceptionObject, _unhandled))
            logger.LogCritical(e.ExceptionObject as Exception, "Unhandled exception");

        if (e.IsTerminating)
            loggerFactory.Dispose();
    }
}
