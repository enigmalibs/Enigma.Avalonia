using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Enigma.Avalonia.Desktop.Controls.Navigation;

/// <summary>
/// Represents an item in a navigation control.
/// </summary>
/// <remarks>
/// The rail an entry is in says how it is drawn, through pseudo-classes: one for the orientation, one for the
/// display mode, and <c>:selected</c> on the rail's <see cref="NavigationView.SelectedItem"/>.
/// </remarks>
public class NavigationItem : TemplatedControl
{
    /// <summary>
    /// Defines the <see cref="Header"/> property.
    /// </summary>
    public static readonly StyledProperty<string?> HeaderProperty =
        AvaloniaProperty.Register<NavigationItem, string?>(nameof(Header));

    /// <summary>
    /// Defines the <see cref="IconData"/> property.
    /// </summary>
    public static readonly StyledProperty<Geometry?> IconDataProperty =
        AvaloniaProperty.Register<NavigationItem, Geometry?>(nameof(IconData));

    /// <summary>
    /// Defines the <see cref="PageType"/> property.
    /// </summary>
    public static readonly StyledProperty<Type> PageTypeProperty =
        AvaloniaProperty.Register<NavigationItem, Type>(nameof(PageType));

    /// <summary>
    /// Defines the <see cref="PageViewModelType"/> property.
    /// </summary>
    public static readonly StyledProperty<Type> PageViewModelTypeProperty =
        AvaloniaProperty.Register<NavigationItem, Type>(nameof(PageViewModelType));

    /// <summary>
    /// Defines the <see cref="LabelMaxWidth"/> property.
    /// </summary>
    public static readonly StyledProperty<double> LabelMaxWidthProperty =
        AvaloniaProperty.Register<NavigationItem, double>(nameof(LabelMaxWidth), 72d);

    /// <summary>Whether the rail's display mode shows <see cref="Header"/> as a tooltip rather than as a label.</summary>
    private bool _headerIsToolTip;

    /// <summary>Whether the tooltip on this entry was set here, and is therefore this entry's to replace or remove.</summary>
    private bool _ownsToolTip;

    /// <summary>
    /// Gets or sets the header text for the navigation item.
    /// </summary>
    public string? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon geometry data for the navigation item.
    /// </summary>
    public Geometry? IconData
    {
        get => GetValue(IconDataProperty);
        set => SetValue(IconDataProperty, value);
    }

    /// <summary>
    /// Gets or sets the View type for this navigation item's page, used to match pages to items.
    /// </summary>
    public Type PageType
    {
        get => GetValue(PageTypeProperty);
        set => SetValue(PageTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the ViewModel type for this navigation item's page
    /// </summary>
    public Type PageViewModelType
    {
        get => GetValue(PageViewModelTypeProperty);
        set => SetValue(PageViewModelTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum width of the item's label in horizontal orientation, where the label is below
    /// the icon. Defaults to 72.
    /// </summary>
    public double LabelMaxWidth
    {
        get => GetValue(LabelMaxWidthProperty);
        set => SetValue(LabelMaxWidthProperty, value);
    }

    /// <summary>
    /// Gives the entry the look its rail asks for: the pseudo-class of the orientation, the pseudo-class of the
    /// display mode, and <see cref="Header"/> as a tooltip in the modes that draw no label.
    /// </summary>
    /// <param name="horizontal"><see langword="true"/> when the rail is horizontal.</param>
    /// <param name="displayMode">The rail's display mode.</param>
    internal void ApplyPresentation(bool horizontal, NavigationDisplayMode displayMode)
    {
        PseudoClasses.Set(":horizontal", horizontal);
        PseudoClasses.Set(":vertical", !horizontal);

        PseudoClasses.Set(":large-below", displayMode == NavigationDisplayMode.LargeIconWithTitleBelow);
        PseudoClasses.Set(":large-tooltip", displayMode == NavigationDisplayMode.LargeIconWithTooltip);
        PseudoClasses.Set(":small-beside", displayMode == NavigationDisplayMode.SmallIconWithTitleBeside);
        PseudoClasses.Set(":small-tooltip", displayMode == NavigationDisplayMode.SmallIconWithTooltip);

        _headerIsToolTip = displayMode is NavigationDisplayMode.LargeIconWithTooltip or NavigationDisplayMode.SmallIconWithTooltip;
        UpdateToolTip();
    }

    /// <summary>Marks the entry as the one its rail has selected, or not: the <c>:selected</c> pseudo-class.</summary>
    /// <param name="selected"><see langword="true"/> when the entry is the rail's selected one.</param>
    internal void ApplySelection(bool selected) => PseudoClasses.Set(":selected", selected);

    /// <summary>Keeps the tooltip in step with <see cref="Header"/> in the modes that show it as one.</summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderProperty)
            UpdateToolTip();
    }

    /// <summary>
    /// Shows <see cref="Header"/> as the tooltip, or removes it. A tooltip the application set itself is left
    /// alone: it is neither replaced nor removed.
    /// </summary>
    private void UpdateToolTip()
    {
        var tip = _headerIsToolTip && !string.IsNullOrEmpty(Header) ? Header : null;

        if (tip is not null && (_ownsToolTip || !IsSet(ToolTip.TipProperty)))
        {
            ToolTip.SetTip(this, tip);
            _ownsToolTip = true;
        }
        else if (tip is null && _ownsToolTip)
        {
            ClearValue(ToolTip.TipProperty);
            _ownsToolTip = false;
        }
    }
}
