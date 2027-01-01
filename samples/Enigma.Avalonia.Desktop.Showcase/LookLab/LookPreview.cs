using Avalonia;
using Avalonia.Controls;

namespace Enigma.Avalonia.Desktop.Showcase.LookLab;

/// <summary>A frame around one look of a control family: its name, its direction, one line saying what it
/// changes, and the samples drawn with it.</summary>
/// <remarks>
/// The name is what the look is ordered by, so it is unique in the whole lab. The frame has no background
/// of its own: the samples are judged against the window's.
/// </remarks>
public class LookPreview : ContentControl
{
    /// <summary>Defines the <see cref="LookName"/> property.</summary>
    public static readonly StyledProperty<string?> LookNameProperty =
        AvaloniaProperty.Register<LookPreview, string?>(nameof(LookName));

    /// <summary>Defines the <see cref="Direction"/> property.</summary>
    public static readonly StyledProperty<string?> DirectionProperty =
        AvaloniaProperty.Register<LookPreview, string?>(nameof(Direction));

    /// <summary>Defines the <see cref="Summary"/> property.</summary>
    public static readonly StyledProperty<string?> SummaryProperty =
        AvaloniaProperty.Register<LookPreview, string?>(nameof(Summary));

    /// <summary>Gets or sets the look's name, unique in the lab: <c>Slate</c>, <c>Cloud</c>, <c>Beacon</c>…</summary>
    public string? LookName
    {
        get => GetValue(LookNameProperty);
        set => SetValue(LookNameProperty, value);
    }

    /// <summary>Gets or sets the direction the look belongs to: <c>Crisp</c>, <c>Soft</c> or <c>Accent</c>.
    /// No badge is drawn when it is empty, as for the current look.</summary>
    public string? Direction
    {
        get => GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    /// <summary>Gets or sets one line saying what the look changes.</summary>
    public string? Summary
    {
        get => GetValue(SummaryProperty);
        set => SetValue(SummaryProperty, value);
    }
}
