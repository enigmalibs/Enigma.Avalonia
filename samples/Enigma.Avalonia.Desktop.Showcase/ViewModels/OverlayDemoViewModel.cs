using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Avalonia.Desktop.Showcase.Controls;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>
/// Backs the overlay section of the services page: tasks that run behind the showcase's own
/// <see cref="ProgressOverlayCard"/>.
/// </summary>
public class OverlayDemoViewModel : ObservableObject
{
    /// <summary>The overlay service.</summary>
    private readonly IOverlayService _overlayService;

    /// <summary>Initializes a new instance of the <see cref="OverlayDemoViewModel"/> class.</summary>
    /// <param name="overlayService">The overlay service.</param>
    public OverlayDemoViewModel(IOverlayService overlayService)
    {
        _overlayService = overlayService;

        RunSimpleTaskCommand = new AsyncRelayCommand(OnRunSimpleTaskAsync, CanRunTask);
        RunComplexTaskCommand = new AsyncRelayCommand(OnRunComplexTaskAsync, CanRunTask);
    }

    /// <summary>Gets or sets what the last overlay-hosted task reported.</summary>
    public string? LastOverlayResult { get; set => SetProperty(ref field, value); }

    /// <summary>Gets a value indicating whether an overlay-hosted task is running.</summary>
    /// <remarks>
    /// The overlay already blocks input, so this exists for the commands' <c>CanExecute</c>: both task
    /// buttons disable while either task runs, which is what the visual state should show.
    /// </remarks>
    public bool IsBusy
    {
        get;
        private set
        {
            if (!SetProperty(ref field, value)) return;
            RunSimpleTaskCommand.NotifyCanExecuteChanged();
            RunComplexTaskCommand.NotifyCanExecuteChanged();
        }
    }

    /// <summary>Gets the command running a task behind a progress overlay.</summary>
    public AsyncRelayCommand RunSimpleTaskCommand { get; }

    /// <summary>Gets the command running a multi-step task behind a progress overlay.</summary>
    public AsyncRelayCommand RunComplexTaskCommand { get; }

    /// <summary>Determines whether an overlay-hosted task may start.</summary>
    /// <returns><see langword="true"/> when no task is running.</returns>
    private bool CanRunTask() => !IsBusy;

    /// <summary>Runs a task behind the overlay, switching the card between indeterminate and measured progress.</summary>
    private async Task OnRunSimpleTaskAsync()
    {
        // The card is a showcase control, not a library one: IOverlayService takes any Control, so
        // a consumer's own progress UI drops straight in.
        var card = new ProgressOverlayCard
        {
            Title = "Processing",
            IsIndeterminate = true,
            Message = "Initializing...",
        };

        await RunBehindOverlayAsync(card, async () =>
        {
            await Task.Delay(2000);

            // The card is live while the overlay holds it — mutating its properties is the whole
            // point, and no second ShowAsync is needed.
            card.IsIndeterminate = false;
            card.Progress = 0;
            card.Message = "Step 1 of 4...";
            await Task.Delay(1000);

            card.Progress = 25;
            card.Message = "Step 2 of 4...";
            await Task.Delay(1000);

            card.Progress = 50;
            card.IsIndeterminate = true;
            card.Message = "Analyzing results...";
            await Task.Delay(2000);

            card.IsIndeterminate = false;
            card.Progress = 75;
            card.Message = "Step 3 of 4...";
            await Task.Delay(1000);

            card.Progress = 100;
            card.Message = "Step 4 of 4...";
            await Task.Delay(500);
        });
    }

    /// <summary>Runs a multi-step task behind the overlay, replacing the card's content as steps complete.</summary>
    private async Task OnRunComplexTaskAsync()
    {
        string[] steps =
        [
            "Validating input data",
            "Connecting to service",
            "Processing records",
            "Generating report",
            "Finalizing",
        ];

        var card = new ProgressOverlayCard
        {
            Title = "Complex Operation",
            IsIndeterminate = true,
            Message = "Starting...",
            Content = BuildStepList(steps, -1),
        };

        await RunBehindOverlayAsync(card, async () =>
        {
            for (var i = 0; i < steps.Length; i++)
            {
                card.IsIndeterminate = true;
                card.Message = steps[i] + "...";
                card.Content = BuildStepList(steps, i - 1);
                await Task.Delay(1500);

                card.IsIndeterminate = false;
                card.Progress = (double)(i + 1) / steps.Length * 100;
                card.Content = BuildStepList(steps, i);
                await Task.Delay(500);
            }

            card.Message = "Done!";
            await Task.Delay(500);
        });
    }

    /// <summary>Runs a task behind the overlay and records how long it took.</summary>
    /// <remarks>
    /// The overlay is hidden in a <c>finally</c>. The user cannot dismiss it, so a task that failed would
    /// otherwise leave the window blocked for good.
    /// </remarks>
    /// <param name="card">What the overlay shows.</param>
    /// <param name="work">The task.</param>
    private async Task RunBehindOverlayAsync(ProgressOverlayCard card, Func<Task> work)
    {
        IsBusy = true;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _overlayService.ShowAsync(card);
            await work();
            LastOverlayResult = $"Task completed in {stopwatch.Elapsed.TotalSeconds:F1} seconds";
        }
        finally
        {
            await _overlayService.HideAsync();
            IsBusy = false;
        }
    }

    /// <summary>Builds the overlay card's step list, ticking off everything completed so far.</summary>
    /// <param name="steps">The step labels.</param>
    /// <param name="completedUpTo">The index of the last completed step; -1 when none are.</param>
    /// <returns>A panel with one line per step.</returns>
    private static StackPanel BuildStepList(string[] steps, int completedUpTo)
    {
        var panel = new StackPanel { Spacing = 4 };

        for (var i = 0; i < steps.Length; i++)
        {
            var isDone = i <= completedUpTo;

            panel.Children.Add(DemoContent.ThemedText(
                (isDone ? "✓ " : "  ") + steps[i],
                isDone ? "EnigmaSuccessBrush" : "EnigmaForegroundSecondaryBrush"));
        }

        return panel;
    }
}
