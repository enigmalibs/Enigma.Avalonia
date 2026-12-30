using System;
using System.Threading.Tasks;
using Avalonia.Headless.XUnit;
using Avalonia.Logging;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Services;

/// <summary>How a navigation that goes wrong is reported, and what state it leaves behind.</summary>
public sealed class NavigationFailureTests
{
    /// <summary>
    /// The service has no separate initialisation step; navigating to an item whose
    /// <c>PageType</c> was never configured is the equivalent failure, and it surfaces on the
    /// failure channel rather than as an unobserved exception.
    /// </summary>
    [AvaloniaFact]
    public void AnUnconfiguredNavigationItem_SurfacesThroughNavigationFailed()
    {
        NavigationService service = new();
        NavigationItem item = new();
        NavigationFailedEventArgs? failure = null;
        service.NavigationFailed += (_, e) => failure = e;
        service.Items.Add(item);

        service.SelectedItem = item;

        Assert.NotNull(failure);
        Assert.Equal("PageFactory", failure.Phase);
        Assert.IsType<ArgumentNullException>(failure.Exception);
        Assert.Null(service.CurrentPage);
    }

    [AvaloniaFact]
    public void APageFactoryThatThrows_ReportsTheFailureAndClearsTheCurrentPage()
    {
        NavigationService service = new();
        NavigationItem good = new() { PageType = typeof(TestPageA) };
        NavigationItem bad = new() { PageType = typeof(TestPageB) };
        TestPageA page = new();
        InvalidOperationException boom = new("no page for you");
        service.PageFactory = item => item == good ? page : throw boom;
        service.Items.Add(good);
        service.Items.Add(bad);
        NavigationFailedEventArgs? failure = null;
        service.NavigationFailed += (_, e) => failure = e;

        service.SelectedItem = good;
        Assert.Same(page, service.CurrentPage);

        service.SelectedItem = bad;

        Assert.NotNull(failure);
        Assert.Equal("PageFactory", failure.Phase);
        Assert.Same(boom, failure.Exception);
        Assert.Null(service.CurrentPage);
    }

    /// <summary>
    /// Whatever fails around a page, such as a binding to <see cref="NavigationService.CurrentPage"/>, is
    /// reported where the navigation started, even after a page that answered from another thread: a handler
    /// shows the failure on screen.
    /// </summary>
    [AvaloniaFact]
    public async Task AFailureAroundThePage_IsReportedOnTheThreadThatNavigated()
    {
        TaskCompletionSource<bool> leaving = new(TaskCreationOptions.RunContinuationsAsynchronously);
        NavigationItem first = new() { PageType = typeof(TestPageA) };
        NavigationItem second = new() { PageType = typeof(TestPageB) };
        NavigationService service = new()
        {
            PageFactory = item => item == first
                ? new TestPageA { DataContext = new RecordingNavigationViewModel { DisappearingGate = leaving.Task } }
                : new TestPageB(),
        };
        service.SelectedItem = first;
        InvalidOperationException boom = new("binding failed");
        service.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(NavigationService.CurrentPage) && service.CurrentPage is not TestPageA)
                throw boom;
        };
        NavigationFailedEventArgs? failure = null;
        var thread = 0;
        service.NavigationFailed += (_, e) =>
        {
            thread = Environment.CurrentManagedThreadId;
            failure = e;
        };
        var navigatingThread = Environment.CurrentManagedThreadId;

        service.SelectedItem = second;
        await Task.Run(() => leaving.SetResult(true), TestContext.Current.CancellationToken);
        await TaskAssert.IsReachedAsync(() => failure is not null);

        Assert.Same(boom, failure?.Exception);
        Assert.Equal("TryNavigateToItemAsync", failure?.Phase);
        Assert.Equal(navigatingThread, thread);
    }

    /// <summary>An application that does not listen still finds the failure in Avalonia's log.</summary>
    [AvaloniaFact]
    public void AFailureNobodyListensTo_IsLogged()
    {
        InvalidOperationException boom = new("no such page");
        NavigationService service = new() { PageFactory = _ => throw boom };
        RecordingLogSink sink = new();
        var previous = Logger.Sink;
        Logger.Sink = sink;

        try
        {
            service.SelectedItem = new NavigationItem { PageType = typeof(TestPageA) };
        }
        finally
        {
            Logger.Sink = previous;
        }

        var (level, source, values) = Assert.Single(sink.Entries);
        Assert.Equal(LogEventLevel.Error, level);
        Assert.Same(service, source);
        Assert.Equal(["PageFactory", boom], values);
    }

    [AvaloniaFact]
    public async Task OnAppearingAsyncThatThrows_SurfacesThroughNavigationFailed()
    {
        NavigationService service = new();
        InvalidOperationException boom = new("appearing failed");
        RecordingNavigationViewModel viewModel = new() { AppearingException = boom };
        TestPageA page = new() { DataContext = viewModel };
        NavigationFailedEventArgs? failure = null;
        service.NavigationFailed += (_, e) => failure = e;

        await service.NavigateToAsync(page);

        Assert.NotNull(failure);
        Assert.Equal("OnAppearingAsync", failure.Phase);
        Assert.Same(boom, failure.Exception);
        Assert.Same(page, service.CurrentPage);
    }

    /// <summary>
    /// A throwing <c>OnDisappearingAsync</c> is reported but treated as consent: a broken guard
    /// must not trap the user on the current page.
    /// </summary>
    [AvaloniaFact]
    public async Task OnDisappearingAsyncThatThrows_ReportsTheFailureAndAllowsTheNavigation()
    {
        NavigationService service = new();
        InvalidOperationException boom = new("disappearing failed");
        RecordingNavigationViewModel viewModel = new() { DisappearingException = boom };
        TestPageA first = new() { DataContext = viewModel };
        TestPageB second = new();
        await service.NavigateToAsync(first);
        NavigationFailedEventArgs? failure = null;
        service.NavigationFailed += (_, e) => failure = e;

        await service.NavigateToAsync(second);

        Assert.NotNull(failure);
        Assert.Equal("OnDisappearingAsync", failure.Phase);
        Assert.Same(boom, failure.Exception);
        Assert.Same(second, service.CurrentPage);
    }
}
