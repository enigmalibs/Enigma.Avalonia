using System;
using System.Windows.Input;

namespace Enigma.Avalonia.Desktop.Controls;

/// <summary>Follows whether a control's command can execute.</summary>
/// <remarks>
/// A command often outlives the control, and its event keeps the control alive. The control therefore watches
/// its command only while it is on screen, and watches <see langword="null"/> otherwise.
/// </remarks>
/// <param name="onChanged">Called when the watched command reports that its state may have changed.</param>
internal sealed class CommandWatcher(Action onChanged)
{
    /// <summary>The command being watched, or <see langword="null"/>.</summary>
    private ICommand? _command;

    /// <summary>Watches a command in place of the previous one.</summary>
    /// <param name="command">The command, or <see langword="null"/> to stop watching.</param>
    public void Watch(ICommand? command)
    {
        if (ReferenceEquals(command, _command))
            return;

        if (_command is not null)
            _command.CanExecuteChanged -= OnCanExecuteChanged;

        _command = command;

        if (_command is not null)
            _command.CanExecuteChanged += OnCanExecuteChanged;
    }

    /// <summary>Passes the event on.</summary>
    private void OnCanExecuteChanged(object? sender, EventArgs e) => onChanged();
}
