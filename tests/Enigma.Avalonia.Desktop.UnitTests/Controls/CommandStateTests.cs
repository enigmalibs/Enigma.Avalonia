using System;
using System.Linq;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls;
using Enigma.Avalonia.Desktop.Controls.Ribbon;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The controls that run a command are disabled while it cannot execute, as a button is, and every control
/// that can be disabled looks it.
/// </summary>
public sealed class CommandStateTests
{
    /// <summary>The controls that run a command.</summary>
    public static TheoryData<Type> CommandControls =>
        [typeof(RibbonButton), typeof(RibbonToggleButton), typeof(SettingsCard)];

    /// <summary>The controls with a disabled look, and the part that is dimmed.</summary>
    public static TheoryData<Type, string> DimmedParts => new()
    {
        { typeof(RibbonButton), "PART_Root" },
        { typeof(RibbonToggleButton), "PART_Root" },
        { typeof(RibbonDropDownButton), "PART_Root" },
        { typeof(SettingsCard), "PART_Chevron" },
        { typeof(SettingsCardExpander), "PART_Header" },
    };

    /// <summary>Creates a control that runs a command.</summary>
    /// <param name="type">The control's type.</param>
    /// <param name="command">The command.</param>
    /// <param name="parameter">The command's parameter.</param>
    /// <returns>The control, at its natural size.</returns>
    private static Control Create(Type type, ICommand command, object? parameter = null)
    {
        Control control = type == typeof(RibbonButton)
            ? new RibbonButton { Header = "Save", Command = command, CommandParameter = parameter }
            : type == typeof(RibbonToggleButton)
                ? new RibbonToggleButton { Header = "Bold", Command = command, CommandParameter = parameter }
                : new SettingsCard { Header = "Language", Command = command, CommandParameter = parameter };
        control.HorizontalAlignment = HorizontalAlignment.Left;
        control.VerticalAlignment = VerticalAlignment.Top;
        return control;
    }

    /// <summary>Presses the left button in the middle of a control, and optionally releases it.</summary>
    /// <param name="window">The window.</param>
    /// <param name="control">The control.</param>
    /// <param name="release">Whether to release the button.</param>
    private static void Press(Window window, Control control, bool release = true)
    {
        Point point = new(control.Bounds.Width / 2, control.Bounds.Height / 2);
        window.MouseDown(point, MouseButton.Left);

        if (release)
            window.MouseUp(point, MouseButton.Left);
    }

    /// <summary>A control follows what its command announces.</summary>
    /// <param name="type">The control under test.</param>
    [AvaloniaTheory]
    [MemberData(nameof(CommandControls))]
    public void AControl_FollowsItsCommand(Type type)
    {
        var canExecute = false;
        RelayCommand command = new(() => { }, () => canExecute);
        var control = Create(type, command);
        var window = ControlCatalog.Realise(control);
        Assert.False(control.IsEffectivelyEnabled);
        Assert.Contains(":disabled", control.Classes);

        canExecute = true;
        command.NotifyCanExecuteChanged();
        Assert.True(control.IsEffectivelyEnabled);

        canExecute = false;
        command.NotifyCanExecuteChanged();
        Assert.False(control.IsEffectivelyEnabled);
        window.Close();
    }

    /// <summary>The command is asked about the parameter it would be given.</summary>
    /// <param name="type">The control under test.</param>
    [AvaloniaTheory]
    [MemberData(nameof(CommandControls))]
    public void AControl_AsksAgainWhenTheParameterChanges(Type type)
    {
        RelayCommand<string> command = new(_ => { }, parameter => parameter == "yes");
        var control = Create(type, command, "no");
        var window = ControlCatalog.Realise(control);
        Assert.False(control.IsEffectivelyEnabled);

        var property = AvaloniaPropertyRegistry.Instance.GetRegistered(type).Single(p => p.Name == "CommandParameter");
        control.SetValue(property, "yes");

        Assert.True(control.IsEffectivelyEnabled);
        window.Close();
    }

    /// <summary>Taking the command away gives the control back its own state.</summary>
    /// <param name="type">The control under test.</param>
    [AvaloniaTheory]
    [MemberData(nameof(CommandControls))]
    public void AControl_IsEnabledWithoutACommand(Type type)
    {
        var control = Create(type, new RelayCommand(() => { }, () => false));
        var window = ControlCatalog.Realise(control);

        var property = AvaloniaPropertyRegistry.Instance.GetRegistered(type).Single(p => p.Name == "Command");
        control.SetValue(property, null);
        Assert.True(control.IsEffectivelyEnabled);

        control.IsEnabled = false;
        Assert.False(control.IsEffectivelyEnabled);
        window.Close();
    }

