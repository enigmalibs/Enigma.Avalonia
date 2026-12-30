using System;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Enigma.Avalonia.Desktop.Controls.ContentDialog;

/// <summary>
/// One of the three buttons of a <see cref="ContentDialog"/>: enabled while its own flag is set and its command,
/// if it has one, can execute.
/// </summary>
internal sealed class DialogButton
{
    /// <summary>The dialog.</summary>
    private readonly ContentDialog _dialog;

    /// <summary>The dialog's property holding the button's command.</summary>
    private readonly StyledProperty<ICommand?> _commandProperty;

    /// <summary>The dialog's property holding the button's own flag.</summary>
    private readonly StyledProperty<bool> _isEnabledProperty;

    /// <summary>Enables the buttons of the dialog anew.</summary>
    private readonly Action _updateButtons;

    /// <summary>Closes the dialog with the button's result.</summary>
    private readonly Action _answer;

    /// <summary>Follows the command while the dialog is open.</summary>
    private readonly CommandWatcher _watcher;

    /// <summary>Initializes a new instance of the <see cref="DialogButton"/> class.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <param name="commandProperty">The dialog's property holding the button's command.</param>
    /// <param name="isEnabledProperty">The dialog's property holding the button's own flag.</param>
    /// <param name="updateButtons">Enables the buttons of the dialog anew.</param>
    /// <param name="answer">Closes the dialog with the button's result.</param>
    public DialogButton(
        ContentDialog dialog,
        StyledProperty<ICommand?> commandProperty,
        StyledProperty<bool> isEnabledProperty,
        Action updateButtons,
        Action answer)
    {
        _dialog = dialog;
        _commandProperty = commandProperty;
        _isEnabledProperty = isEnabledProperty;
        _updateButtons = updateButtons;
        _answer = answer;
        _watcher = new CommandWatcher(updateButtons);
    }

    /// <summary>Gets the template part, or <see langword="null"/> when the template has none.</summary>
    public Button? Part { get; private set; }

    /// <summary>Takes the part of a new template in place of the previous one.</summary>
    /// <param name="part">The part, or <see langword="null"/> when the template has none.</param>
    public void Attach(Button? part)
    {
        if (Part is not null)
            Part.Click -= OnClick;

        Part = part;

        if (Part is not null)
            Part.Click += OnClick;
    }

    /// <summary>Enables or disables the button of an open dialog, and follows its command as long as it is open.</summary>
    public void Update()
    {
        _watcher.Watch(_dialog.IsOpen ? _dialog.GetValue(_commandProperty) : null);

        if (_dialog.IsOpen && Part is not null)
            Part.IsEnabled = _dialog.GetValue(_isEnabledProperty) && _watcher.CanExecute;
    }

    /// <summary>Stops watching the command, which may live longer than the dialog's window.</summary>
    public void StopWatching() => _watcher.Watch(null);

    /// <summary>Executes the command and closes the dialog, unless the command refuses to execute.</summary>
    private void OnClick(object? sender, RoutedEventArgs e)
    {
        var command = _dialog.GetValue(_commandProperty);

        // Not every command announces that it can no longer execute.
        if (command?.CanExecute(null) == false)
        {
            _updateButtons();
            return;
        }

        command?.Execute(null);
        _answer();
    }
}
