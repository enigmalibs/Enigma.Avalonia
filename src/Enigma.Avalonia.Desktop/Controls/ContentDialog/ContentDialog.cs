using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace Enigma.Avalonia.Desktop.Controls.ContentDialog;

/// <summary>
/// A modal dialog overlay that presents a title, content, and up to three action buttons.
/// Use <see cref="ShowAsync"/> to open the dialog and await a <see cref="DialogResult"/>.
/// </summary>
public class ContentDialog : ContentControl
{
    /// <summary>The <c>PART_Overlay</c> border used to detect clicks outside the dialog card, closing it with <see cref="DialogResult.None"/>.</summary>
    private Border? _overlayPart;

    /// <summary>The <c>PART_PrimaryButton</c> template part.</summary>
    private Button? _primaryButton;

    /// <summary>The <c>PART_SecondaryButton</c> template part.</summary>
    private Button? _secondaryButton;

    /// <summary>The <c>PART_CloseButton</c> template part.</summary>
    private Button? _closeButton;

    /// <summary>The element that had the focus before the dialog opened, until it gets it back.</summary>
    private IInputElement? _previousFocus;

    /// <summary>How <see cref="_previousFocus"/> had been focused, so that a visible focus comes back visible.</summary>
    private NavigationMethod _previousFocusMethod;

    /// <summary>Follows <see cref="PrimaryButtonCommand"/> while the dialog is open.</summary>
    private readonly CommandWatcher _primaryCommandWatcher;

    /// <summary>Follows <see cref="SecondaryButtonCommand"/> while the dialog is open.</summary>
    private readonly CommandWatcher _secondaryCommandWatcher;

    /// <summary>Follows <see cref="CloseButtonCommand"/> while the dialog is open.</summary>
    private readonly CommandWatcher _closeCommandWatcher;

    /// <summary>What <see cref="ShowAsync"/> awaits, or <see langword="null"/> when nobody awaits the dialog.</summary>
    private TaskCompletionSource<DialogResult>? _answer;

    /// <summary>Whether <see cref="CloseDialog"/> is the one closing the dialog.</summary>
    private bool _isAnswering;

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<ContentDialog, string?>(nameof(Title));

    /// <summary>Defines the <see cref="PrimaryButtonText"/> property.</summary>
    public static readonly StyledProperty<string?> PrimaryButtonTextProperty =
        AvaloniaProperty.Register<ContentDialog, string?>(nameof(PrimaryButtonText));

    /// <summary>Defines the <see cref="SecondaryButtonText"/> property.</summary>
    public static readonly StyledProperty<string?> SecondaryButtonTextProperty =
        AvaloniaProperty.Register<ContentDialog, string?>(nameof(SecondaryButtonText));

    /// <summary>Defines the <see cref="CloseButtonText"/> property.</summary>
    public static readonly StyledProperty<string?> CloseButtonTextProperty =
        AvaloniaProperty.Register<ContentDialog, string?>(nameof(CloseButtonText));

    /// <summary>Defines the <see cref="PrimaryButtonCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> PrimaryButtonCommandProperty =
        AvaloniaProperty.Register<ContentDialog, ICommand?>(nameof(PrimaryButtonCommand));

    /// <summary>Defines the <see cref="SecondaryButtonCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> SecondaryButtonCommandProperty =
        AvaloniaProperty.Register<ContentDialog, ICommand?>(nameof(SecondaryButtonCommand));

    /// <summary>Defines the <see cref="CloseButtonCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CloseButtonCommandProperty =
        AvaloniaProperty.Register<ContentDialog, ICommand?>(nameof(CloseButtonCommand));

    /// <summary>Defines the <see cref="IsPrimaryButtonEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsPrimaryButtonEnabledProperty =
        AvaloniaProperty.Register<ContentDialog, bool>(nameof(IsPrimaryButtonEnabled), true);

    /// <summary>Defines the <see cref="IsSecondaryButtonEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsSecondaryButtonEnabledProperty =
        AvaloniaProperty.Register<ContentDialog, bool>(nameof(IsSecondaryButtonEnabled), true);

