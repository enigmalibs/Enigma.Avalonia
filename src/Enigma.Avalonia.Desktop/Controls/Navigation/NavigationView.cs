using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Threading;

namespace Enigma.Avalonia.Desktop.Controls.Navigation;

/// <summary>
/// A control that provides navigation capabilities, typically used for a side navigation bar.
/// </summary>
public class NavigationView : TemplatedControl
{
    /// <summary>
    /// Defines the <see cref="Items"/> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<NavigationItem>?> ItemsProperty =
        AvaloniaProperty.Register<NavigationView, IReadOnlyList<NavigationItem>?>(nameof(Items));

    /// <summary>
    /// Defines the <see cref="FooterItems"/> property.
    /// </summary>
    public static readonly StyledProperty<IReadOnlyList<NavigationItem>?> FooterItemsProperty =
        AvaloniaProperty.Register<NavigationView, IReadOnlyList<NavigationItem>?>(nameof(FooterItems));

    /// <summary>
    /// Defines the <see cref="SelectedItem"/> property.
    /// </summary>
    public static readonly StyledProperty<NavigationItem?> SelectedItemProperty =
        AvaloniaProperty.Register<NavigationView, NavigationItem?>(
            nameof(SelectedItem),
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Defines the <see cref="Logo"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> LogoProperty =
        AvaloniaProperty.Register<NavigationView, object?>(nameof(Logo));

    /// <summary>
    /// Defines the <see cref="Orientation"/> property.
    /// </summary>
    public static readonly StyledProperty<NavigationOrientation> OrientationProperty =
        AvaloniaProperty.Register<NavigationView, NavigationOrientation>(nameof(Orientation), NavigationOrientation.Vertical);

    /// <summary>
    /// Defines the <see cref="PaneSize"/> property.
    /// </summary>
    public static readonly StyledProperty<double> PaneSizeProperty =
        AvaloniaProperty.Register<NavigationView, double>(nameof(PaneSize), 90d);

    /// <summary>
    /// Defines the <see cref="DisplayMode"/> property.
    /// </summary>
    public static readonly StyledProperty<NavigationDisplayMode> DisplayModeProperty =
        AvaloniaProperty.Register<NavigationView, NavigationDisplayMode>(nameof(DisplayMode), NavigationDisplayMode.LargeIconWithTitleBelow);

    /// <summary>
    /// The <see cref="ListBox"/> used for main navigation items.
    /// </summary>
    private ListBox? _itemsListBox;

    /// <summary>
    /// The <see cref="ListBox"/> used for footer navigation items.
    /// </summary>
    private ListBox? _footerListBox;

    /// <summary>
    /// Indicates whether a synchronization operation is currently in progress to avoid recursive calls.
    /// </summary>
    private bool _isSyncing;

    /// <summary>
    /// Indicates whether the selection is about to be synchronized because the entries changed.
    /// </summary>
    private bool _isSyncPosted;

    /// <summary>
    /// Gets or sets the main navigation items.
    /// </summary>
    public IReadOnlyList<NavigationItem>? Items
    {
        get => GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    /// <summary>
    /// Gets or sets the footer navigation items.
    /// </summary>
    public IReadOnlyList<NavigationItem>? FooterItems
    {
        get => GetValue(FooterItemsProperty);
        set => SetValue(FooterItemsProperty, value);
    }

    /// <summary>
    /// Gets or sets the currently selected navigation item.
    /// </summary>
    public NavigationItem? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>
    /// Gets or sets the logo content to be displayed in the navigation control.
    /// </summary>
    public object? Logo
    {
        get => GetValue(LogoProperty);
        set => SetValue(LogoProperty, value);
    }

    /// <summary>
    /// Gets or sets the orientation of the navigation control.
    /// </summary>
    public NavigationOrientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Gets or sets the cross-axis extent of the navigation rail — its width when
    /// <see cref="Orientation"/> is vertical, and its maximum height when horizontal. Defaults to 90.
    /// </summary>
    /// <remarks>
    /// The theme gives every <see cref="DisplayMode"/> other than the default a size that fits it. A value set
    /// here wins over the theme's in every mode.
    /// </remarks>
    public double PaneSize
    {
        get => GetValue(PaneSizeProperty);
        set => SetValue(PaneSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets how the entries are drawn: a large or a small icon, with the title below it, beside it, or
    /// as a tooltip. Defaults to <see cref="NavigationDisplayMode.LargeIconWithTitleBelow"/>.
    /// </summary>
    public NavigationDisplayMode DisplayMode
    {
        get => GetValue(DisplayModeProperty);
        set => SetValue(DisplayModeProperty, value);
    }

    /// <summary>
    /// Finds and wires <c>PART_ItemsListBox</c> and <c>PART_FooterListBox</c>,
    /// synchronizes selection state, and applies orientation layout.
    /// </summary>
    /// <param name="e">The template applied event data containing the name scope.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_itemsListBox != null)
        {
            _itemsListBox.SelectionChanged -= OnItemsSelectionChanged;
            _itemsListBox.ContainerPrepared -= OnEntryPrepared;
            _itemsListBox.ItemsView.CollectionChanged -= OnEntriesChanged;
        }

        if (_footerListBox != null)
        {
            _footerListBox.SelectionChanged -= OnFooterSelectionChanged;
            _footerListBox.ContainerPrepared -= OnEntryPrepared;
            _footerListBox.ItemsView.CollectionChanged -= OnEntriesChanged;
        }

        _itemsListBox = e.NameScope.Find<ListBox>("PART_ItemsListBox");
        _footerListBox = e.NameScope.Find<ListBox>("PART_FooterListBox");

        // The application's collections are followed through the lists, which hold them weakly.
        if (_itemsListBox != null)
        {
            _itemsListBox.SelectionChanged += OnItemsSelectionChanged;
            _itemsListBox.ContainerPrepared += OnEntryPrepared;
            _itemsListBox.ItemsView.CollectionChanged += OnEntriesChanged;
        }

        if (_footerListBox != null)
        {
            _footerListBox.SelectionChanged += OnFooterSelectionChanged;
            _footerListBox.ContainerPrepared += OnEntryPrepared;
            _footerListBox.ItemsView.CollectionChanged += OnEntriesChanged;
        }

        SyncListBoxSelection();
        ApplyPresentation();
        ApplySelection();
    }

    /// <summary>
    /// Responds to property changes by synchronizing list box selection and marking the selected entry when
    /// <see cref="SelectedItem"/> changes, or updating the look of the rail and of its entries when
    /// <see cref="Orientation"/> or <see cref="DisplayMode"/> changes.
    /// </summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedItemProperty)
        {
            SyncListBoxSelection();
            ApplySelection();
        }
        else if (change.Property == OrientationProperty || change.Property == DisplayModeProperty)
            ApplyPresentation();
    }

    /// <summary>
    /// Gives an entry the look of the current <see cref="Orientation"/> and <see cref="DisplayMode"/>, and marks
    /// it as selected or not, when it is about to be shown.
    /// </summary>
    /// <param name="sender">The list the entry is in.</param>
    /// <param name="e">The event data.</param>
    private void OnEntryPrepared(object? sender, ContainerPreparedEventArgs e)
    {
        if (sender is not ListBox list || list.ItemsView[e.Index] is not NavigationItem item) return;

        item.ApplyPresentation(Orientation == NavigationOrientation.Horizontal, DisplayMode);
        item.ApplySelection(ReferenceEquals(item, SelectedItem));
    }

    /// <summary>
    /// Highlights <see cref="SelectedItem"/> again when entries were added, removed or replaced: it may have
    /// been selected before it was in the rail.
    /// </summary>
    /// <remarks>
    /// The list adjusts its own selection to the same change, and may not have done so yet. The
    /// synchronization is therefore posted.
    /// </remarks>
    /// <param name="sender">The list's view of the entries.</param>
    /// <param name="e">The event data.</param>
    private void OnEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (_isSyncPosted)
            return;

        _isSyncPosted = true;
        Dispatcher.UIThread.Post(() =>
        {
            _isSyncPosted = false;
            SyncListBoxSelection();
        });
    }

    /// <summary>
    /// Handles the selection change event for the main items ListBox.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The event data.</param>
    private void OnItemsSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing)
            return;

