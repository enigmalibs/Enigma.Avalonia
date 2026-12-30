using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace Enigma.Avalonia.Desktop.Controls.ContentDialog;

/// <summary>
/// A modal dialog overlay that presents a title, content, and up to three action buttons.
/// Use <see cref="ShowAsync"/> to open the dialog and await a <see cref="DialogResult"/>.
/// </summary>
public class ContentDialog : ContentControl
{
    /// <summary>The <c>PART_Overlay</c> border used to detect clicks outside the dialog card, closing it with <see cref="DialogResult.None"/>.</summary>
    private Border? _overlayPart;

    /// <summary>The button of <c>PART_PrimaryButton</c>.</summary>
    private readonly DialogButton _primaryButton;

    /// <summary>The button of <c>PART_SecondaryButton</c>.</summary>
    private readonly DialogButton _secondaryButton;

    /// <summary>The button of <c>PART_CloseButton</c>.</summary>
    private readonly DialogButton _closeButton;

    /// <summary>The three buttons, in the order the main one is looked for.</summary>
    private readonly DialogButton[] _buttons;

    /// <summary>Moves the focus into the dialog and back.</summary>
    private readonly DialogFocus _focus;

    /// <summary>Reports the closings, to <see cref="Closed"/> and to what awaits <see cref="ShowAsync"/>.</summary>
    private readonly Dismissal<DialogResult> _dismissal;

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
        _primaryButton = new DialogButton(this, PrimaryButtonCommandProperty, IsPrimaryButtonEnabledProperty, UpdateButtons, () => CloseDialog(DialogResult.Primary));
        _secondaryButton = new DialogButton(this, SecondaryButtonCommandProperty, IsSecondaryButtonEnabledProperty, UpdateButtons, () => CloseDialog(DialogResult.Secondary));
        _closeButton = new DialogButton(this, CloseButtonCommandProperty, IsCloseButtonEnabledProperty, UpdateButtons, () => CloseDialog(DialogResult.Close));
        _buttons = [_primaryButton, _secondaryButton, _closeButton];
        _focus = new DialogFocus(this, FindMainButton);
        _dismissal = new Dismissal<DialogResult>(result => Closed?.Invoke(this, result));
    }

    /// <summary>
    /// Finds template parts for the overlay and all three buttons, and wires click and pointer handlers.
    /// </summary>
    /// <param name="e">The template applied event data.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        // The template can be applied more than once: drop the previous part's handler first.
        if (_overlayPart is not null)
            _overlayPart.PointerPressed -= OnOverlayPointerPressed;

        _overlayPart = e.NameScope.Find<Border>("PART_Overlay");

        if (_overlayPart is not null)
            _overlayPart.PointerPressed += OnOverlayPointerPressed;

        _primaryButton.Attach(e.NameScope.Find<Button>("PART_PrimaryButton"));
        _secondaryButton.Attach(e.NameScope.Find<Button>("PART_SecondaryButton"));
        _closeButton.Attach(e.NameScope.Find<Button>("PART_CloseButton"));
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
            _focus.OnOpened();
        else
        {
            _focus.OnClosing();

            if (!_dismissal.IsClosing)
            {
                DialogResult = DialogResult.None;
                _dismissal.ReportLater(DialogResult.None);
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
        _focus.OnOpened();
    }

    /// <summary>
    /// Forgets the element to give the focus back to, which belongs to the window the dialog leaves, and stops
    /// watching the commands, which may live longer than that window.
    /// </summary>
    /// <param name="e">The event data.</param>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _focus.Forget();
        Array.ForEach(_buttons, button => button.StopWatching());
    }

    /// <summary>Enables or disables the buttons of an open dialog.</summary>
    private void UpdateButtons() => Array.ForEach(_buttons, button => button.Update());

    /// <summary>
    /// Finds the main button: the one <see cref="DefaultButton"/> names, or else the first one the user can
    /// press.
    /// </summary>
    /// <returns>The button, or <see langword="null"/> when none can be pressed.</returns>
    private Button? FindMainButton()
    {
        var named = DefaultButton switch
        {
            DefaultButton.Primary => _primaryButton,
            DefaultButton.Secondary => _secondaryButton,
            DefaultButton.Close => _closeButton,
            _ => null,
        };

        return _buttons
            .Prepend(named)
            .Select(button => button?.Part)
            .FirstOrDefault(part => part is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true });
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

    /// <summary>
    /// Sets <see cref="DialogResult"/>, closes the dialog, and reports the result. Does nothing when the
    /// dialog is closed already, as after a button command that closed it.
    /// </summary>
    /// <param name="result">The result to report.</param>
    private void CloseDialog(DialogResult result)
    {
        if (!IsOpen)
            return;

        _dismissal.Close(result, () =>
        {
            DialogResult = result;
            IsOpen = false;
        });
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

        var answer = _dismissal.Task;
        IsOpen = true;
        return answer;
    }
}