    /// <summary>Defines the <see cref="IsCloseButtonEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsCloseButtonEnabledProperty =
        AvaloniaProperty.Register<ContentDialog, bool>(nameof(IsCloseButtonEnabled), true);

    /// <summary>Defines the <see cref="DefaultButton"/> property.</summary>
    public static readonly StyledProperty<DefaultButton> DefaultButtonProperty =
        AvaloniaProperty.Register<ContentDialog, DefaultButton>(nameof(DefaultButton), DefaultButton.None);

    /// <summary>Defines the <see cref="FocusMainButton"/> property.</summary>
    public static readonly StyledProperty<bool> FocusMainButtonProperty =
        AvaloniaProperty.Register<ContentDialog, bool>(nameof(FocusMainButton), true);

    /// <summary>Defines the <see cref="IsOpen"/> property.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<ContentDialog, bool>(nameof(IsOpen), false);

    /// <summary>Defines the <see cref="OverlayBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> OverlayBrushProperty =
        AvaloniaProperty.Register<ContentDialog, IBrush?>(
            nameof(OverlayBrush),
            new SolidColorBrush(Color.FromArgb(77, 0, 0, 0)));

    /// <summary>Defines the <see cref="DialogResult"/> property.</summary>
    public static readonly StyledProperty<DialogResult> DialogResultProperty =
        AvaloniaProperty.Register<ContentDialog, DialogResult>(nameof(DialogResult), DialogResult.None);

    /// <summary>Defines the <see cref="IconData"/> property.</summary>
    public static readonly StyledProperty<Geometry?> IconDataProperty =
        AvaloniaProperty.Register<ContentDialog, Geometry?>(nameof(IconData));

    /// <summary>Defines the <see cref="IconBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> IconBrushProperty =
        AvaloniaProperty.Register<ContentDialog, IBrush?>(nameof(IconBrush));

    /// <summary>Defines the <see cref="DialogWidth"/> property.</summary>
    public static readonly StyledProperty<double> DialogWidthProperty =
        AvaloniaProperty.Register<ContentDialog, double>(nameof(DialogWidth), double.NaN);

    /// <summary>Defines the <see cref="DialogHeight"/> property.</summary>
    public static readonly StyledProperty<double> DialogHeightProperty =
        AvaloniaProperty.Register<ContentDialog, double>(nameof(DialogHeight), double.NaN);

    /// <summary>Defines the <see cref="DialogMinWidth"/> property.</summary>
    public static readonly StyledProperty<double> DialogMinWidthProperty =
        AvaloniaProperty.Register<ContentDialog, double>(nameof(DialogMinWidth), 320);

    /// <summary>Defines the <see cref="DialogMaxWidth"/> property.</summary>
    public static readonly StyledProperty<double> DialogMaxWidthProperty =
        AvaloniaProperty.Register<ContentDialog, double>(nameof(DialogMaxWidth), 600);

    /// <summary>Defines the <see cref="DialogMinHeight"/> property.</summary>
    public static readonly StyledProperty<double> DialogMinHeightProperty =
        AvaloniaProperty.Register<ContentDialog, double>(nameof(DialogMinHeight), 0);

    /// <summary>Defines the <see cref="DialogMaxHeight"/> property.</summary>
    public static readonly StyledProperty<double> DialogMaxHeightProperty =
        AvaloniaProperty.Register<ContentDialog, double>(nameof(DialogMaxHeight), double.PositiveInfinity);