    /// <summary>
    /// A command that disables itself while it runs, as an asynchronous one does, must not leave the control
    /// looking pressed: a disabled control is not told that the button was released.
    /// </summary>
    /// <param name="type">The control under test.</param>
    [AvaloniaTheory]
    [MemberData(nameof(CommandControls))]
    public void ACommandThatDisablesItself_EndsThePress(Type type)
    {
        var canExecute = true;
        RelayCommand? command = null;
        command = new RelayCommand(
            () =>
            {
                canExecute = false;
                command?.NotifyCanExecuteChanged();
            },
            () => canExecute);
        var control = Create(type, command);
        var window = ControlCatalog.Realise(control);

        Press(window, control);

        Assert.False(control.IsEffectivelyEnabled);
        Assert.DoesNotContain(":pressed", control.Classes);
        window.Close();
    }

    /// <summary>
    /// A command usually lives longer than the page, and its event would keep the page alive: a control
    /// listens only while it is on screen, and listens again when it comes back.
    /// </summary>
    /// <param name="type">The control under test.</param>
    [AvaloniaTheory]
    [MemberData(nameof(CommandControls))]
    public void AControlOffScreen_StopsListening(Type type)
    {
        CountingCommand command = new();
        var control = Create(type, command);
        Assert.Equal(0, command.Listeners);
        var window = ControlCatalog.Realise(control);
        Assert.Equal(1, command.Listeners);

        window.Content = null;
        Assert.Equal(0, command.Listeners);

        window.Content = control;
        Assert.Equal(1, command.Listeners);
        window.Close();
    }

    /// <summary>
    /// A toggle shows the result of its command. When the command refuses without having announced it, the
    /// toggle keeps its state and is disabled from then on.
    /// </summary>
    [AvaloniaFact]
    public void AToggleWhoseCommandRefuses_DoesNotFlip()
    {
        var canExecute = true;
        var executed = 0;
        RibbonToggleButton toggle = (RibbonToggleButton)Create(
            typeof(RibbonToggleButton), new RelayCommand(() => executed++, () => canExecute));
        var window = ControlCatalog.Realise(toggle);
        canExecute = false;

        Press(window, toggle, release: false);

        Assert.False(toggle.IsChecked);
        Assert.Equal(0, executed);
        Assert.False(toggle.IsEffectivelyEnabled);
        Assert.DoesNotContain(":pressed", toggle.Classes);
        window.Close();
    }

    /// <summary>A card with content never runs its command, so the command has no say in the card's state.</summary>
    [AvaloniaFact]
    public void ACardWithContent_IgnoresItsCommand()
    {
        SettingsCard card = new()
        {
            Header = "Theme",
            Content = new ComboBox(),
            Command = new RelayCommand(() => { }, () => false),
        };
        var window = ControlCatalog.Realise(card);
        Assert.True(card.IsEffectivelyEnabled);

        card.Content = null;
        Assert.False(card.IsEffectivelyEnabled);
        window.Close();
    }

    /// <summary>A disabled control is dimmed, and an enabled one is not.</summary>
    /// <param name="type">The control under test.</param>
    /// <param name="part">The part that is dimmed.</param>
    [AvaloniaTheory]
    [MemberData(nameof(DimmedParts))]
    public void ADisabledControl_IsDimmed(Type type, string part)
    {
        var control = (Control)Activator.CreateInstance(type)!; // Never null: only Nullable<T> yields null.
        var window = ControlCatalog.Realise(control);
        var dimmed = control.GetVisualDescendants().OfType<Control>().Single(child => child.Name == part);
        Assert.Equal(1.0, dimmed.Opacity);

        control.IsEnabled = false;

        Assert.Equal(0.5, dimmed.Opacity);
        window.Close();
    }

    /// <summary>
    /// The control inside a disabled card has a disabled look of its own. Dimming the card around it would
    /// fade it twice.
    /// </summary>
    [AvaloniaFact]
    public void ADisabledCard_LeavesItsContentToDimItself()
    {
        Button content = new() { Content = "Change" };
        SettingsCard card = new() { Header = "Theme", Content = content, IsEnabled = false };
        var window = ControlCatalog.Realise(card);

        Assert.False(content.IsEffectivelyEnabled);
        Assert.All(
            content.GetVisualAncestors().TakeWhile(ancestor => ancestor != card),
            ancestor => Assert.Equal(1.0, ancestor.Opacity));
        window.Close();
    }
}
