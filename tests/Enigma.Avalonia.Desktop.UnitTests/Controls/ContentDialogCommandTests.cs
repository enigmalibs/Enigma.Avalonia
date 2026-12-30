using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>A dialog button behaves as any other button does with a command that cannot execute.</summary>
public sealed class ContentDialogCommandTests
{
    /// <summary>The buttons, by their part name.</summary>
    public static TheoryData<string> Parts => ["PART_PrimaryButton", "PART_SecondaryButton", "PART_CloseButton"];

    /// <summary>Opens a dialog whose three buttons share a command.</summary>
    /// <param name="command">The command.</param>
    /// <returns>The dialog, its window and its task.</returns>
    private static (ContentDialog Dialog, Window Window, Task<DialogResult> Result) Open(ICommand command)
    {
        ContentDialog dialog = new()
        {
            PrimaryButtonText = "Yes",
            SecondaryButtonText = "No",
            CloseButtonText = "Cancel",
            PrimaryButtonCommand = command,
            SecondaryButtonCommand = command,
            CloseButtonCommand = command,
        };
        var window = ControlCatalog.Realise(dialog);
        Task<DialogResult> result = dialog.ShowAsync();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        return (dialog, window, result);
    }

    /// <summary>Finds a button of the dialog.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <param name="part">The part name.</param>
    /// <returns>The button.</returns>
    private static Button Find(ContentDialog dialog, string part) =>
        dialog.GetVisualDescendants().OfType<Button>().Single(button => button.Name == part);

    /// <summary>The button follows the command, runs it once it can execute, and then closes the dialog.</summary>
    /// <param name="part">The button under test.</param>
    [AvaloniaTheory]
    [MemberData(nameof(Parts))]
    public void AButton_FollowsItsCommand(string part)
    {
        var canExecute = false;
        var executed = 0;
        RelayCommand command = new(() => executed++, () => canExecute);
        var (dialog, window, result) = Open(command);
        var button = Find(dialog, part);
        Assert.False(button.IsEffectivelyEnabled);

        canExecute = true;
        command.NotifyCanExecuteChanged();
        Assert.True(button.IsEffectivelyEnabled);

        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(1, executed);
        Assert.True(result.IsCompletedSuccessfully);
        window.Close();
    }

    /// <summary>
    /// A command may refuse without having announced it. The click then does nothing: closing the dialog with
    /// an answer would report something as done that was not.
    /// </summary>
    [AvaloniaFact]
    public void AClickTheCommandRefuses_LeavesTheDialogOpen()
    {
        var canExecute = true;
        var executed = 0;
        var (dialog, window, result) = Open(new RelayCommand(() => executed++, () => canExecute));
        var button = Find(dialog, "PART_PrimaryButton");

        canExecute = false;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        Assert.Equal(0, executed);
        Assert.False(result.IsCompleted);
        Assert.True(dialog.IsOpen);
        Assert.False(button.IsEffectivelyEnabled);
        window.Close();
    }

    /// <summary>The flag and the command both have to agree.</summary>
    /// <param name="flag">The value of <see cref="ContentDialog.IsPrimaryButtonEnabled"/>.</param>
    /// <param name="canExecute">Whether the command can execute.</param>
    [AvaloniaTheory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void TheFlagAndTheCommand_AreCombined(bool flag, bool canExecute)
    {
        var (dialog, window, _) = Open(new RelayCommand(() => { }, () => canExecute));

        dialog.IsPrimaryButtonEnabled = flag;

        Assert.Equal(flag && canExecute, Find(dialog, "PART_PrimaryButton").IsEffectivelyEnabled);
        window.Close();
    }

    /// <summary>
    /// A command usually lives longer than the dialog, and its event would keep the dialog alive: the dialog
    /// listens only while it is open in a window.
    /// </summary>
    /// <param name="closeWindow">Whether the window is closed, rather than the dialog.</param>
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ADialogOffScreen_StopsListeningToItsCommands(bool closeWindow)
    {
        CountingCommand command = new();
        var (dialog, window, _) = Open(command);
        Assert.Equal(3, command.Listeners);

        if (closeWindow)
            window.Close();
        else
            await dialog.HideAsync();

        Assert.Equal(0, command.Listeners);
        window.Close();
    }

    /// <summary>A command that counts who listens to it.</summary>
    private sealed class CountingCommand : ICommand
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
}
