using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.Navigation;

namespace Enigma.Avalonia.Desktop.Showcase.LookLab;

/// <summary>Backs the look lab: the little state its samples need to behave like real controls.</summary>
/// <remarks>
/// The lab is temporary. It puts restyling suggestions of the library's controls side by side with today's
/// look, each under a unique name, and is deleted — this folder, its rail entry and its two registrations —
/// once the chosen ones have become the library's theme.
/// </remarks>
public class LookLabPageViewModel : ObservableObject
{
    /// <summary>Initializes a new instance of the <see cref="LookLabPageViewModel"/> class.</summary>
    public LookLabPageViewModel()
    {
        SampleCommand = new RelayCommand<string?>(OnSample);
        SelectedDisplayMode = DisplayModes[0];
    }

    /// <summary>Gets the command every clickable sample runs, with its own name as the parameter.</summary>
    public RelayCommand<string?> SampleCommand { get; }

    /// <summary>Gets or sets the state of the switch the samples host. Every preview binds to it, so the
    /// looks are compared in the same state.</summary>
    public bool IsSampleOn { get; set => SetProperty(ref field, value); } = true;

    /// <summary>Gets the four display modes of a rail, in the words the navigation tab offers them under.</summary>
    public IReadOnlyList<DisplayModeOption> DisplayModes { get; } =
    [
        new("Large icon, title below", NavigationDisplayMode.LargeIconWithTitleBelow),
        new("Large icon, tooltip", NavigationDisplayMode.LargeIconWithTooltip),
        new("Small icon, title beside", NavigationDisplayMode.SmallIconWithTitleBeside),
        new("Small icon, tooltip", NavigationDisplayMode.SmallIconWithTooltip),
    ];

    /// <summary>Gets or sets the display mode every previewed rail is in. One selector sets it for all of
    /// them, so that the looks are compared in the same mode.</summary>
    public DisplayModeOption SelectedDisplayMode { get; set => SetProperty(ref field, value); }

    /// <summary>Gets what the last clicked sample was, as proof that the samples are live.</summary>
    public string LastAction { get; private set => SetProperty(ref field, value); } = "Nothing clicked yet";

    /// <summary>Records which sample was clicked.</summary>
    /// <param name="name">The sample's name.</param>
    private void OnSample(string? name) => LastAction = $"Clicked: {name}";
}
