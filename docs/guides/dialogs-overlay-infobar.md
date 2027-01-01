# Dialogs, overlay and info bar

`Enigma.Avalonia.Desktop` ships three overlay surfaces — a modal `ContentDialog`, a blocking
`Overlay`, and a top-anchored `InfoBar` — and one service per surface. The controls are ordinary
templated controls you can drive by hand, but the intended use is the service: a ViewModel takes
`IContentDialogService`, `IOverlayService` or `IInfoBarService` from the container, calls `ShowAsync`,
and awaits the answer without ever holding a reference to a `Window`.

A service never *creates* its surface. It drives exactly one host control that you place in the
window's XAML and hand over with `RegisterHost` at startup. **This wiring is the whole contract for
this family.** Each host must be a *last* sibling of the window's root `Panel`, so it is drawn over
everything else, and each `RegisterHost` must run before the window is shown — a service whose host
is still unregistered throws `InvalidOperationException` from every `Show*` call.

A [`ShellWindow`](shell.md) has the three hosts built in, already placed: register its `DialogHost`,
`OverlayHost` and `InfoBarHost` and skip the markup below.

`ContentDialog` and `InfoBar` complete their `ShowAsync` when the surface is *dismissed*, not when it
appears. That is the point: a decision reads as an awaited return value instead of a callback, and a
long-running operation can keep mutating live content while the surface stays up.

## Surfaces

| Surface | Host control | Service | Opens with | Closes with |
|---------|--------------|---------|------------|-------------|
| Modal dialog | `ContentDialog` | `IContentDialogService` | `ShowMessageAsync`, `ShowAsync` | one of its three buttons, `Escape`, a click on the scrim, or `HideAsync` |
| Blocking overlay | `Overlay` | `IOverlayService` | `ShowAsync(Control)` | `HideAsync` only — the user cannot dismiss it |
| Inline notification | `InfoBar` | `IInfoBarService` | `ShowAsync(Action<InfoBar>?)`, `ShowAsync(TimeSpan, Action<InfoBar>?)` | its close button, `HideAsync`, or its `DisplayDuration` elapsing |

Every service member, in full:

| Service | Member | Returns |
|---------|--------|---------|
| `IContentDialogService` | `RegisterHost(ContentDialog dialog)` | `void` |
| | `ShowMessageAsync(string title, string message, string closeButtonText = "OK")` | `Task<DialogResult>` |
| | `ShowAsync(Action<ContentDialog> configure)` | `Task<DialogResult>` |
| | `HideAsync()` | `Task` — resolves the pending dialog with `DialogResult.None` |
| `IOverlayService` | `RegisterHost(Overlay presenter)` | `void` |
| | `ShowAsync(Control control)` | `Task` — already completed when it returns |
| | `HideAsync()` | `Task` — already completed; also clears `Overlay.Content` |
| `IInfoBarService` | `RegisterHost(InfoBar infoBar)` | `void` |
| | `ShowAsync(Action<InfoBar>? configure = null)` | `Task` — completes when the bar is dismissed |
| | `ShowAsync(TimeSpan displayDuration, Action<InfoBar>? configure = null)` — extension, `InfoBarServiceExtensions` | `Task` — completes when the bar closes itself after `displayDuration`, or is dismissed first |
| | `HideAsync()` | `Task` |

`Show*` is strict about the host, `HideAsync` is forgiving. With no host registered every `Show*`
throws `InvalidOperationException` — "ContentDialog host has not been registered. Call RegisterHost
first.", "No Overlay registered. Call RegisterHost first.", "InfoBar host has not been registered.
Call RegisterHost first." — while all three `HideAsync` methods are silent no-ops, because there is
nothing to close. The timed `IInfoBarService.ShowAsync(TimeSpan, …)` throws
`ArgumentOutOfRangeException` with `ParamName` `"displayDuration"` for a zero, negative or longer than
`int.MaxValue` ms duration — before it touches the host. `IOverlayService.ShowAsync(null!)` throws `ArgumentNullException` with `ParamName`
`"control"`, but only once a host exists: the host check runs first. Calling `RegisterHost` twice
replaces the host rather than stacking one on another, and calling it with `null` throws
`ArgumentNullException`.

