using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Icons.Avalonia;
using Enigma.Icons.Phosphor;

namespace Enigma.Avalonia.Desktop.Showcase.ViewModels;

/// <summary>Backs the content dialog section of the services page.</summary>
/// <remarks>
/// Dialog content is built in C# here because that is what <c>IContentDialogService.ShowAsync</c>
/// takes — an <c>Action&lt;ContentDialog&gt;</c> configuring the host in place, so anything assignable
/// to <c>Content</c> works, from a string to a panel to a consumer's own templated control. Every brush
/// comes from the theme as a dynamic resource, never a literal colour, so content built in code follows a
/// runtime theme switch exactly like content declared in XAML.
/// </remarks>
public class DialogDemoViewModel : ObservableObject
{
    /// <summary>The content dialog service.</summary>
    private readonly IContentDialogService _dialogService;

    /// <summary>Initializes a new instance of the <see cref="DialogDemoViewModel"/> class.</summary>
    /// <param name="dialogService">The content dialog service.</param>
    public DialogDemoViewModel(IContentDialogService dialogService)
    {
        _dialogService = dialogService;

        ShowSimpleDialogCommand = new AsyncRelayCommand(OnShowSimpleDialogAsync);
        ShowComplexDialogCommand = new AsyncRelayCommand(OnShowComplexDialogAsync);
        ShowPasswordDialogCommand = new AsyncRelayCommand(OnShowPasswordDialogAsync);
        ShowWideDialogCommand = new AsyncRelayCommand(OnShowWideDialogAsync);
        ShowTallDialogCommand = new AsyncRelayCommand(OnShowTallDialogAsync);
        ShowSecondaryDialogCommand = new AsyncRelayCommand(OnShowSecondaryDialogAsync);
    }

    /// <summary>Gets or sets what the last dialog returned.</summary>
    public string? LastDialogResult { get; set => SetProperty(ref field, value); }

    /// <summary>Gets the command showing a message dialog with a single button.</summary>
    public AsyncRelayCommand ShowSimpleDialogCommand { get; }

    /// <summary>Gets the command showing a three-button dialog with an icon and composed content.</summary>
    public AsyncRelayCommand ShowComplexDialogCommand { get; }

    /// <summary>Gets the command showing a dialog that collects input.</summary>
    public AsyncRelayCommand ShowPasswordDialogCommand { get; }

    /// <summary>Gets the command showing a dialog wider than the default cap.</summary>
    public AsyncRelayCommand ShowWideDialogCommand { get; }

    /// <summary>Gets the command showing a dialog whose content scrolls inside the card.</summary>
    public AsyncRelayCommand ShowTallDialogCommand { get; }

    /// <summary>Gets the command showing a dialog on the darker secondary background.</summary>
    public AsyncRelayCommand ShowSecondaryDialogCommand { get; }

    /// <summary>Shows a message dialog: a string for content and one button.</summary>
    private async Task OnShowSimpleDialogAsync()
    {
        var result = await _dialogService.ShowAsync(dialog =>
        {
            dialog.Title = "Information";
            dialog.Content = "This is a simple message dialog. Click OK to close it.";
            dialog.IconData = Glyph(PhosphorIcon.Info);
            dialog.PrimaryButtonText = "OK";
        });

        LastDialogResult = $"Simple dialog result: {result}";
    }

    /// <summary>Shows a three-button dialog and reports which button closed it.</summary>
    private async Task OnShowComplexDialogAsync()
    {
        var result = await _dialogService.ShowAsync(dialog =>
        {
            dialog.Title = "Confirm Action";
            dialog.IconData = Glyph(PhosphorIcon.Warning);

            // The one dialog that overrides the icon's colour. Safe to bind on a shared host: the
            // service's reset calls ClearValue on this property before every dialog.
            dialog[!ContentDialog.IconBrushProperty] = new DynamicResourceExtension("EnigmaWarningBrush");
            dialog.Content = new StackPanel
            {
                Spacing = 8,
                Children =
                {
                    DemoContent.ThemedText(
                        "Are you sure you want to perform this action?",
                        "EnigmaForegroundBrush"),
                    DemoContent.ThemedText(
                        "Each button returns its own DialogResult, so the caller reads the decision "
                        + "from the awaited value.",
                        "EnigmaForegroundSecondaryBrush"),
                },
            };
            dialog.PrimaryButtonText = "Confirm";
            dialog.SecondaryButtonText = "Maybe Later";
            dialog.CloseButtonText = "Cancel";

            // Confirm has the focus when the dialog opens, so Enter commits the affirmative action. For
            // something the user cannot undo, nominate DefaultButton.Close instead.
            dialog.DefaultButton = DefaultButton.Primary;
        });

        LastDialogResult = $"Complex dialog result: {result}";
    }