    /// <summary>Gets or sets the dialog title.</summary>
    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the text label for the primary action button.</summary>
    public string? PrimaryButtonText
    {
        get => GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text label for the secondary action button.</summary>
    public string? SecondaryButtonText
    {
        get => GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text label for the close button.</summary>
    public string? CloseButtonText
    {
        get => GetValue(CloseButtonTextProperty);
        set => SetValue(CloseButtonTextProperty, value);
    }

    /// <summary>Gets or sets the command executed when the primary button is clicked.</summary>
    public ICommand? PrimaryButtonCommand
    {
        get => GetValue(PrimaryButtonCommandProperty);
        set => SetValue(PrimaryButtonCommandProperty, value);
    }

    /// <summary>Gets or sets the command executed when the secondary button is clicked.</summary>
    public ICommand? SecondaryButtonCommand
    {
        get => GetValue(SecondaryButtonCommandProperty);
        set => SetValue(SecondaryButtonCommandProperty, value);
    }

    /// <summary>Gets or sets the command executed when the close button is clicked.</summary>
    public ICommand? CloseButtonCommand
    {
        get => GetValue(CloseButtonCommandProperty);
        set => SetValue(CloseButtonCommandProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the primary button is enabled.</summary>
    public bool IsPrimaryButtonEnabled
    {
        get => GetValue(IsPrimaryButtonEnabledProperty);
        set => SetValue(IsPrimaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the secondary button is enabled.</summary>
    public bool IsSecondaryButtonEnabled
    {
        get => GetValue(IsSecondaryButtonEnabledProperty);
        set => SetValue(IsSecondaryButtonEnabledProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the close button is enabled.</summary>
    public bool IsCloseButtonEnabled
    {
        get => GetValue(IsCloseButtonEnabledProperty);
        set => SetValue(IsCloseButtonEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets which button is the dialog's main one: the one <see cref="FocusMainButton"/> focuses.
    /// </summary>
    /// <remarks>
    /// With <c>None</c>, or when that button is hidden or disabled, the main button is the first usable one
    /// of primary, secondary and close. It does not change how the buttons look.
    /// </remarks>
    public DefaultButton DefaultButton
    {
        get => GetValue(DefaultButtonProperty);
        set => SetValue(DefaultButtonProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the main button (see <see cref="DefaultButton"/>) gets the
    /// keyboard focus when the dialog opens, so that <c>Enter</c> presses it and <c>Escape</c> closes the
    /// dialog. Defaults to <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Content that takes the focus itself keeps it. When the dialog closes with the focus inside it, the
    /// element that had the focus before gets it back, whatever the value of this property.
    /// </remarks>
    public bool FocusMainButton
    {
        get => GetValue(FocusMainButtonProperty);
        set => SetValue(FocusMainButtonProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the dialog is currently visible.</summary>
    public bool IsOpen
    {
        get => GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Gets or sets the brush used to tint the background overlay behind the dialog.</summary>
    public IBrush? OverlayBrush
    {
        get => GetValue(OverlayBrushProperty);
        set => SetValue(OverlayBrushProperty, value);
    }

    /// <summary>Gets or sets the result of the last user interaction with the dialog.</summary>
    public DialogResult DialogResult
    {
        get => GetValue(DialogResultProperty);
        set => SetValue(DialogResultProperty, value);
    }

    /// <summary>Gets or sets the icon geometry displayed in the dialog title area.</summary>
    public Geometry? IconData
    {
        get => GetValue(IconDataProperty);
        set => SetValue(IconDataProperty, value);
    }

    /// <summary>Gets or sets the brush used to paint the dialog icon.</summary>
    public IBrush? IconBrush
    {
        get => GetValue(IconBrushProperty);
        set => SetValue(IconBrushProperty, value);
    }

    /// <summary>Gets or sets an explicit width for the dialog card. Defaults to <see cref="double.NaN"/> (auto-size to content, bounded by <see cref="DialogMinWidth"/>/<see cref="DialogMaxWidth"/>).</summary>
    public double DialogWidth
    {
        get => GetValue(DialogWidthProperty);
        set => SetValue(DialogWidthProperty, value);
    }

    /// <summary>Gets or sets an explicit height for the dialog card. Defaults to <see cref="double.NaN"/> (auto-size to content, bounded by <see cref="DialogMinHeight"/>/<see cref="DialogMaxHeight"/>).</summary>
    public double DialogHeight
    {
        get => GetValue(DialogHeightProperty);
        set => SetValue(DialogHeightProperty, value);
    }

    /// <summary>Gets or sets the minimum width of the dialog card. Defaults to 320.</summary>
    public double DialogMinWidth
    {
        get => GetValue(DialogMinWidthProperty);
        set => SetValue(DialogMinWidthProperty, value);
    }

    /// <summary>Gets or sets the maximum width of the dialog card. Defaults to 600; raise it to allow wider content.</summary>
    public double DialogMaxWidth
    {
        get => GetValue(DialogMaxWidthProperty);
        set => SetValue(DialogMaxWidthProperty, value);
    }

    /// <summary>Gets or sets the minimum height of the dialog card. Defaults to 0.</summary>
    public double DialogMinHeight
    {
        get => GetValue(DialogMinHeightProperty);
        set => SetValue(DialogMinHeightProperty, value);
    }

    /// <summary>Gets or sets the maximum height of the dialog card. Defaults to unbounded; set it to make tall content scroll within the card.</summary>
    public double DialogMaxHeight
    {
        get => GetValue(DialogMaxHeightProperty);
        set => SetValue(DialogMaxHeightProperty, value);
    }

    /// <summary>
    /// Raised once each time the dialog closes, with the <see cref="DialogResult"/> indicating which button was
    /// pressed. Setting <see cref="IsOpen"/> to <see langword="false"/> reports <see cref="DialogResult.None"/>,
    /// once the property change has been processed.
    /// </summary>
    public event EventHandler<DialogResult>? Closed;

    /// <summary>Initializes a new instance of the <see cref="ContentDialog"/> class.</summary>
    public ContentDialog()
    {
        _primaryCommandWatcher = new CommandWatcher(UpdateButtons);
        _secondaryCommandWatcher = new CommandWatcher(UpdateButtons);
        _closeCommandWatcher = new CommandWatcher(UpdateButtons);
    }

    /// <summary>
    /// Finds template parts for the overlay and all three buttons, and wires click and pointer handlers.
    /// </summary>
    /// <param name="e">The template applied event data.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        // The template can be applied more than once: drop the previous parts' handlers first.
        if (_overlayPart is not null) _overlayPart.PointerPressed -= OnOverlayPointerPressed;
        if (_primaryButton is not null) _primaryButton.Click -= OnPrimaryButtonClick;
        if (_secondaryButton is not null) _secondaryButton.Click -= OnSecondaryButtonClick;
        if (_closeButton is not null) _closeButton.Click -= OnCloseButtonClick;

        _overlayPart = e.NameScope.Find<Border>("PART_Overlay");
        _primaryButton = e.NameScope.Find<Button>("PART_PrimaryButton");
        _secondaryButton = e.NameScope.Find<Button>("PART_SecondaryButton");
        _closeButton = e.NameScope.Find<Button>("PART_CloseButton");

        if (_overlayPart is not null) _overlayPart.PointerPressed += OnOverlayPointerPressed;
        if (_primaryButton is not null) _primaryButton.Click += OnPrimaryButtonClick;
        if (_secondaryButton is not null) _secondaryButton.Click += OnSecondaryButtonClick;
        if (_closeButton is not null) _closeButton.Click += OnCloseButtonClick;

        UpdateButtons();
    }

    /// <summary>
    /// Moves the focus into the dialog when it opens, and back when it closes. Reports a closing that came
    /// from <see cref="IsOpen"/> itself.
    /// </summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsOpenProperty
            || change.Property == PrimaryButtonCommandProperty || change.Property == IsPrimaryButtonEnabledProperty
            || change.Property == SecondaryButtonCommandProperty || change.Property == IsSecondaryButtonEnabledProperty
            || change.Property == CloseButtonCommandProperty || change.Property == IsCloseButtonEnabledProperty)
            UpdateButtons();

        if (change.Property != IsOpenProperty)
            return;

        if (change.GetNewValue<bool>())
            OnOpened();
        else
        {
            OnClosing();

            if (!_isAnswering)
            {
                DialogResult = DialogResult.None;
                var answer = TakeAnswer();

                // Later: code that awaits the dialog may open the next one, and IsOpen must not change again
                // while this change is still being delivered.
                Dispatcher.UIThread.Post(() => ReportClosed(DialogResult.None, answer));
            }
        }
    }

    /// <summary>Focuses the main button of a dialog that was already open when it was added to a window.</summary>
    /// <param name="e">The event data.</param>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);

        if (!IsOpen)
            return;

        UpdateButtons();
        OnOpened();
    }

    /// <summary>
    /// Forgets the element to give the focus back to, which belongs to the window the dialog leaves, and stops
    /// watching the commands, which may live longer than that window.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _previousFocus = null;
        _primaryCommandWatcher.Watch(null);
        _secondaryCommandWatcher.Watch(null);
        _closeCommandWatcher.Watch(null);
    }

    /// <summary>
    /// Enables the buttons of an open dialog: a button works when its own flag is set and its command, if it
    /// has one, can execute.
    /// </summary>
    private void UpdateButtons()
    {
        UpdateButton(_primaryButton, _primaryCommandWatcher, PrimaryButtonCommand, IsPrimaryButtonEnabled);
        UpdateButton(_secondaryButton, _secondaryCommandWatcher, SecondaryButtonCommand, IsSecondaryButtonEnabled);
        UpdateButton(_closeButton, _closeCommandWatcher, CloseButtonCommand, IsCloseButtonEnabled);
    }

    /// <summary>Enables one button, and follows its command as long as the dialog is open.</summary>
    /// <param name="button">The button, or <see langword="null"/> when the template has none.</param>
    /// <param name="watcher">The watcher of the button's command.</param>
    /// <param name="command">The command, or <see langword="null"/>.</param>
    /// <param name="isEnabled">The button's own flag.</param>
    private void UpdateButton(Button? button, CommandWatcher watcher, ICommand? command, bool isEnabled)
    {
        watcher.Watch(IsOpen ? command : null);

        if (IsOpen && button is not null)
            button.IsEnabled = isEnabled && command?.CanExecute(null) != false;
    }

    /// <summary>Remembers the focused element, then focuses the main button once the dialog is on screen.</summary>
    private void OnOpened()
    {
        if (TopLevel.GetTopLevel(this) is not { } topLevel)
            return;

        // Nothing has the focus when this dialog opens right after the previous one on the same host: the
        // element to go back to is then still the one remembered for the previous dialog.
        if (!IsKeyboardFocusWithin && topLevel.FocusManager?.GetFocusedElement() is { } focused)
        {
            _previousFocus = focused;
            _previousFocusMethod = focused is StyledElement element && element.Classes.Contains(":focus-visible")
                ? NavigationMethod.Tab
                : NavigationMethod.Unspecified;
        }

        Dispatcher.UIThread.Post(FocusTheMainButton, DispatcherPriority.Loaded);
    }

    /// <summary>Focuses the main button, unless something in the dialog has the focus already.</summary>
    private void FocusTheMainButton()
    {
        if (!IsOpen || !FocusMainButton || IsKeyboardFocusWithin)
            return;

        // The first time a dialog opens, its template is only applied by the layout pass.
        UpdateLayout();

        var named = DefaultButton switch
        {
            DefaultButton.Primary => _primaryButton,
            DefaultButton.Secondary => _secondaryButton,
            DefaultButton.Close => _closeButton,
            _ => null,
        };

        // Focused as if by Tab, so that the focus is drawn: the user has to see what Enter will press.
        new[] { named, _primaryButton, _secondaryButton, _closeButton }
            .FirstOrDefault(button => button is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true })
            ?.Focus(NavigationMethod.Tab);
    }

    /// <summary>Plans to give the focus back, if it is in the dialog that closes.</summary>
    private void OnClosing()
    {
        if (!IsKeyboardFocusWithin)
        {
            _previousFocus = null;
            return;
        }

        // Later, not now: the button that opened the dialog is often disabled until the command that awaits
        // the result has finished.
        Dispatcher.UIThread.Post(RestoreFocus, DispatcherPriority.Loaded);
    }

    /// <summary>Gives the focus back to the element that had it, unless the application moved it since.</summary>
    private void RestoreFocus()
    {
        // Open again: the element is kept for when that dialog closes.
        if (IsOpen || _previousFocus is not { } previous)
            return;

        _previousFocus = null;

        if (IsKeyboardFocusWithin || TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is null)
            previous.Focus(_previousFocusMethod);
    }

    /// <summary>Closes the dialog with <see cref="DialogResult.None"/> when the Escape key is pressed while the dialog is open.</summary>
    /// <param name="e">The key event data.</param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Key == Key.Escape && IsOpen)
        {
            CloseDialog(DialogResult.None);
            e.Handled = true;
        }
    }

    /// <summary>Closes the dialog with <see cref="DialogResult.None"/> when the overlay background is clicked.</summary>
    private void OnOverlayPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        CloseDialog(DialogResult.None);
    }

    /// <summary>Executes <see cref="PrimaryButtonCommand"/> and closes the dialog with <see cref="DialogResult.Primary"/>.</summary>
    private void OnPrimaryButtonClick(object? sender, RoutedEventArgs e) => Answer(PrimaryButtonCommand, DialogResult.Primary);

    /// <summary>Executes <see cref="SecondaryButtonCommand"/> and closes the dialog with <see cref="DialogResult.Secondary"/>.</summary>
    private void OnSecondaryButtonClick(object? sender, RoutedEventArgs e) => Answer(SecondaryButtonCommand, DialogResult.Secondary);

    /// <summary>Executes <see cref="CloseButtonCommand"/> and closes the dialog with <see cref="DialogResult.Close"/>.</summary>
    private void OnCloseButtonClick(object? sender, RoutedEventArgs e) => Answer(CloseButtonCommand, DialogResult.Close);

    /// <summary>Executes a button's command and closes the dialog, unless the command refuses to execute.</summary>
    /// <param name="command">The command, or <see langword="null"/>.</param>
    /// <param name="result">The result to report.</param>
    private void Answer(ICommand? command, DialogResult result)
    {
        // Not every command announces that it can no longer execute.
        if (command?.CanExecute(null) == false)
        {
            UpdateButtons();
            return;
        }

        command?.Execute(null);
        CloseDialog(result);
    }

    /// <summary>
    /// Sets <see cref="DialogResult"/>, closes the dialog, and reports the result. Does nothing when the
    /// dialog is closed already, as after a button command that closed it.
    /// </summary>
    /// <param name="result">The result to report.</param>
    private void CloseDialog(DialogResult result)
    {
        if (!IsOpen)
            return;

        _isAnswering = true;
        try
        {
            DialogResult = result;
            IsOpen = false;
        }
        finally
        {
            _isAnswering = false;
        }

        ReportClosed(result, TakeAnswer());
    }

    /// <summary>Takes what <see cref="ShowAsync"/> awaits, so that a dialog opened from now on gets its own.</summary>
    /// <returns>The pending answer, or <see langword="null"/>.</returns>
    private TaskCompletionSource<DialogResult>? TakeAnswer()
    {
        var answer = _answer;
        _answer = null;
        return answer;
    }

    /// <summary>Raises <see cref="Closed"/>, then completes the task of <see cref="ShowAsync"/>.</summary>
    /// <param name="result">The result to report.</param>
    /// <param name="answer">The pending answer, or <see langword="null"/>.</param>
    private void ReportClosed(DialogResult result, TaskCompletionSource<DialogResult>? answer)
    {
        Closed?.Invoke(this, result);
        answer?.SetResult(result);
    }

    /// <summary>Closes the dialog immediately, setting <see cref="DialogResult"/> to <see cref="DialogResult.None"/>.</summary>
    /// <returns>A completed task: the dialog has closed when the method returns.</returns>
    public Task HideAsync()
    {
        CloseDialog(DialogResult.None);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Opens the dialog and returns a task that resolves to the <see cref="DialogResult"/> when it closes,
    /// whatever closes it.
    /// </summary>
    /// <returns>A task that completes with the <see cref="DialogResult"/> when the dialog is dismissed.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the dialog is open already: one answer cannot be given to two questions.
    /// </exception>
    public Task<DialogResult> ShowAsync()
    {
        if (IsOpen)
            throw new InvalidOperationException("The dialog is already open. Wait until it has closed before showing it again.");

        var answer = _answer = new TaskCompletionSource<DialogResult>();
        IsOpen = true;
        return answer.Task;
    }
}