## Key types

| Type | Namespace | Role |
|------|-----------|------|
| `ContentDialog` | `Enigma.Avalonia.Desktop.Controls.ContentDialog` | Modal dialog host. A `ContentControl`. |
| `DefaultButton` | `Enigma.Avalonia.Desktop.Controls.ContentDialog` | Enum: `None`, `Primary`, `Secondary`, `Close`. Names a dialog's main button. |
| `DialogResult` | `Enigma.Avalonia.Desktop.Controls.ContentDialog` | Enum: `None`, `Primary`, `Secondary`, `Close`. |
| `Overlay` | `Enigma.Avalonia.Desktop.Controls` | Full-window scrim hosting arbitrary content. A `ContentControl`. |
| `InfoBar` | `Enigma.Avalonia.Desktop.Controls.InfoBar` | Inline notification host. A `ContentControl`. |
| `InfoBarSeverity` | `Enigma.Avalonia.Desktop.Controls.InfoBar` | Enum: `Info`, `Success`, `Warning`, `Error`. Selects the glyph and the background/border pair. |
| `IContentDialogService` / `ContentDialogService` | `Enigma.Avalonia.Desktop.Services` | Dialog service and its implementation. Singleton. |
| `IOverlayService` / `OverlayService` | `Enigma.Avalonia.Desktop.Services` | Overlay service and its implementation. Singleton. |
| `IInfoBarService` / `InfoBarService` | `Enigma.Avalonia.Desktop.Services` | Info bar service and its implementation. Singleton. |
| `InfoBarServiceExtensions` | `Enigma.Avalonia.Desktop.Services` | The timed `ShowAsync(TimeSpan, Action<InfoBar>?)` overload on `IInfoBarService`. |

`ContentDialog` carries the whole dialog surface as styled properties:

| Property | Default | Effect |
|----------|---------|--------|
| `Title` | `null` | Heading row; hidden when null or empty. |
| `Content` | `null` | Card body — a `string`, a `Control`, or anything `ContentTemplate` renders. Scrolls vertically inside the card. |
| `IconData` | `null` | 48×48 `Geometry` left of the content; the slot is hidden when null. |
| `IconBrush` | `EnigmaForegroundBrush` | Fill for `IconData`. |
| `PrimaryButtonText`, `SecondaryButtonText`, `CloseButtonText` | `null` | Each button is visible only while its text is non-empty. The primary button carries the `accent` class. |
| `IsPrimaryButtonEnabled`, `IsSecondaryButtonEnabled`, `IsCloseButtonEnabled` | `true` | Per-button enablement. A button is also disabled while its command cannot execute. |
| `PrimaryButtonCommand`, `SecondaryButtonCommand`, `CloseButtonCommand` | `null` | Executed with a `null` parameter on click, *before* the dialog closes. The button follows `CanExecute` while the dialog is open. |
| `DefaultButton` | `DefaultButton.None` | The main button, focused when the dialog opens. With `None`, or when that button is hidden or disabled: the first usable one of primary, secondary and close. |
| `FocusMainButton` | `true` | Whether the main button gets the focus when the dialog opens. |
| `DialogResult` | `DialogResult.None` | Set to the closing button just before `Closed` fires. |
| `IsOpen` | `false` | Drives visibility; `ShowAsync` sets it. Setting it to `false` closes the dialog with `DialogResult.None`. |
| `OverlayBrush` | `#4D000000` | The scrim behind the card. Clicking it closes with `DialogResult.None`. |
| `Background` | `EnigmaSurfaceHighBrush` | The card's fill. `Classes="secondary"` switches it to the darker `EnigmaDialogSecondaryBackgroundBrush` — the window-background tone — for content laid out for the window's own background. |
| `DialogWidth`, `DialogHeight` | `double.NaN` | Explicit card size; `NaN` auto-sizes within the bounds below. |
| `DialogMinWidth`, `DialogMaxWidth` | `320`, `600` | Width bounds. Raise the max for wide content. |
| `DialogMinHeight`, `DialogMaxHeight` | `0`, `double.PositiveInfinity` | Height bounds. Set the max to make tall content scroll inside the card. |

