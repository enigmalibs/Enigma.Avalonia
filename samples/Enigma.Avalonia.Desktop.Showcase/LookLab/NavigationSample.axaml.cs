using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Icons.Avalonia;
using Enigma.Icons.Phosphor;

namespace Enigma.Avalonia.Desktop.Showcase.LookLab;

/// <summary>A working rail for one preview: four entries, a footer entry, and the selected one's name
/// beside it.</summary>
/// <remarks>
/// The rail is not the application's. It has no navigation service: it selects among its own entries and
/// opens no page, so a preview never moves the window's rail.
/// <para>
/// The sample also marks the selected entry with the <c>selected</c> class. The suggestions draw the
/// selection inside the entry — a band, a pill, an indicator — and an entry of the library does not know
/// that it is selected: only the list around it does. A look that is chosen needs that knowledge in the
/// library, as a pseudo-class the rail sets; here the sample stands in for it.
/// </para>
/// </remarks>
public partial class NavigationSample : UserControl
{
    /// <summary>The entries of the rail and of its footer.</summary>
    private readonly List<NavigationItem> _entries;

    /// <summary>Initializes a new instance of the <see cref="NavigationSample"/> class.</summary>
    public NavigationSample()
    {
        InitializeComponent();

        List<NavigationItem> items =
        [
            CreateEntry("Home", PhosphorIcon.House),
            CreateEntry("Projects", PhosphorIcon.Folder),
            CreateEntry("Reports", PhosphorIcon.ChartLine),
            CreateEntry("Team", PhosphorIcon.Users),
        ];
        List<NavigationItem> footer = [CreateEntry("Settings", PhosphorIcon.Gear)];
        _entries = [.. items, .. footer];

        Rail.Items = items;
        Rail.FooterItems = footer;
        Rail.PropertyChanged += OnRailPropertyChanged;
        Rail.SelectedItem = items[1];
    }

    /// <summary>Creates an entry that opens nothing: it only has a name and an icon.</summary>
    /// <param name="header">The entry's title.</param>
    /// <param name="icon">The entry's icon.</param>
    /// <returns>The entry.</returns>
    private static NavigationItem CreateEntry(string header, PhosphorIcon icon) => new()
    {
        Header = header,
        IconData = PhosphorIconSet.Instance.GetGlyph(icon, PhosphorWeight.Regular).ToGeometry(),
    };

    /// <summary>Moves the <c>selected</c> class to the entry the rail has just selected.</summary>
    /// <param name="sender">The rail.</param>
    /// <param name="e">The change.</param>
    private void OnRailPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != NavigationView.SelectedItemProperty)
            return;

        foreach (var entry in _entries)
            entry.Classes.Set("selected", ReferenceEquals(entry, Rail.SelectedItem));
    }
}
