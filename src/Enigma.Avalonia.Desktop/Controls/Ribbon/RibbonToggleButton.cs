using System.Windows.Input;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Enigma.Avalonia.Desktop.Controls.Ribbon;

/// <summary>
/// A ribbon button that toggles between checked and unchecked states and optionally executes a command.
/// Applies the <c>:checked</c> pseudo-class when <see cref="IsChecked"/> is <see langword="true"/>.
/// </summary>
public class RibbonToggleButton : TemplatedControl
{
    /// <summary>Defines the <see cref="Header"/> property.</summary>
    public static readonly StyledProperty<string?> HeaderProperty =
        AvaloniaProperty.Register<RibbonToggleButton, string?>(nameof(Header));

    /// <summary>Defines the <see cref="IconData"/> property.</summary>
    public static readonly StyledProperty<Geometry?> IconDataProperty =
        AvaloniaProperty.Register<RibbonToggleButton, Geometry?>(nameof(IconData));

    /// <summary>Defines the <see cref="IsChecked"/> property.</summary>
    public static readonly StyledProperty<bool> IsCheckedProperty =
        AvaloniaProperty.Register<RibbonToggleButton, bool>(
            nameof(IsChecked),
            defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Defines the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<RibbonToggleButton, ICommand?>(nameof(Command));

    /// <summary>Defines the <see cref="CommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<RibbonToggleButton, object?>(nameof(CommandParameter));

    /// <summary>Follows <see cref="Command"/> while the control is on screen.</summary>
    private readonly CommandWatcher _commandWatcher;

    /// <summary>Initializes a new instance of the <see cref="RibbonToggleButton"/> class.</summary>
    public RibbonToggleButton() => _commandWatcher = new CommandWatcher(UpdateIsEffectivelyEnabled);

    /// <summary>Gets or sets the text label displayed beneath the button icon.</summary>
    public string? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the icon geometry displayed on the button.</summary>
    public Geometry? IconData
    {
        get => GetValue(IconDataProperty);
        set => SetValue(IconDataProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the button is in the checked state.</summary>
    public bool IsChecked
    {
        get => GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Gets or sets the command executed when the button is toggled.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the parameter passed to <see cref="Command"/> when it is executed.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets a value indicating whether the button is enabled: it is not while <see cref="Command"/> cannot execute.</summary>
    protected override bool IsEnabledCore => base.IsEnabledCore && _commandWatcher.CanExecute;

    /// <summary>Starts following <see cref="Command"/>.</summary>
    /// <param name="e">The event data.</param>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        WatchCommand();
    }

    /// <summary>Stops following <see cref="Command"/>, which may live longer than the button.</summary>
    /// <param name="e">The event data.</param>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _commandWatcher.Watch(null);
    }

    /// <summary>Follows the current <see cref="Command"/> and enables or disables the button accordingly.</summary>
    private void WatchCommand()
    {
        if (!this.IsAttachedToVisualTree())
            return;

        _commandWatcher.Watch(Command, CommandParameter);
        UpdateIsEffectivelyEnabled();
    }

    /// <summary>
    /// Updates the <c>:checked</c> pseudo-class when <see cref="IsChecked"/> changes, and follows
    /// <see cref="Command"/> when it or its parameter changes.
    /// </summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsCheckedProperty)
        {
            if (change.GetNewValue<bool>())
                PseudoClasses.Add(":checked");
            else
                PseudoClasses.Remove(":checked");
        }

        if (change.Property == CommandProperty || change.Property == CommandParameterProperty)
            WatchCommand();

        // A press can disable the control, by a command that runs: no release may come to end the press then.
        if (change.Property == IsEffectivelyEnabledProperty && !change.GetNewValue<bool>())
            PseudoClasses.Remove(":pressed");
    }

    /// <summary>Applies the <c>:pressed</c> pseudo-class, toggles <see cref="IsChecked"/>, and executes <see cref="Command"/> on pointer press.</summary>
    /// <remarks>
    /// Only the left button acts (a touch or a pen counts as one). Any other press is left unhandled.
    /// </remarks>
    /// <param name="e">The pointer pressed event data.</param>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        e.Handled = true;

        // Not every command announces that it can no longer execute. The state must not change without it.
        if (Command?.CanExecute(CommandParameter) == false)
        {
            WatchCommand();
            return;
        }

        PseudoClasses.Add(":pressed");
        IsChecked = !IsChecked;

        // Asked again: flipping the state may change the command's answer, or its bound parameter.
        if (Command is { } command && command.CanExecute(CommandParameter))
            command.Execute(CommandParameter);
    }

    /// <summary>Removes the <c>:pressed</c> pseudo-class when the pointer is released.</summary>
    /// <param name="e">The pointer released event data.</param>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        PseudoClasses.Remove(":pressed");
    }

    /// <summary>Removes the <c>:pressed</c> pseudo-class when pointer capture is lost.</summary>
    /// <param name="e">The pointer capture lost event data.</param>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        PseudoClasses.Remove(":pressed");
    }
}