`InfoBar` exposes `Title`, `Message`, `Severity` (default `InfoBarSeverity.Info`), `IsOpen` and
`DisplayDuration` — a `TimeSpan?`, default `null`, meaning the bar stays open until it is dismissed.
Set it and the bar closes itself once that period has elapsed; it must be `null`, or greater than
zero and at most `int.MaxValue` milliseconds, and any other value throws `ArgumentException` where it
is set.
`Overlay` exposes only `IsOpen` and `OverlayBrush` (same `#4D000000` default) plus the inherited
`Content`. Every brush key these controls resolve is documented in [theming](theming.md).

The services are thin wrappers over the controls' own members, which are equally usable on a
page-local host that nothing registers:

| Control | Member | Behaviour |
|---------|--------|-----------|
| `ContentDialog` | `Task<DialogResult> ShowAsync()` | Sets `IsOpen`; completes when the dialog closes. Throws if it is open already. |
| | `Task HideAsync()` | Closes with `DialogResult.None`; already completed if the dialog was not open. |
| | `event EventHandler<DialogResult>? Closed` | Raised once per closing, after `DialogResult` and `IsOpen` are updated. |
| `InfoBar` | `Task ShowAsync()` | Sets `IsOpen`; completes when the bar is dismissed or closes itself. On a bar that is already open it restarts the `DisplayDuration` countdown. |
| | `void Close()` | Clears `IsOpen` and raises `Closed`; does nothing on a closed bar. |
| | `Task CloseAsync()` | Calls `Close()` and returns an already-completed task. |
| | `event EventHandler? Closed` | Raised once per closing: by the close button, by `Close()`, when `DisplayDuration` elapses, or when `IsOpen` is set to `false`. |
| `Overlay` | — | No methods at all: assign `Content`, then set `IsOpen`. That is exactly what `OverlayService` does. |

## Usage

### Placing and registering the three hosts

The hosts go in the window's root `Panel`, after everything else: a `Panel` stacks its children in
declaration order, so being last is what puts them on top. `InfoBar` is declared after the other two
so a notification stays readable over an open dialog. The six `Dialog*` size properties belong here
too rather than in a `configure` action — the service does not reset them between dialogs.

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:vm="using:MyApp.ViewModels"
        xmlns:controls="using:Enigma.Avalonia.Desktop.Controls"
        xmlns:contentDialog="using:Enigma.Avalonia.Desktop.Controls.ContentDialog"
        xmlns:infoBar="using:Enigma.Avalonia.Desktop.Controls.InfoBar"
        x:Class="MyApp.Views.MainWindow"
        x:DataType="vm:MainWindowViewModel"
        Title="{Binding Title}"
        Width="1280"
        Height="800"
        Background="{DynamicResource EnigmaBackgroundBrush}">

  <!-- The root is a Panel, not the application's own layout container: the three hosts have to be
       the LAST children of the window's outermost container so they overlay everything it draws. -->
  <Panel>
    <DockPanel>
      <ContentControl Content="{Binding CurrentPage}" />
    </DockPanel>

    <contentDialog:ContentDialog x:Name="HostDialog"
                                 DialogMinWidth="360"
                                 DialogMaxWidth="900"
                                 DialogMaxHeight="520"
                                 OverlayBrush="{DynamicResource EnigmaOverlayBrush}" />
    <controls:Overlay x:Name="HostOverlay"
                      OverlayBrush="{DynamicResource EnigmaOverlayBrush}" />
    <infoBar:InfoBar x:Name="HostInfoBar" />
  </Panel>

