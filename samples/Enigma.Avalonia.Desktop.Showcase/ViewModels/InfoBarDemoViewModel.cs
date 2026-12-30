using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Avalonia.Desktop.Services;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>Backs the info bar section of the services page.</summary>
public class InfoBarDemoViewModel : ObservableObject
{
    /// <summary>The info bar service.</summary>
    private readonly IInfoBarService _infoBarService;

    /// <summary>Initializes a new instance of the <see cref="InfoBarDemoViewModel"/> class.</summary>
    /// <param name="infoBarService">The info bar service.</param>
    public InfoBarDemoViewModel(IInfoBarService infoBarService)
    {
        _infoBarService = infoBarService;

        ShowInfoCommand = new AsyncRelayCommand(OnShowInfoAsync);
        ShowSuccessCommand = new AsyncRelayCommand(OnShowSuccessAsync);
        ShowWarningCommand = new AsyncRelayCommand(OnShowWarningAsync);
        ShowErrorCommand = new AsyncRelayCommand(OnShowErrorAsync);
        ShowTimedCommand = new AsyncRelayCommand(OnShowTimedAsync);
        CloseInfoBarCommand = new AsyncRelayCommand(OnCloseInfoBarAsync);
    }

    /// <summary>Gets or sets what the last info bar reported.</summary>
    public string? LastInfoBarResult { get; set => SetProperty(ref field, value); }

    /// <summary>Gets the command showing an informational info bar.</summary>
    public AsyncRelayCommand ShowInfoCommand { get; }

    /// <summary>Gets the command showing a success info bar.</summary>
    public AsyncRelayCommand ShowSuccessCommand { get; }

    /// <summary>Gets the command showing a warning info bar.</summary>
    public AsyncRelayCommand ShowWarningCommand { get; }

    /// <summary>Gets the command showing an error info bar.</summary>
    public AsyncRelayCommand ShowErrorCommand { get; }

    /// <summary>Gets the command showing an info bar that closes itself after five seconds.</summary>
    public AsyncRelayCommand ShowTimedCommand { get; }

    /// <summary>Gets the command dismissing the current info bar from code.</summary>
    public AsyncRelayCommand CloseInfoBarCommand { get; }

    /// <summary>Shows an informational info bar and waits for it to close.</summary>
    private async Task OnShowInfoAsync()
    {
        await ShowInfoBarAsync(
            "Information",
            "This is an informational message.",
            InfoBarSeverity.Info);
    }

    /// <summary>Shows a success info bar and waits for it to close.</summary>
    private async Task OnShowSuccessAsync()
    {
        await ShowInfoBarAsync(
            "Success",
            "The operation completed successfully.",
            InfoBarSeverity.Success);
    }

    /// <summary>Shows a warning info bar and waits for it to close.</summary>
    private async Task OnShowWarningAsync()
    {
        await ShowInfoBarAsync(
            "Warning",
            "Something might need your attention.",
            InfoBarSeverity.Warning);
    }

    /// <summary>Shows an error info bar and waits for it to close.</summary>
    private async Task OnShowErrorAsync()
    {
        await ShowInfoBarAsync(
            "Error",
            "An error has occurred during the operation.",
            InfoBarSeverity.Error);
    }

    /// <summary>Shows an info bar that closes itself after five seconds, unless it is dismissed first.</summary>
    private async Task OnShowTimedAsync()
    {
        // The TimeSpan overload is an extension on IInfoBarService. Every other bar on this page stays up
        // until it is dismissed: the service resets the duration before each message.
        await _infoBarService.ShowAsync(TimeSpan.FromSeconds(5), bar =>
        {
            bar.Title = "Auto-close";
            bar.Message = "This info bar closes itself after five seconds.";
            bar.Severity = InfoBarSeverity.Info;
        });

        LastInfoBarResult = "Timed info bar closed";
    }

    /// <summary>Dismisses the current info bar from code rather than from its close button.</summary>
    private async Task OnCloseInfoBarAsync() => await _infoBarService.HideAsync();

    /// <summary>Shows an info bar of one severity and records that it closed.</summary>
    /// <param name="title">The bar's title.</param>
    /// <param name="message">The bar's message.</param>
    /// <param name="severity">The severity that selects the bar's icon and colours.</param>
    private async Task ShowInfoBarAsync(string title, string message, InfoBarSeverity severity)
    {
        await _infoBarService.ShowAsync(bar =>
        {
            bar.Title = title;
            bar.Message = message;
            bar.Severity = severity;
        });

        LastInfoBarResult = $"{severity} closed";
    }
}