    /// <summary>Shows a dialog that collects input, and reads the input back after it closes.</summary>
    private async Task OnShowPasswordDialogAsync()
    {
        // Held in a local so the result can be read after the dialog closes: the content is a live
        // control, not a snapshot handed to the service.
        var passwordBox = new TextBox
        {
            PasswordChar = '•',
            PlaceholderText = "Enter your password",
            Width = 300,
        };

        // The dialog is there to type in: its field takes the focus, so its main button must not.
        passwordBox.Loaded += (_, _) => passwordBox.Focus();

        var result = await _dialogService.ShowAsync(dialog =>
        {
            dialog.FocusMainButton = false;
            dialog.Title = "Password Required";
            dialog.IconData = Glyph(PhosphorIcon.Lock);
            dialog.Content = new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    DemoContent.ThemedText("Please enter your password:", "EnigmaForegroundBrush"),
                    passwordBox,
                },
            };
            dialog.PrimaryButtonText = "OK";
            dialog.CloseButtonText = "Cancel";
        });

        LastDialogResult = result == DialogResult.Primary
            ? $"Password entered ({passwordBox.Text?.Length ?? 0} characters)."
            : "Password dialog cancelled.";
    }

    /// <summary>Shows a dialog whose content needs more width than the 600px default cap.</summary>
    private async Task OnShowWideDialogAsync()
    {
        var columns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };

        for (var i = 1; i <= 4; i++)
        {
            var column = new Border
            {
                Width = 190,
                Padding = new Thickness(12),
                CornerRadius = new CornerRadius(6),
                BorderThickness = new Thickness(1),
                Child = new StackPanel
                {
                    Spacing = 4,
                    Children =
                    {
                        new TextBlock { Text = $"Column {i}", FontWeight = FontWeight.SemiBold },
                        DemoContent.ThemedText(
                            "DialogMaxWidth is 900 here, so wide content is no longer clamped at the "
                            + "default 600px.",
                            "EnigmaForegroundSecondaryBrush"),
                    },
                },
            };

            // A step below the card's own EnigmaSurfaceHighBrush, so the columns read as panels
            // inside it in both theme variants.
            column[!Border.BackgroundProperty] = new DynamicResourceExtension("EnigmaSurfaceBrush");
            column[!Border.BorderBrushProperty] = new DynamicResourceExtension("EnigmaBorderBrush");

            columns.Children.Add(column);
        }

        var result = await ShowSizedDialogAsync(ContentDialog.DialogMaxWidthProperty, 900, dialog =>
        {
            dialog.Title = "Wide Dialog";
            dialog.Content = columns;
            dialog.PrimaryButtonText = "OK";
            dialog.CloseButtonText = "Cancel";
        });

        LastDialogResult = $"Wide dialog result: {result}";
    }

    /// <summary>Shows a dialog taller than its cap, to demonstrate scrolling inside the card.</summary>
    private async Task OnShowTallDialogAsync()
    {
        var lines = new StackPanel { Spacing = 6 };

        for (var i = 1; i <= 30; i++)
        {
            lines.Children.Add(DemoContent.ThemedText(
                $"Line {i} — tall content scrolls within the card while the title and buttons stay fixed.",
                "EnigmaForegroundBrush"));
        }

        var result = await ShowSizedDialogAsync(ContentDialog.DialogMaxHeightProperty, 400, dialog =>
        {
            dialog.Title = "Tall Dialog";
            dialog.Content = lines;
            dialog.PrimaryButtonText = "OK";
            dialog.CloseButtonText = "Cancel";
        });

        LastDialogResult = $"Tall dialog result: {result}";
    }

    /// <summary>Shows a dialog with one of its size limits changed, and puts the limit back when it has closed.</summary>
    /// <remarks>
    /// The limits are host settings, like the background below: the service leaves them alone, so every later
    /// dialog of the window would keep them.
    /// </remarks>
    /// <param name="limit">The limit to change.</param>
    /// <param name="value">Its value for this dialog.</param>
    /// <param name="configure">Configures the dialog.</param>
    /// <returns>The dialog's result.</returns>
    private async Task<DialogResult> ShowSizedDialogAsync(
        StyledProperty<double> limit,
        double value,
        Action<ContentDialog> configure)
    {
        ContentDialog? shown = null;
        var previous = 0.0;

        try
        {
            return await _dialogService.ShowAsync(dialog =>
            {
                shown = dialog;
                previous = dialog.GetValue(limit);
                dialog.SetValue(limit, value);
                configure(dialog);
            });
        }
        finally
        {
            shown?.SetValue(limit, previous);
        }
    }

    /// <summary>
    /// Shows a dialog on the secondary background: the window-background tone, for content laid out the
    /// way a page is, with lighter strips standing out from it.
    /// </summary>
    private async Task OnShowSecondaryDialogAsync()
    {
        var list = new StackPanel { Spacing = 8 };

        foreach (var (group, items) in new[]
                 {
                     ("Local", new[] { "main", "develop", "feature/infobar-auto-close" }),
                     ("Remote", new[] { "origin/main", "origin/develop" }),
                 })
        {
            // A lighter strip for each group heading, as a page would draw one.
            var heading = new Border
            {
                Padding = new Thickness(10, 6),
                CornerRadius = new CornerRadius(4),
                Child = DemoContent.ThemedText(group, "EnigmaForegroundBrush"),
            };
            heading[!Border.BackgroundProperty] = new DynamicResourceExtension("EnigmaSurfaceBrush");
            list.Children.Add(heading);

            foreach (var item in items)
            {
                var row = DemoContent.ThemedText(item, "EnigmaForegroundSecondaryBrush");
                row.Margin = new Thickness(10, 0);
                list.Children.Add(row);
            }
        }

        // The look is a host setting, so a page sharing the window's one host adds the class for this
        // dialog and takes it off again afterwards. An app with a dedicated host sets Classes="secondary"
        // on it in XAML instead.
        ContentDialog? shown = null;
        try
        {
            var result = await _dialogService.ShowAsync(dialog =>
            {
                shown = dialog;
                dialog.Classes.Add("secondary");
                dialog.Title = "Branches";
                dialog.Content = list;
                dialog.CloseButtonText = "Close";
            });

            LastDialogResult = $"Secondary dialog result: {result}";
        }
        finally
        {
            shown?.Classes.Remove("secondary");
        }
    }

    /// <summary>Resolves a Phosphor glyph to the geometry a control's icon property takes.</summary>
    /// <param name="icon">The glyph to resolve.</param>
    /// <returns>The glyph's outline as a <see cref="Geometry"/>.</returns>
    private static Geometry Glyph(PhosphorIcon icon) =>
        PhosphorIconSet.Instance.GetGlyph(icon, PhosphorWeight.Regular).ToGeometry();
}
