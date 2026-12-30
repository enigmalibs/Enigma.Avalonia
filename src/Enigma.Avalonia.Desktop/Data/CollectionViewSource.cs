using System;
using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Collections;

namespace Enigma.Avalonia.Desktop.Data;

/// <summary>
/// An <see cref="AvaloniaObject"/> that wraps a source collection in a <see cref="CollectionView"/>,
/// exposing bindable <see cref="SortDescriptions"/>, <see cref="GroupDescriptions"/>, and a
/// <see cref="Filter"/> event. The <see cref="View"/> property provides the live view for binding.
/// </summary>
public class CollectionViewSource : AvaloniaObject
{
    /// <summary>Defines the <see cref="Source"/> styled property.</summary>
    public static readonly StyledProperty<IEnumerable?> SourceProperty =
        AvaloniaProperty.Register<CollectionViewSource, IEnumerable?>(nameof(Source));

    /// <summary>Defines the <see cref="View"/> direct property.</summary>
    public static readonly DirectProperty<CollectionViewSource, CollectionView?> ViewProperty =
        AvaloniaProperty.RegisterDirect<CollectionViewSource, CollectionView?>(
            nameof(View),
            o => o.View);

    private CollectionView? _view;

    /// <summary>The handlers of <see cref="Filter"/>.</summary>
    private EventHandler<FilterEventArgs>? _filter;

    /// <summary>
    /// Initializes a new instance of <see cref="CollectionViewSource"/> and subscribes to
    /// changes on <see cref="SortDescriptions"/> and <see cref="GroupDescriptions"/>.
    /// </summary>
    public CollectionViewSource()
    {
        SortDescriptions.CollectionChanged += OnSortDescriptionsCollectionChanged;
        GroupDescriptions.CollectionChanged += OnGroupDescriptionsCollectionChanged;
    }

    static CollectionViewSource()
    {
        SourceProperty.Changed.AddClassHandler<CollectionViewSource>((s, _) => s.OnSourceChanged());
    }

    /// <summary>
    /// Raised for each item when the view is refreshed, allowing handlers to accept or reject
    /// individual items by setting <see cref="FilterEventArgs.Accepted"/>. Adding or removing a handler
    /// refreshes the view.
    /// </summary>
    public event EventHandler<FilterEventArgs>? Filter
    {
        add
        {
            _filter += value;
            ApplyFilter();
        }
        remove
        {
            _filter -= value;
            ApplyFilter();
        }
    }

    /// <summary>Gets or sets the source collection to wrap. Changing this property rebuilds the <see cref="View"/>.</summary>
    public IEnumerable? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>
    /// Gets the current <see cref="CollectionView"/> built from <see cref="Source"/>,
    /// or <see langword="null"/> if <see cref="Source"/> is <see langword="null"/>.
    /// </summary>
    public CollectionView? View => _view;

    /// <summary>Gets the list of sort criteria applied to the view.</summary>
    public AvaloniaList<SortDescription> SortDescriptions { get; } = new() { ResetBehavior = ResetBehavior.Remove };

    /// <summary>Gets the list of group descriptions applied to the view.</summary>
    public AvaloniaList<PropertyGroupDescription> GroupDescriptions { get; } = new() { ResetBehavior = ResetBehavior.Remove };

    private void OnSourceChanged()
    {
        _view?.Detach();

        var view = Source is { } source
            ? new CollectionView(source) { SortDescriptions = SortDescriptions, GroupDescriptions = GroupDescriptions, Filter = CreateFilter() }
            : null;

        SetAndRaise(ViewProperty, ref _view, view);
        view?.Refresh();
    }

    /// <summary>Gives the view the current <see cref="Filter"/> handlers, and refreshes it.</summary>
    private void ApplyFilter()
    {
        if (_view is null)
            return;

        _view.Filter = CreateFilter();
        _view.Refresh();
    }

    /// <summary>Wraps the <see cref="Filter"/> handlers in a predicate.</summary>
    /// <returns>The predicate, or <see langword="null"/> when there is no handler.</returns>
    private Predicate<object>? CreateFilter()
    {
        if (_filter is not { } filter)
            return null;

        return item =>
        {
            FilterEventArgs args = new(item);
            filter(this, args);
            return args.Accepted;
        };
    }

    // The two handlers below see every description come and go: the lists report the items of a Clear() as
    // removed (ResetBehavior.Remove), so each description is followed exactly while it is in its list.

    private void OnSortDescriptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (SortDescription desc in e.OldItems)
                desc.DescriptionChanged -= OnDescriptionChanged;
        }

        if (e.NewItems is not null)
        {
            foreach (SortDescription desc in e.NewItems)
                desc.DescriptionChanged += OnDescriptionChanged;
        }

        _view?.Refresh();
    }

    private void OnGroupDescriptionsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (PropertyGroupDescription desc in e.OldItems)
                desc.DescriptionChanged -= OnDescriptionChanged;
        }

        if (e.NewItems is not null)
        {
            foreach (PropertyGroupDescription desc in e.NewItems)
                desc.DescriptionChanged += OnDescriptionChanged;
        }

        _view?.Refresh();
    }

    private void OnDescriptionChanged(object? sender, EventArgs e) => _view?.Refresh();
}