</Window>
```

`x:Name` gives each host an assembly-internal field on the generated partial class, so the
composition root can reach it. Register all three there, before assigning `desktop.MainWindow`.

With a [`ShellWindow`](shell.md) none of that markup is written. The window creates the three hosts
and shows them over everything below its title bar, so the window can still be moved while a dialog
is open. The three `RegisterHost` lines take `mainWindow.DialogHost`, `mainWindow.OverlayHost` and
`mainWindow.InfoBarHost`, and a property that belongs on the host is set there too, before the
registration: `mainWindow.DialogHost.DialogMaxWidth = 900;`.

```csharp
using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Enigma.Avalonia.Desktop.Services;
using Microsoft.Extensions.DependencyInjection;
using MyApp.ViewModels;
using MyApp.Views;

namespace MyApp;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // The README quick start registers all six services; these three need a host.
            var collection = new ServiceCollection();
            collection.AddSingleton<IContentDialogService, ContentDialogService>();
            collection.AddSingleton<IOverlayService, OverlayService>();
            collection.AddSingleton<IInfoBarService, InfoBarService>();
            collection.AddSingleton<MainWindowViewModel>();
            collection.AddSingleton<MainWindow>();

            IServiceProvider services = collection.BuildServiceProvider();
            var mainWindow = services.GetRequiredService<MainWindow>();
            mainWindow.DataContext = services.GetRequiredService<MainWindowViewModel>();

            // Before the window is handed over: a service whose host is still unregistered throws
            // the moment a page asks it for a dialog, an overlay or a notification.
            services.GetRequiredService<IContentDialogService>().RegisterHost(mainWindow.HostDialog);
            services.GetRequiredService<IOverlayService>().RegisterHost(mainWindow.HostOverlay);
            services.GetRequiredService<IInfoBarService>().RegisterHost(mainWindow.HostInfoBar);

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
```

### Showing dialogs

`ShowMessageAsync` is the one-liner: it sets `Title`, wraps `message` in a `TextBlock` with
`TextWrapping.Wrap` as the `Content`, and shows a single close button.
`ShowAsync(Action<ContentDialog>)` hands you the host to configure in place, after resetting it so
nothing a previous dialog set leaks in. Each button reports its own `DialogResult`; `Escape` and a
scrim click both report `DialogResult.None`.

```csharp
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;

namespace MyApp.ViewModels;

public class ProjectViewModel : ObservableObject
{
    private const string WarningGlyph = "M1 21h22L12 2 1 21Zm12-3h-2v-2h2v2Zm0-4h-2v-4h2v4Z";

    private readonly IContentDialogService _dialogService;

    public ProjectViewModel(IContentDialogService dialogService)
    {
        _dialogService = dialogService;
        AboutCommand = new AsyncRelayCommand(OnAboutAsync);
        DeleteCommand = new AsyncRelayCommand(OnDeleteAsync);
    }

    public IAsyncRelayCommand AboutCommand { get; }

    public IAsyncRelayCommand DeleteCommand { get; }

    public string? Status { get; set => SetProperty(ref field, value); }

    private async Task OnAboutAsync()
    {
        DialogResult result = await _dialogService.ShowMessageAsync(
            "About", "Build 1.0.0. Everything is fine.", closeButtonText: "Close");

        Status = $"About closed with {result}.";
    }

