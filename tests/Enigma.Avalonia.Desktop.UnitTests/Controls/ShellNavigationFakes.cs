using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// A navigation service that opens a page the moment an entry is selected, and counts who listens to it:
/// what a shell window must let go of is then a number.
/// </summary>
internal sealed class CountingNavigationService : INavigationService, INotifyPropertyChanged
{
    /// <summary>The handlers listening to property changes.</summary>
    private PropertyChangedEventHandler? _propertyChanged;

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged
    {
        add
        {
            _propertyChanged += value;
            Listeners++;
        }
        remove
        {
            _propertyChanged -= value;
            Listeners--;
        }
    }

    /// <inheritdoc />
    public event EventHandler<NavigationFailedEventArgs>? NavigationFailed
    {
        add { }
        remove { }
    }

    /// <summary>Gets the number of handlers listening to property changes.</summary>
    public int Listeners { get; private set; }

    /// <inheritdoc />
    public Control? CurrentPage
    {
        get;
        private set
        {
            field = value;
            _propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPage)));
        }
    }

    /// <inheritdoc />
    public ObservableCollection<NavigationItem> Items { get; } = [];

    /// <inheritdoc />
    public ObservableCollection<NavigationItem> FooterItems { get; } = [];

    /// <inheritdoc />
    public NavigationItem? SelectedItem
    {
        get;
        set
        {
            if (ReferenceEquals(field, value)) return;

            field = value;
            _propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedItem)));
            if (value is not null) CurrentPage = PageFactory(value);
        }
    }

    /// <inheritdoc />
    public Func<NavigationItem, Control> PageFactory { get; set; } = item => new TextBlock { Text = item.Header };

    /// <summary>Adds an entry to the rail.</summary>
    /// <param name="header">The entry's title.</param>
    /// <param name="footer"><see langword="true"/> to add it to the footer entries.</param>
    /// <returns>The entry.</returns>
    public NavigationItem Add(string header, bool footer = false)
    {
        NavigationItem item = new() { Header = header };
        (footer ? FooterItems : Items).Add(item);
        return item;
    }

    /// <inheritdoc />
    public Task NavigateToAsync(Control page, object? parameter = null)
    {
        CurrentPage = page;
        return Task.CompletedTask;
    }
}

/// <summary>A navigation service that never says when it changes: a shell window cannot follow it.</summary>
internal sealed class SilentNavigationService : INavigationService
{
    /// <inheritdoc />
    public event EventHandler<NavigationFailedEventArgs>? NavigationFailed
    {
        add { }
        remove { }
    }

    /// <inheritdoc />
    public Control? CurrentPage => null;

    /// <inheritdoc />
    public ObservableCollection<NavigationItem> Items { get; } = [];

    /// <inheritdoc />
    public ObservableCollection<NavigationItem> FooterItems { get; } = [];

    /// <inheritdoc />
    public NavigationItem? SelectedItem { get; set; }

    /// <inheritdoc />
    public Func<NavigationItem, Control> PageFactory { get; set; } = _ => new TextBlock();

    /// <inheritdoc />
    public Task NavigateToAsync(Control page, object? parameter = null) => Task.CompletedTask;
}