        _isSyncing = true;
        try
        {
            if (_itemsListBox?.SelectedItem is NavigationItem item)
            {
                if (_footerListBox != null)
                    _footerListBox.SelectedItem = null;
                SelectedItem = item;
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }

    /// <summary>
    /// Handles the selection change event for the footer items ListBox.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The event data.</param>
    private void OnFooterSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isSyncing)
            return;

        _isSyncing = true;
        try
        {
            if (_footerListBox?.SelectedItem is NavigationItem item)
            {
                if (_itemsListBox != null)
                    _itemsListBox.SelectedItem = null;
                SelectedItem = item;
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }

    /// <summary>
    /// Updates the pseudo-classes of the rail from the current <see cref="Orientation"/>, and gives every entry
    /// the look of the current <see cref="Orientation"/> and <see cref="DisplayMode"/>.
    /// </summary>
    private void ApplyPresentation()
    {
        bool horizontal = Orientation == NavigationOrientation.Horizontal;

        PseudoClasses.Set(":vertical", !horizontal);
        PseudoClasses.Set(":horizontal", horizontal);

        ApplyPresentation(Items, horizontal);
        ApplyPresentation(FooterItems, horizontal);
    }

    /// <summary>Gives each entry of a collection the look of the rail.</summary>
    /// <param name="items">The entries to update, or <see langword="null"/> to skip.</param>
    /// <param name="horizontal"><see langword="true"/> when the orientation is horizontal.</param>
    private void ApplyPresentation(IReadOnlyList<NavigationItem>? items, bool horizontal)
    {
        if (items == null) return;

        foreach (var item in items)
            item.ApplyPresentation(horizontal, DisplayMode);
    }

    /// <summary>Marks the selected entry, and no other entry of the rail.</summary>
    /// <remarks>
    /// Only the entries the rail holds are touched. The entry that was selected before may have left for
    /// another rail, which has given it a state of its own.
    /// </remarks>
    private void ApplySelection()
    {
        foreach (var item in (Items ?? []).Concat(FooterItems ?? []))
            item.ApplySelection(ReferenceEquals(item, SelectedItem));
    }

    /// <summary>
    /// Synchronizes the selection state between the <see cref="SelectedItem"/> property and the ListBoxes.
    /// </summary>
    private void SyncListBoxSelection()
    {
        if (_isSyncing)
            return;

        _isSyncing = true;
        try
        {
            var selected = SelectedItem;

            if (selected != null && Items != null && Items.Contains(selected))
            {
                if (_itemsListBox != null)
                    _itemsListBox.SelectedItem = selected;
                if (_footerListBox != null)
                    _footerListBox.SelectedItem = null;
            }
            else if (selected != null && FooterItems != null && FooterItems.Contains(selected))
            {
                if (_itemsListBox != null)
                    _itemsListBox.SelectedItem = null;
                if (_footerListBox != null)
                    _footerListBox.SelectedItem = selected;
            }
            else
            {
                if (_itemsListBox != null)
                    _itemsListBox.SelectedItem = null;
                if (_footerListBox != null)
                    _footerListBox.SelectedItem = null;
            }
        }
        finally
        {
            _isSyncing = false;
        }
    }
}