    private async Task OnDeleteAsync()
    {
        // A live control, kept in a local so its state can be read back after the dialog closes.
        var alsoBackups = new CheckBox { Content = "Also delete the backups" };

        DialogResult result = await _dialogService.ShowAsync(dialog =>
        {
            dialog.Title = "Delete project";
            dialog.IconData = Geometry.Parse(WarningGlyph);

            // Safe to bind on a shared host: the service calls ClearValue on IconBrush every time.
            dialog[!ContentDialog.IconBrushProperty] = new DynamicResourceExtension("EnigmaWarningBrush");

            dialog.Content = new StackPanel
            {
                Spacing = 8,
                Children = { new TextBlock { Text = "This cannot be undone." }, alsoBackups },
            };

            dialog.PrimaryButtonText = "Delete";
            dialog.SecondaryButtonText = "Archive instead";
            dialog.CloseButtonText = "Cancel";
            dialog.DefaultButton = DefaultButton.Close;
        });

        Status = result switch
        {
            DialogResult.Primary => $"Deleted (backups: {alsoBackups.IsChecked == true}).",
            DialogResult.Secondary => "Archived.",
            DialogResult.Close => "Cancelled.",
            _ => "Dismissed.",
        };
    }
}
```

### Choosing what has the focus

When a dialog opens, its main button gets the keyboard focus: `Enter` presses it and `Escape` closes the
dialog. `DefaultButton` says which button that is. The example above picks `Close`, because `Enter` must
not delete anything by accident.

In a dialog made to type in, focus the field instead, from its `Loaded` event:

```csharp
using System.Threading.Tasks;
using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;

namespace MyApp.Services;

public sealed class RenamePrompt(IContentDialogService dialogService)
{
    public async Task<string?> AskAsync(string currentName)
    {
        var name = new TextBox { Text = currentName };
        name.Loaded += (_, _) => name.Focus();

        DialogResult result = await dialogService.ShowAsync(dialog =>
        {
            dialog.FocusMainButton = false;
            dialog.Title = "Rename";
            dialog.Content = name;
            dialog.PrimaryButtonText = "Rename";
            dialog.CloseButtonText = "Cancel";
        });

        return result == DialogResult.Primary ? name.Text : null;
    }
}
```

To turn it off for every dialog, set `FocusMainButton="False"` on the host in XAML: the service starts
each dialog with the value the host had when it was registered.

### An overlay around a long operation, and an info bar for the outcome

`IOverlayService.ShowAsync` takes any `Control` — a panel built in code, or your own templated
control — and returns immediately, because the user has no way to dismiss an overlay. The control
stays live while the overlay holds it, so the operation reports progress by mutating it in place and
calls `HideAsync` from a `finally` so a fault cannot leave the UI blocked. `IInfoBarService.ShowAsync`
is the opposite: it completes only once the bar closes, so keep the `Task` and await it where it
suits you. The `TimeSpan` overload gives the bar a `DisplayDuration`, so it closes itself if nobody
dismisses it first.

```csharp
using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Avalonia.Desktop.Services;

namespace MyApp.ViewModels;

public class ImportViewModel : ObservableObject
{
    private readonly IOverlayService _overlayService;
    private readonly IInfoBarService _infoBarService;

    public ImportViewModel(IOverlayService overlayService, IInfoBarService infoBarService)
    {
        _overlayService = overlayService;
        _infoBarService = infoBarService;
        ImportCommand = new AsyncRelayCommand(OnImportAsync);

        // Dismissing the bar from code rather than from its close button.
        DismissCommand = new AsyncRelayCommand(() => _infoBarService.HideAsync());
    }

    public IAsyncRelayCommand ImportCommand { get; }

    public IAsyncRelayCommand DismissCommand { get; }

