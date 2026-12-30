using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// Where the keyboard focus goes when a dialog opens and closes. The dialog sits over a focused button, as
/// in an application, and the keys go through the headless platform to whatever has the focus.
/// </summary>
public sealed class ContentDialogFocusTests
{
    /// <summary>A window with a focused button, and a dialog over it.</summary>
    private sealed class Scene : IDisposable
    {
        public Scene(Action<ContentDialog>? configure = null)
        {
            Dialog = new ContentDialog { Title = "Title", PrimaryButtonText = "Yes", SecondaryButtonText = "No", CloseButtonText = "Cancel" };
            configure?.Invoke(Dialog);
            Window = ControlCatalog.Realise(new Panel { Children = { Opener, Dialog } });
            Opener.Focus();
        }

        public Button Opener { get; } = new() { Content = "Open" };

        public ContentDialog Dialog { get; }

        public Window Window { get; }

        /// <summary>Gets what has the focus: a dialog button's part name, "opener", or the element's type.</summary>
        public string? Focused => Window.FocusManager?.GetFocusedElement() switch
        {
            null => null,
            Button button when ReferenceEquals(button, Opener) => "opener",
            Button { Name: { } name } => name,
            { } other => other.GetType().Name,
        };

        public Task<DialogResult> Open()
        {
            var result = Dialog.ShowAsync();
            Dispatcher.UIThread.RunJobs();
            return result;
        }

        public void Press(PhysicalKey key)
        {
            Window.KeyPressQwerty(key, RawInputModifiers.None);
            Window.KeyReleaseQwerty(key, RawInputModifiers.None);
            Dispatcher.UIThread.RunJobs();
        }

        public void Dispose() => Window.Close();
    }

    /// <summary>The main button is the one <c>DefaultButton</c> names, and the primary one by default.</summary>
    /// <param name="defaultButton">The nominated button.</param>
    /// <param name="expected">The template part expected to have the focus.</param>
    [AvaloniaTheory]
    [InlineData(DefaultButton.None, "PART_PrimaryButton")]
    [InlineData(DefaultButton.Primary, "PART_PrimaryButton")]
    [InlineData(DefaultButton.Secondary, "PART_SecondaryButton")]
    [InlineData(DefaultButton.Close, "PART_CloseButton")]
    public void Opening_FocusesTheMainButton(DefaultButton defaultButton, string expected)
    {
        using Scene scene = new(dialog => dialog.DefaultButton = defaultButton);
        Assert.Equal("opener", scene.Focused);

        _ = scene.Open();

        Assert.Equal(expected, scene.Focused);
        var button = scene.Dialog.GetVisualDescendants().OfType<Button>().Single(part => part.Name == expected);
        Assert.Contains(":focus-visible", button.Classes);
    }

    /// <summary>A button that is hidden or disabled cannot be the main one: the next usable button is.</summary>
    [AvaloniaFact]
    public void AnUnusableButton_IsSkipped()
    {
        using (Scene disabled = new(dialog => { dialog.DefaultButton = DefaultButton.Primary; dialog.IsPrimaryButtonEnabled = false; }))
        {
            _ = disabled.Open();
            Assert.Equal("PART_SecondaryButton", disabled.Focused);
        }

        using Scene message = new(dialog => { dialog.PrimaryButtonText = null; dialog.SecondaryButtonText = null; });
        _ = message.Open();
        Assert.Equal("PART_CloseButton", message.Focused);
    }

    /// <summary>Opting out leaves the focus where it was.</summary>
    [AvaloniaFact]
    public void OptingOut_LeavesTheFocusAlone()
    {
        using Scene scene = new(dialog => dialog.FocusMainButton = false);

        _ = scene.Open();

        Assert.Equal("opener", scene.Focused);
    }

    /// <summary>Content that focuses its own field keeps the focus, and gives it back like a button does.</summary>
    /// <param name="focusMainButton">The value of the property.</param>
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void ContentThatTakesTheFocus_KeepsIt(bool focusMainButton)
    {
        TextBox field = new();
        field.Loaded += (_, _) => field.Focus();
        using Scene scene = new(dialog => dialog.FocusMainButton = focusMainButton);
        scene.Dialog.Content = field;

        _ = scene.Open();
        Assert.True(field.IsFocused);

        scene.Press(PhysicalKey.Escape);
        Assert.False(scene.Dialog.IsOpen);
        Assert.Equal("opener", scene.Focused);
    }

