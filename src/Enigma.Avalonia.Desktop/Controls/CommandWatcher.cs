using System;
using System.Windows.Input;

namespace Enigma.Avalonia.Desktop.Controls;

/// <summary>Follows whether a control's command can execute.</summary>
/// <remarks>
/// A command often outlives the control, and its event keeps the control alive. The control therefore watches
/// its command only while it is on screen, and watches <see langword="null"/> otherwise.
/// </remarks>
/// <param name="onChanged">Called when the watched command reports that its state may have changed, after <see cref="CanExecute"/> was updated.</param>
internal sealed class CommandWatcher(Action onChanged)
{
    /// <summary>The command being watched, or <see langword="null"/>.</summary>
    private ICommand? _command;

    /// <summary>The parameter the command is executed with.</summary>
    private object? _parameter;

    /// <summary>
    /// Gets a value indicating whether the watched command can execute. It is <see langword="true"/> when
    /// there is no command: a control without one works on its own.
    /// </summary>
    public bool CanExecute { get; private set; } = true;

    /// <summary>Watches a command in place of the previous one, and updates <see cref="CanExecute"/>.</summary>
    /// <param name="command">The command, or <see langword="null"/> to stop watching.</param>
    /// <param name="parameter">The parameter the command is executed with.</param>
    public void Watch(ICommand? command, object? parameter = null)
    {
        if (!ReferenceEquals(command, _command))
        {
            if (_command is not null)
                _command.CanExecuteChanged -= OnCanExecuteChanged;

            _command = command;

            if (_command is not null)
                _command.CanExecuteChanged += OnCanExecuteChanged;
        }

        _parameter = parameter;
        CanExecute = _command?.CanExecute(_parameter) ?? true;
    }

    /// <summary>Updates <see cref="CanExecute"/> and passes the event on.</summary>
    private void OnCanExecuteChanged(object? sender, EventArgs e)
    {
        CanExecute = _command?.CanExecute(_parameter) ?? true;
        onChanged();
    }
}