    private async Task OnImportAsync()
    {
        var message = new TextBlock { Text = "Connecting…", TextWrapping = TextWrapping.Wrap };
        var progress = new ProgressBar { Minimum = 0, Maximum = 100, IsIndeterminate = true };
        var card = new StackPanel { Width = 360, Spacing = 12, Children = { message, progress } };

        try
        {
            await _overlayService.ShowAsync(card);

            for (var step = 1; step <= 4; step++)
            {
                progress.IsIndeterminate = false;
                progress.Value = step * 25;
                message.Text = $"Importing record set {step} of 4…";
                await Task.Delay(500);
            }
        }
        finally
        {
            await _overlayService.HideAsync();
        }

        // Give the user five seconds to read it: the bar closes itself unless it is dismissed first.
        // Awaiting it keeps the command running until then; discard the Task to return at once.
        await _infoBarService.ShowAsync(TimeSpan.FromSeconds(5), bar =>
        {
            bar.Title = "Import complete";
            bar.Message = "4 record sets were imported.";
            bar.Severity = InfoBarSeverity.Success;
        });
    }
}
```

## Notes

- `RegisterHost` is not optional and is not lazy. Register at startup, before the window is shown; a
  missing host surfaces as an `InvalidOperationException` from the first `Show*` call, at whatever
  arbitrary moment a page happens to raise a dialog.
- Registering a host a second time replaces the first. Each service holds one host, not a stack, so a
  second window cannot share the same singleton service and expect both to work.
- `ContentDialogService` shows one dialog at a time. A `ShowAsync` called while a dialog is open waits for
  its turn, in the order of the calls, and its `configure` runs only then: each caller gets the answer to
  its own question. A button inside an open dialog can therefore not ask a second question on top of it;
  close the first dialog, or ask in its own content. `HideAsync` closes the open dialog, and the next one
  opens.
- `ContentDialog.ShowAsync`, called on the control itself, has no such queue: it throws an
  `InvalidOperationException` when the dialog is already open.
- `DefaultButton` chooses the button that gets the focus, not how it looks: the primary button carries
  the accent styling whatever the value.
- `Enter` presses the focused button only. From a field in the content it does nothing, unless you handle
  it there.
- `Escape` closes the dialog only while the focus is inside it. With `FocusMainButton` set to `false`,
  focus something in your `Content` if the shortcut has to work immediately.
- When the dialog closes with the focus inside it, the element that had the focus before gets it back,
  unless your code has moved the focus in the meantime. A button still disabled at that moment, because
  its command goes on after the dialog, cannot take it.
- A click on the scrim closes with `DialogResult.None`. There is no must-choose mode; treat
  `DialogResult.None` as a cancel.
- `ContentDialogService.ShowAsync` resets the title, content, all three button texts, all three
  button commands, all three enabled flags, `DefaultButton` and `IconData`, calls `ClearValue` on
  `IconBrush`, and puts `FocusMainButton` back to the value the host was registered with. It does **not** reset the six `Dialog*` size properties, `OverlayBrush`, `Background`,
  the host's `Classes` or `DialogResult` — put those on the host once, in XAML. A host declared with
  `Classes="secondary"` therefore shows every dialog on the secondary background; to use both looks,
  give the secondary one a host of its own, or add the class in `configure` and remove it once the
  dialog has closed.
- `InfoBarService.ShowAsync` resets `Title`, `Message`, `Severity` and `DisplayDuration` (with
  `ClearValue`), so a timed message never makes the next one timed. `InfoBar` is a
  `ContentControl`, but its template renders no `ContentPresenter`: setting `Content` has no visual
  effect, so use `Title` and `Message`.
- By default `InfoBar` never closes on its own; it stays up until its close button, `Close()`,
  `CloseAsync()` or the service's `HideAsync()` closes it. With a `DisplayDuration` it also closes
  itself: the countdown starts when the bar opens, restarts when the duration changes or `ShowAsync`
  is called on the open bar, and is cancelled when the bar closes by any other means. The timed
  service overload applies its `displayDuration` after `configure`, so the argument wins. The bar is
  `Top`-aligned and stretches the width of its container regardless of where it sits in the panel.
- `Overlay` cannot be dismissed by the user — no `Escape` handling, no scrim click. Always pair
  `ShowAsync` with a `HideAsync` in a `finally`. Its content is centred, not stretched.
- `IOverlayService.HideAsync` clears `Overlay.Content`, so the overlay holds no reference to the
  control afterwards. Keep your own reference if you intend to show it again.
- Both scrims default to `#4D000000`, and it is the brush that makes the surface hit-testable.
  Setting `OverlayBrush` to `null` lets pointer input fall through to the application beneath; use a
  fully transparent brush instead if you want an invisible but still modal surface.