    /// <summary>Enter presses the main button of a dialog that has just opened, and nothing behind it.</summary>
    [AvaloniaFact]
    public async Task Enter_PressesTheMainButton()
    {
        using Scene scene = new();
        var pressedBehind = 0;
        scene.Opener.Click += (_, _) => pressedBehind++;

        var result = scene.Open();
        scene.Press(PhysicalKey.Enter);

        Assert.True(result.IsCompleted);
        Assert.Equal(DialogResult.Primary, await result);
        Assert.Equal(0, pressedBehind);
        Assert.Equal("opener", scene.Focused);
    }

    /// <summary>Escape closes a dialog that has just opened, and the focus goes back.</summary>
    [AvaloniaFact]
    public async Task Escape_ClosesTheDialogAndRestoresTheFocus()
    {
        using Scene scene = new();

        var result = scene.Open();
        scene.Press(PhysicalKey.Escape);

        Assert.True(result.IsCompleted);
        Assert.Equal(DialogResult.None, await result);
        Assert.Equal("opener", scene.Focused);
    }

    /// <summary>
    /// The usual wiring: the button that opens the dialog runs an asynchronous command, so it is disabled
    /// until the dialog has closed. It gets the focus back all the same.
    /// </summary>
    [AvaloniaFact]
    public void AnOpenerDisabledByItsOwnCommand_GetsTheFocusBack()
    {
        using Scene scene = new();
        scene.Opener.Command = new AsyncRelayCommand(() => scene.Dialog.ShowAsync());

        scene.Press(PhysicalKey.Enter);
        Assert.True(scene.Dialog.IsOpen);
        Assert.False(scene.Opener.IsEffectivelyEnabled);
        Assert.Equal("PART_PrimaryButton", scene.Focused);

        scene.Press(PhysicalKey.Escape);
        Assert.True(scene.Opener.IsEffectivelyEnabled);
        Assert.Equal("opener", scene.Focused);
    }

    /// <summary>Two dialogs in a row on one host: the focus goes back only after the second one.</summary>
    [AvaloniaFact]
    public void ChainedDialogs_RestoreTheFocusAfterTheLastOne()
    {
        using Scene scene = new();
        scene.Opener.Command = new AsyncRelayCommand(async () =>
        {
            await scene.Dialog.ShowAsync();
            scene.Dialog.DefaultButton = DefaultButton.Close;
            await scene.Dialog.ShowAsync();
        });

        scene.Press(PhysicalKey.Enter);
        scene.Press(PhysicalKey.Enter);
        Assert.True(scene.Dialog.IsOpen);
        Assert.Equal("PART_CloseButton", scene.Focused);

        scene.Press(PhysicalKey.Enter);
        Assert.False(scene.Dialog.IsOpen);
        Assert.Equal("opener", scene.Focused);
    }

    /// <summary>An application that moves the focus once the dialog has closed is not overruled.</summary>
    [AvaloniaFact]
    public void FocusMovedByTheApplicationOnClose_IsLeftAlone()
    {
        using Scene scene = new();
        TextBox field = new();
        ((Panel)scene.Window.Content!).Children.Insert(0, field); // Never null: the scene has just set it.
        scene.Dialog.Closed += (_, _) => field.Focus();

        _ = scene.Open();
        scene.Press(PhysicalKey.Enter);

        Assert.True(field.IsFocused);
    }

    /// <summary>A dialog declared open in XAML focuses its main button once it is in the window.</summary>
    [AvaloniaFact]
    public void ADialogAddedOpen_FocusesItsMainButton()
    {
        ContentDialog dialog = new() { IsOpen = true, PrimaryButtonText = "Yes" };
        var window = ControlCatalog.Realise(new Panel { Children = { dialog } });

        try
        {
            Assert.Equal("PART_PrimaryButton", (window.FocusManager?.GetFocusedElement() as Button)?.Name);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>After its template is applied again, the dialog focuses and presses the new buttons.</summary>
    [AvaloniaFact]
    public async Task ATemplateAppliedAgain_UsesTheNewButtons()
    {
        using Scene scene = new();
        _ = scene.Open();
        var first = scene.Window.FocusManager?.GetFocusedElement();

        // While the dialog is open: a template is only applied to a control that is on screen.
        var template = scene.Dialog.Template;
        scene.Dialog.Template = null;
        Dispatcher.UIThread.RunJobs();
        scene.Dialog.Template = template;
        Dispatcher.UIThread.RunJobs();
        await scene.Dialog.HideAsync();

        var result = scene.Open();
        Assert.Equal("PART_PrimaryButton", scene.Focused);
        Assert.NotSame(first, scene.Window.FocusManager?.GetFocusedElement());

        scene.Press(PhysicalKey.Enter);
        Assert.Equal(DialogResult.Primary, await result);
    }
}
