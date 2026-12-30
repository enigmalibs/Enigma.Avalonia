using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Avalonia.Desktop.UnitTests.Controls;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Services;

/// <summary>
/// Covers the content dialog service's host contract: the guard before registration, the reset it
/// performs between dialogs, and how a shown dialog resolves.
/// </summary>
public sealed class ContentDialogServiceTests
{
    [AvaloniaFact]
    public async Task ShowAsync_BeforeRegisterHost_Throws()
    {
        ContentDialogService service = new();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ShowAsync(_ => { }));

        Assert.Equal(
            "ContentDialog host has not been registered. Call RegisterHost first.",
            exception.Message);
    }

    [AvaloniaFact]
    public async Task ShowMessageAsync_BeforeRegisterHost_Throws()
    {
        ContentDialogService service = new();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ShowMessageAsync("Title", "Message"));
    }

    /// <summary>
    /// Hiding is forgiving where showing is strict: with no host there is nothing to close, so the
    /// call is a no-op rather than a throw.
    /// </summary>
    [AvaloniaFact]
    public async Task HideAsync_BeforeRegisterHost_DoesNothing()
    {
        ContentDialogService service = new();

        await service.HideAsync();
    }

    [AvaloniaFact]
    public async Task ShowAsync_AfterRegisterHost_OpensTheHostAndStaysPending()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);

        Task<DialogResult> pending = service.ShowAsync(dialog => dialog.Title = "Confirm");

        Assert.False(pending.IsCompleted);
        Assert.True(host.IsOpen);
        Assert.Equal("Confirm", host.Title);

        await service.HideAsync();
        await pending;
    }

    [AvaloniaFact]
    public async Task ShowMessageAsync_PopulatesTheTitleContentAndCloseButton()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);

        Task<DialogResult> pending = service.ShowMessageAsync("Title", "Body text", "Dismiss");

        Assert.Equal("Title", host.Title);
        Assert.Equal("Dismiss", host.CloseButtonText);
        TextBlock content = Assert.IsType<TextBlock>(host.Content);
        Assert.Equal("Body text", content.Text);

        await service.HideAsync();
        await pending;
    }

    [AvaloniaFact]
    public async Task ShowMessageAsync_DefaultsTheCloseButtonToOk()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);

        Task<DialogResult> pending = service.ShowMessageAsync("Title", "Body text");

        Assert.Equal("OK", host.CloseButtonText);

        await service.HideAsync();
        await pending;
    }

    /// <summary>
    /// Every dialog starts from a clean host: what one call configured must not leak into the next.
    /// </summary>
    [AvaloniaFact]
    public async Task ShowAsync_ResetsTheHostBetweenDialogs()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);

        Task<DialogResult> first = service.ShowAsync(dialog =>
        {
            dialog.Title = "First";
            dialog.PrimaryButtonText = "Yes";
            dialog.SecondaryButtonText = "No";
            dialog.IsPrimaryButtonEnabled = false;
            dialog.DefaultButton = DefaultButton.Primary;
        });
        await service.HideAsync();
        await first;

        Task<DialogResult> second = service.ShowAsync(dialog => dialog.Title = "Second");

        Assert.Equal("Second", host.Title);
        Assert.Null(host.PrimaryButtonText);
        Assert.Null(host.SecondaryButtonText);
        Assert.Null(host.CloseButtonText);
        Assert.Null(host.Content);
        Assert.True(host.IsPrimaryButtonEnabled);
        Assert.Equal(DefaultButton.None, host.DefaultButton);

        await service.HideAsync();
        await second;
    }

    /// <summary>Hiding resolves the pending dialog with <see cref="DialogResult.None"/>.</summary>
    [AvaloniaFact]
    public async Task HideAsync_ClosesTheHostAndResolvesWithNone()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);
        Task<DialogResult> pending = service.ShowAsync(dialog => dialog.Title = "Confirm");

        await service.HideAsync();

        DialogResult result = await pending;
        Assert.Equal(DialogResult.None, result);
        Assert.False(host.IsOpen);
    }

    /// <summary>Registering a second host replaces the first — the service tracks one host, not a stack.</summary>
    [AvaloniaFact]
    public async Task RegisterHost_CalledTwice_TheSecondHostWins()
    {
        ContentDialog first = new();
        ContentDialog second = new();
        ContentDialogService service = new();
        service.RegisterHost(first);
        service.RegisterHost(second);

        Task<DialogResult> pending = service.ShowAsync(dialog => dialog.Title = "Confirm");

        Assert.True(second.IsOpen);
        Assert.False(first.IsOpen);
        Assert.Equal("Confirm", second.Title);
        Assert.Null(first.Title);

        await service.HideAsync();
        await pending;
    }

    /// <summary>A dialog that opts out of the initial focus does not opt the next one out.</summary>
    [AvaloniaFact]
    public async Task ShowAsync_DoesNotLeakFocusMainButtonIntoTheNextDialog()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);

        Task<DialogResult> first = service.ShowAsync(dialog => dialog.FocusMainButton = false);
        Assert.False(host.FocusMainButton);
        await service.HideAsync();
        await first;

        Task<DialogResult> second = service.ShowMessageAsync("Title", "Message");
        Assert.True(host.FocusMainButton);
        await service.HideAsync();
        await second;
    }

    /// <summary>An application that turns the initial focus off on its host turns it off for every dialog.</summary>
    [AvaloniaFact]
    public async Task ShowAsync_KeepsTheHostsOwnFocusMainButton()
    {
        ContentDialog host = new() { FocusMainButton = false };
        ContentDialogService service = new();
        service.RegisterHost(host);

        Task<DialogResult> first = service.ShowAsync(dialog => dialog.FocusMainButton = true);
        Assert.True(host.FocusMainButton);
        await service.HideAsync();
        await first;

        Task<DialogResult> second = service.ShowMessageAsync("Title", "Message");
        Assert.False(host.FocusMainButton);
        await service.HideAsync();
        await second;
    }

    /// <summary>
    /// Two questions, two answers: the second dialog waits until the first has closed, and only then is the
    /// host configured for it.
    /// </summary>
    [AvaloniaFact]
    public async Task ShowAsync_WhileADialogIsOpen_WaitsForItsTurn()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);
        Task<DialogResult> first = service.ShowAsync(dialog => dialog.Title = "Delete everything?");

        Task<DialogResult> second = service.ShowAsync(dialog =>
        {
            dialog.Title = "Leave?";
            dialog.PrimaryButtonText = "Leave";
        });

        Assert.Equal("Delete everything?", host.Title);
        await service.HideAsync();
        Assert.Equal(DialogResult.None, await first);

        Dispatcher.UIThread.RunJobs();
        Assert.Equal("Leave?", host.Title);
        Assert.True(host.IsOpen);
        Assert.False(second.IsCompleted);

        var window = ControlCatalog.Realise(host);
        host.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "PART_PrimaryButton")
            .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(DialogResult.Primary, await second);
        window.Close();
    }

    /// <summary>Dialogs show in the order they were asked for.</summary>
    [AvaloniaFact]
    public async Task ShowAsync_CalledSeveralTimes_KeepsTheOrder()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);
        List<Task<DialogResult>> pending = [];
        List<string?> shown = [];

        foreach (var title in new[] { "A", "B", "C" })
            pending.Add(service.ShowAsync(dialog => dialog.Title = title));

        foreach (Task<DialogResult> dialog in pending)
        {
            Dispatcher.UIThread.RunJobs();
            shown.Add(host.Title);
            await service.HideAsync();
            await dialog;
        }

        Assert.Equal(["A", "B", "C"], shown);
        Assert.False(host.IsOpen);
    }

    /// <summary>A dialog that fails to open does not hold back the next one.</summary>
    [AvaloniaFact]
    public async Task ShowAsync_WhenConfigureThrows_LetsTheNextDialogOpen()
    {
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(host);
        await Assert.ThrowsAsync<NotSupportedException>(() => service.ShowAsync(_ => throw new NotSupportedException()));

        Task<DialogResult> next = service.ShowAsync(dialog => dialog.Title = "Next");
        Dispatcher.UIThread.RunJobs();

        Assert.True(host.IsOpen);
        await service.HideAsync();
        await next;
    }

    /// <summary>A dialog left open on a host that was replaced does not hold back the new host.</summary>
    [AvaloniaFact]
    public async Task RegisterHost_WithAnotherHost_StartsANewQueue()
    {
        ContentDialog abandoned = new();
        ContentDialog host = new();
        ContentDialogService service = new();
        service.RegisterHost(abandoned);
        Task<DialogResult> unanswered = service.ShowAsync(_ => { });

        service.RegisterHost(host);
        Task<DialogResult> pending = service.ShowAsync(_ => { });

        Assert.True(host.IsOpen);
        Assert.False(unanswered.IsCompleted);
        await service.HideAsync();
        await pending;
    }

    /// <summary>The control has no queue: it refuses a second question rather than sharing the answer.</summary>
    [AvaloniaFact]
    public async Task TheControl_RefusesToShowWhileItIsOpen()
    {
        ContentDialog host = new();
        Task<DialogResult> pending = host.ShowAsync();

        Assert.Throws<InvalidOperationException>(() => { _ = host.ShowAsync(); });

        await host.HideAsync();
        Assert.Equal(DialogResult.None, await pending);
    }
}
