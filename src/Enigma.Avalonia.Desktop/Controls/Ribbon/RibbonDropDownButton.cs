using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Metadata;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Enigma.Avalonia.Desktop.Controls.Ribbon;

/// <summary>
/// A ribbon button that opens a drop-down popup containing a list of <see cref="RibbonMenuItem"/> items.
/// </summary>
public class RibbonDropDownButton : TemplatedControl
{
    /// <summary>The <c>PART_Popup</c> template part used to show the drop-down menu.</summary>
    private Popup? _popup;

    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<string?> HeaderProperty =
        AvaloniaProperty.Register<RibbonDropDownButton, string?>(nameof(Header));

    /// <summary>Defines the <see cref="IconData"/> property.</summary>
    public static readonly StyledProperty<Geometry?> IconDataProperty =
        AvaloniaProperty.Register<RibbonDropDownButton, Geometry?>(nameof(IconData));

    /// <summary>Defines the <see cref="IsDropDownOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<RibbonDropDownButton, bool>(
            nameof(IsDropDownOpen),
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Initializes a new instance of the <see cref="RibbonDropDownButton"/> class.</summary>
    public RibbonDropDownButton() => AddHandler(Button.ClickEvent, OnItemClick);

    /// <summary>Gets the collection of menu items shown in the drop-down popup.</summary>
    [Content]
    public AvaloniaList<RibbonMenuItem> Items { get; } = new();

    /// <summary>Gets or sets the text label displayed beneath the button icon.</summary>
    public string? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the icon geometry displayed on the button.</summary>
    public Geometry? IconData
    {
        get => GetValue(IconDataProperty);
        set => SetValue(IconDataProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the drop-down popup is currently open.</summary>
    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    /// <summary>Finds the <c>PART_Popup</c> template part.</summary>
    /// <param name="e">The template applied event data.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _popup = e.NameScope.Find<Popup>("PART_Popup");
    }

    /// <summary>Closes the drop-down when one of its items is clicked. The click bubbles up from the popup.</summary>
    /// <remarks>
    /// The click comes before the item's command, and closing the popup takes the item off the screen.
    /// Closing is therefore posted, so that the command runs first.
    /// </remarks>
    /// <param name="sender">The drop-down button.</param>
    /// <param name="e">The click event data.</param>
    private void OnItemClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is Control { DataContext: RibbonMenuItem })
            Dispatcher.UIThread.Post(() => IsDropDownOpen = false);
    }

    /// <summary>Applies the <c>:pressed</c> pseudo-class and toggles the drop-down on pointer press.</summary>
    /// <remarks>
    /// Only the left button acts (a touch or a pen counts as one). Any other press is left unhandled, and so
    /// is a press inside the open drop-down, which bubbles up to the button from another window.
    /// </remarks>
    /// <param name="e">The pointer pressed event data.</param>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        if (e.Source is Visual source && source != this && !this.IsVisualAncestorOf(source))
            return;

        PseudoClasses.Add(":pressed");
        IsDropDownOpen = !IsDropDownOpen;
        e.Handled = true;
    }

    /// <summary>Removes the <c>:pressed</c> pseudo-class when the pointer is released.</summary>
    /// <param name="e">The pointer released event data.</param>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        PseudoClasses.Remove(":pressed");
    }

    /// <summary>Removes the <c>:pressed</c> pseudo-class when pointer capture is lost.</summary>
    /// <param name="e">The pointer capture lost event data.</param>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        PseudoClasses.Remove(":pressed");
    }
}
