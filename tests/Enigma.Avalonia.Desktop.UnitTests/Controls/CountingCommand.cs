using System;
using System.Windows.Input;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>A command that can always execute, and counts who listens to it.</summary>
internal sealed class CountingCommand : ICommand
{
    /// <summary>Gets the number of handlers attached to <see cref="CanExecuteChanged"/>.</summary>
    public int Listeners { get; private set; }

    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged
    {
        add => Listeners++;
        remove => Listeners--;
    }

    /// <inheritdoc/>
    public bool CanExecute(object? parameter) => true;

    /// <inheritdoc/>
    public void Execute(object? parameter)
    {
    }
}
