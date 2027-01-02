# Enigma.Avalonia.Desktop

[![NuGet](https://img.shields.io/nuget/v/Enigma.Avalonia.Desktop.svg)](https://www.nuget.org/packages/Enigma.Avalonia.Desktop)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](https://licenses.nuget.org/MIT)

Enigma.Avalonia.Desktop is a control library for Avalonia 12 desktop applications: a shell window
with its own title bar, a navigation rail, a ribbon, a docking host, typed editors, dialogs, settings
cards and a sortable, filterable collection view, all under one dark-first theme. It ships two kinds
of thing, and every part of the surface is one of them — **controls** are styled by a single theme
dictionary you merge once into `Application.Resources`, and **services** are interfaces in
`Enigma.Avalonia.Desktop.Services` that you register as singletons and inject into ViewModels. Three
of the services drive a host control you hand over at startup — the shell window has them built in —
and two need the window's storage provider; past that, nothing in the library asks a ViewModel to
know about a `Window`.

> **What's new in 1.6** — a button made for the shell window's title bar, and rounded corners and a soft
> shadow for that window on Linux with X11. See RELEASENOTES.md in the repository.

## Features

- **Shell window** — `ShellWindow` draws its own title bar (icon, title, two slots for your own items,
  minimize, maximize and close buttons), with `ShellTitleBarButton` for buttons of your own that match
  the window's, and offers four optional regions around your content: a menu bar, below the title bar
  or in it, a navigation bar on any side, a status bar, and a right panel the user opens and closes.
  Each is one line at startup — `AddTopMenuBar`, `AddNavigationBar`, `AddStatusBar`, `AddRightPanel` —
  or plain XAML, and a window that adds none is a title bar above whatever you put in it. The dialog,
  overlay and info bar hosts are built in.
- **Navigation** — `NavigationView` and `NavigationItem` with vertical or horizontal
  `Orientation`, four display modes (a large or a small icon, with the title below it, beside it, or as
  a tooltip), a configurable `PaneSize`, a logo slot and footer items; `INavigationService` drives
  it from a ViewModel through a `PageFactory` hook, with an `INavigationViewModel`
  appearing/disappearing lifecycle that can cancel a navigation, and `NavigationFailedEventArgs` for
  diagnosing the ones that fail.
- **Ribbon** — `Ribbon`, `RibbonTab` and `RibbonGroup`, with `RibbonButton`, `RibbonToggleButton`,
  `RibbonDropDownButton` and `RibbonMenuItem`.
- **Docking** — `DockingHost` and the layout tree it builds from `DockSplitContainer`,
  `DockTabGroup` and `DockPane`, plus `DockLayoutNode` model types for describing a layout in code.
- **Editors** — `BaseEditor<T>` and thirteen typed editors covering text, multi-line text, nine
  numeric types, and byte arrays as Base64 or hexadecimal text; each with a title, watermark and unit
  label, leading and action content slots, and a validation state surfaced as the `:error`
  pseudo-class.
- **Dialogs, overlay and info bar** — `ContentDialog` (three configurable buttons, an icon, six size
  properties, a `secondary` background style and a `DialogResult`), `Overlay` for hosting arbitrary
  blocking content, and `InfoBar` with four severities and an optional auto-close `DisplayDuration`
  — each driven by its own service.
- **Settings cards** — `SettingsCard` and `SettingsCardExpander` for building a settings page out of
  labelled rows with inline controls.
- **Collection views** — `CollectionViewSource` and `CollectionView` with `SortDescription` sorting,
  event-based filtering, and `PropertyGroupDescription` grouping into `CollectionViewGroup`s.
- **File and folder pickers** — `IFileDialogService` and `IFolderDialogService` put Avalonia's
  storage provider behind an injectable interface, with overloads that hand back plain paths.
- **Theming** — one merged `ResourceDictionary` with Dark and Light `ThemeDictionaries`, a documented
  `Enigma*` colour and brush key reference, and overrides that restyle the standard Avalonia controls
  to match.
- **Your accent colour** — `AccentPalette` re-colours every control, this library's and Avalonia's own,
  from one colour, and can change it while the application runs.

## Installation

```bash
dotnet add package Enigma.Avalonia.Desktop
```

Targets **.NET 10.0**; built on Avalonia 12.1.4.

The package brings `Avalonia`, `Avalonia.Themes.Fluent` and `CommunityToolkit.Mvvm` transitively. It
deliberately does **not** bring the packages that turn those into a running application — your app
still references `Avalonia.Desktop` for the desktop backend, and `Avalonia.Fonts.Inter` if you want
the font the theme is designed around.

**Building a mobile app?** The companion package `Enigma.Avalonia.Mobile` carries this library's
palette — the same colours and brushes, and the same `TextBox` / `ComboBox` re-colouring, without the
desktop controls — for Avalonia mobile applications, released at the same version:
`dotnet add package Enigma.Avalonia.Mobile`.

## Quick start

Five steps take an empty Avalonia app to one that renders in this theme and can raise a dialog from
a ViewModel.

**1. Merge the theme dictionary** into `Application.Resources`. It is a `ResourceInclude`, not a
`StyleInclude`: a `StyleInclude` compiles and then resolves none of the keys.

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="MyApp.App">
  <Application.Styles>
    <FluentTheme />
  </Application.Styles>
  <Application.Resources>
    <ResourceDictionary>
      <ResourceDictionary.MergedDictionaries>
        <ResourceInclude Source="avares://Enigma.Avalonia.Desktop/Themes/Fluent.axaml" />
      </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
  </Application.Resources>
</Application>
```

To use your own accent colour, add `<theming:AccentPalette Accent="#7A5AF8" />` on the line after the
`ResourceInclude`, with `xmlns:theming="using:Enigma.Avalonia.Desktop.Theming"`.

**2. Register the six services** as singletons.

```csharp
using Enigma.Avalonia.Desktop.Services;
using Microsoft.Extensions.DependencyInjection;

services.AddSingleton<INavigationService, NavigationService>();
services.AddSingleton<IContentDialogService, ContentDialogService>();
services.AddSingleton<IOverlayService, OverlayService>();
services.AddSingleton<IInfoBarService, InfoBarService>();
services.AddSingleton<IFileDialogService, FileDialogService>();
services.AddSingleton<IFolderDialogService, FolderDialogService>();
```

**3. Make the main window a `ShellWindow`.** It draws the title bar, paints itself from the theme,
and already holds the three host controls the services drive.

```xml
<shell:ShellWindow xmlns="https://github.com/avaloniaui"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:shell="using:Enigma.Avalonia.Desktop.Controls.Shell"
                   x:Class="MyApp.Views.MainWindow"
                   Title="My App">
  <!-- your application content -->
</shell:ShellWindow>
```

```csharp
using Enigma.Avalonia.Desktop.Controls.Shell;

namespace MyApp.Views;

public partial class MainWindow : ShellWindow
{
    public MainWindow() => InitializeComponent();
}
```

**4. Add the regions you want, then hand the hosts and the storage provider over**, at startup and
before the window is shown. A service whose host is still unregistered throws the moment a ViewModel
asks it for anything.

```csharp
mainWindow
    .AddTopMenuBar(menu => menu.Items.Add(new MenuItem { Header = "_File" }))
    .AddNavigationBar(navigation => navigation.Service = services.GetRequiredService<INavigationService>())
    .AddStatusBar(status => status.AddText("Ready"));

services.GetRequiredService<IContentDialogService>().RegisterHost(mainWindow.DialogHost);
services.GetRequiredService<IOverlayService>().RegisterHost(mainWindow.OverlayHost);
services.GetRequiredService<IInfoBarService>().RegisterHost(mainWindow.InfoBarHost);
services.GetRequiredService<IFileDialogService>().SetStorageProvider(mainWindow.StorageProvider);
services.GetRequiredService<IFolderDialogService>().SetStorageProvider(mainWindow.StorageProvider);
```

Every region is optional: without the three `Add…` lines the window is a title bar above your
content. With a navigation service, the rail shows the service's entries and the window shows its
current page.

Keeping a plain `Window` instead? Place a `ContentDialog`, an `Overlay` and an `InfoBar` as the last
children of its root `Panel` and register those; the dialogs guide has the markup.

**5. Inject a service and await it.** The ViewModel never sees a `Window`.

```csharp
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;

public class MainWindowViewModel : ObservableObject
{
    private readonly IContentDialogService _dialogService;

    public MainWindowViewModel(IContentDialogService dialogService)
    {
        _dialogService = dialogService;
        DeleteCommand = new AsyncRelayCommand(OnDeleteAsync);
    }

    public AsyncRelayCommand DeleteCommand { get; }

    private async Task OnDeleteAsync()
    {
        var result = await _dialogService.ShowAsync(dialog =>
        {
            dialog.Title = "Delete the project?";
            dialog.PrimaryButtonText = "Delete";
            dialog.CloseButtonText = "Cancel";
        });

        if (result == DialogResult.Primary)
        {
            // delete it
        }
    }
}
```

## Documentation

Per-category guides — each with the controls or operations the family offers, its key types, and
copy-pasteable samples verified against the public API — live under `docs/guides/` in the
repository, indexed by `docs/guides/README.md`. They cover theming, the shell window, navigation,
the ribbon, docking,
the editors, settings cards, collection views, the dialog/overlay/info-bar trio, the file and
folder pickers, and the mobile theme.

Start with the theming guide: nothing in this library renders correctly until its theme dictionary
is merged, so every other guide assumes you have done that and does not repeat it.

## License

Enigma.Avalonia.Desktop is released under the [MIT License](https://licenses.nuget.org/MIT).
