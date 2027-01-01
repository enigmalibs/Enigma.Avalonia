using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Avalonia.Desktop.UnitTests.Services;
using Xunit;
using static Enigma.Avalonia.Desktop.UnitTests.Controls.ShellProbe;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// A shell window whose navigation bar was given a navigation service: the rail shows the service's entries,
/// the two selections are one, the window's content is the service's page, and the window lets go of all of
/// it when it closes or when its navigation bar is replaced.
/// </summary>
public sealed class ShellNavigationServiceTests
{
    /// <summary>Gets the rail of a window.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The rail.</returns>
    private static NavigationView Rail(ShellWindow window) => Assert.IsType<NavigationView>(window.NavigationBar);

    /// <summary>The rail shows the entries of the service, footer entries included, and those added later.</summary>
    [AvaloniaFact]
    public void TheRail_ShowsTheEntriesOfTheService()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        var settings = service.Add("Settings", footer: true);
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));

        var late = service.Add("Late");
        Settle(window);

        var shown = Rail(window).GetVisualDescendants().OfType<NavigationItem>().ToList();
        Assert.Contains(home, shown);
        Assert.Contains(settings, shown);
        Assert.Contains(late, shown);
        window.Close();
    }

    /// <summary>An entry selected through the service is selected in the rail, and its page is the window's content.</summary>
    [AvaloniaFact]
    public void SelectingThroughTheService_SelectsInTheRail_AndShowsThePage()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        var charts = service.Add("Charts");
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));

        service.SelectedItem = charts;
        Settle(window);

        Assert.Same(charts, Rail(window).SelectedItem);
        Assert.Same(service.CurrentPage, window.Content);
        Assert.Equal("Charts", Assert.IsType<TextBlock>(window.Content).Text);

        service.SelectedItem = home;
        Settle(window);

        Assert.Same(home, Rail(window).SelectedItem);
        Assert.Equal("Home", Assert.IsType<TextBlock>(window.Content).Text);
        window.Close();
    }

    /// <summary>An entry the user selects in the rail is handed to the service, which opens its page.</summary>
    [AvaloniaFact]
    public void SelectingInTheRail_NavigatesTheService()
    {
        CountingNavigationService service = new();
        service.Add("Home");
        var charts = service.Add("Charts");
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));

        Rail(window).SelectedItem = charts;
        Settle(window);

        Assert.Same(charts, service.SelectedItem);
        Assert.Equal("Charts", Assert.IsType<TextBlock>(window.Content).Text);
        window.Close();
    }

    /// <summary>The rail of a service moves to another side of the window with its entries, while they are on screen.</summary>
    /// <param name="placement">The side it moves to.</param>
    [AvaloniaTheory]
    [InlineData(Dock.Top)]
    [InlineData(Dock.Right)]
    [InlineData(Dock.Bottom)]
    public void TheRailOfAService_MovesToAnotherSide_WithItsEntries(Dock placement)
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        var charts = service.Add("Charts");
        var settings = service.Add("Settings", footer: true);
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));
        service.SelectedItem = charts;
        Settle(window);

        window.NavigationBarPlacement = placement;
        Settle(window);
        window.NavigationBarPlacement = Dock.Left;
        Settle(window);
        window.NavigationBarPlacement = placement;
        Settle(window);

        var shown = Rail(window).GetVisualDescendants().OfType<NavigationItem>().ToList();
        Assert.Contains(home, shown);
        Assert.Contains(charts, shown);
        Assert.Contains(settings, shown);
        Assert.Same(charts, Rail(window).SelectedItem);
        Assert.Same(service.CurrentPage, window.Content);
        window.Close();
    }

    /// <summary>What the service already shows when the bar is added is shown at once.</summary>
    [AvaloniaFact]
    public void WhatTheServiceAlreadyShows_IsShownAtOnce()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        service.SelectedItem = home;

        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));

        Assert.Same(home, Rail(window).SelectedItem);
        Assert.Same(service.CurrentPage, window.Content);
        window.Close();
    }

    /// <summary>Content the application put in the window stays until the service has a page to show.</summary>
    [AvaloniaFact]
    public void APlaceholder_StaysUntilTheServiceHasAPage()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        TextBlock placeholder = new() { Text = "Loading…" };
        var window = Shown(new ShellWindow { Content = placeholder }.AddNavigationBar(navigation => navigation.Service = service));
        Assert.Same(placeholder, window.Content);

        service.SelectedItem = home;
        Settle(window);

        Assert.Same(service.CurrentPage, window.Content);
        window.Close();
    }

    /// <summary>The library's own service drives the shell: entries, selection and pages.</summary>
    [AvaloniaFact]
    public void TheLibrarysNavigationService_DrivesTheShell()
    {
        NavigationService service = new();
        NavigationItem first = new() { Header = "A", PageType = typeof(TestPageA), PageViewModelType = typeof(TestPageViewModel) };
        NavigationItem second = new() { Header = "B", PageType = typeof(TestPageB), PageViewModelType = typeof(TestPageViewModel) };
        service.Items.Add(first);
        service.Items.Add(second);
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));

        service.SelectedItem = first;
        Settle(window);
        Assert.IsType<TestPageA>(window.Content);
        Assert.Same(first, Rail(window).SelectedItem);

        Rail(window).SelectedItem = second;
        Settle(window);
        Assert.IsType<TestPageB>(window.Content);
        Assert.Same(second, service.SelectedItem);
        window.Close();
    }

    /// <summary>A service that never says when it changes cannot be followed: it is refused, and the window is left as it was.</summary>
    [AvaloniaFact]
    public void AServiceThatCannotBeFollowed_IsRefused()
    {
        ShellWindow window = new();

        var error = Assert.Throws<ArgumentException>(() => window.AddNavigationBar(navigation => navigation.Service = new SilentNavigationService()));

        Assert.Contains(nameof(System.ComponentModel.INotifyPropertyChanged), error.Message);
        Assert.Null(window.NavigationBar);
        window.Close();
    }

    /// <summary>
    /// A closed window is not kept alive by the service: it no longer listens to it, and neither the service's
    /// entries nor its page are in the window any more.
    /// </summary>
    [AvaloniaFact]
    public void AClosedWindow_LetsGoOfTheService()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        var charts = service.Add("Charts");
        var settings = service.Add("Settings", footer: true);
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));
        service.SelectedItem = home;
        Settle(window);
        var rail = Rail(window);
        var page = service.CurrentPage;
        Assert.Equal(1, service.Listeners);
        Assert.NotNull(page);
        Assert.NotNull(home.GetVisualParent());
        Assert.NotNull(page.GetVisualParent());

        window.Close();
        Settle(window);

        Assert.Equal(0, service.Listeners);
        Assert.Null(rail.Items);
        Assert.Null(rail.FooterItems);
        Assert.All(new[] { home, charts, settings }, item =>
        {
            Assert.Null(item.GetVisualParent());
            Assert.Null(item.Parent);
        });
        Assert.Null(page.GetVisualParent());
        Assert.Null(page.Parent);

        // The service goes on without the window.
        service.SelectedItem = charts;
        Assert.Null(window.Content);
        Assert.Null(rail.SelectedItem);
    }

    /// <summary>
    /// The service outlives the window: once its entries are shown in another window, the closed one is
    /// collected.
    /// </summary>
    /// <remarks>
    /// The second window is part of the case. An entry is a control, and Avalonia 12.1.4 leaves a control taken
    /// out of a closed window with composition visuals that still name their old parents: until the control is
    /// drawn again, or a frame is rendered after it was removed, it keeps the tree it came from reachable. That
    /// holds for any control an application keeps, with or without this library.
    /// </remarks>
    [AvaloniaFact]
    public void AClosedWindow_IsCollected_OnceTheServiceDrivesAnother()
    {
        CountingNavigationService service = new();
        var (first, second) = ShowCloseAndShowAgain(service);

        for (var i = 0; i < 5 && first.IsAlive; i++)
        {
            Dispatcher.UIThread.RunJobs();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(); // The renderer keeps a removed control until its next frame.
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        Assert.False(first.IsAlive);
        Assert.Equal(1, service.Listeners);
        second.Close();
    }

    /// <summary>
    /// Shows a shell driven by a service, opens a page, closes the window and keeps no reference to it; then
    /// shows a second shell driven by the same service.
    /// </summary>
    /// <param name="service">The service, which the caller keeps.</param>
    /// <returns>A weak reference to the first window, and the second window.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (WeakReference First, ShellWindow Second) ShowCloseAndShowAgain(CountingNavigationService service)
    {
        var home = service.Add("Home");
        service.Add("Settings", footer: true);
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));
        service.SelectedItem = home;
        Settle(window);
        window.Close();
        Settle(window);

        var second = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));
        return (new WeakReference(window), second);
    }

    /// <summary>The entries and the page of a service can be shown in a new window once the first is closed.</summary>
    [AvaloniaFact]
    public void TheService_CanDriveANewWindow_OnceTheFirstIsClosed()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        var first = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));
        service.SelectedItem = home;
        Settle(first);
        first.Close();
        Settle(first);

        var second = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));

        Assert.Contains(home, Rail(second).GetVisualDescendants());
        Assert.Same(service.CurrentPage, second.Content);
        Assert.Contains(service.CurrentPage, second.GetVisualDescendants());
        Assert.Equal(1, service.Listeners);
        second.Close();
    }

    /// <summary>Replacing the navigation bar ends the first rail's link: its service is let go of.</summary>
    [AvaloniaFact]
    public void ReplacingTheNavigationBar_LetsGoOfTheService()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));
        service.SelectedItem = home;
        Settle(window);
        var first = Rail(window);

        window.AddNavigationBar(_ => { });
        Settle(window);

        Assert.Equal(0, service.Listeners);
        Assert.Null(first.Items);
        Assert.Null(home.GetVisualParent());
        Assert.Null(window.Content);
        window.Close();
    }

    /// <summary>The same service can be given to a second rail: the entries move, and one link is left.</summary>
    [AvaloniaFact]
    public void TheSameService_CanBeGivenToTheRailThatReplacesTheFirst()
    {
        CountingNavigationService service = new();
        var home = service.Add("Home");
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));
        service.SelectedItem = home;
        Settle(window);

        window.AddNavigationBar(navigation =>
        {
            navigation.Service = service;
            navigation.Placement = Dock.Right;
        });
        Settle(window);

        Assert.Equal(1, service.Listeners);
        Assert.Contains(home, Rail(window).GetVisualDescendants());
        Assert.Same(home, Rail(window).SelectedItem);
        Assert.Same(service.CurrentPage, window.Content);
        window.Close();
    }

    /// <summary>Taking the navigation bar away through the property ends the link too.</summary>
    [AvaloniaFact]
    public void RemovingTheNavigationBar_LetsGoOfTheService()
    {
        CountingNavigationService service = new();
        service.Add("Home");
        var window = Shown(new ShellWindow().AddNavigationBar(navigation => navigation.Service = service));

        window.NavigationBar = null;
        Settle(window);

        Assert.Equal(0, service.Listeners);
        window.Close();
    }
}
