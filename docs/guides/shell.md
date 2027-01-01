# Shell window

`ShellWindow` is a window that draws its own title bar and offers the regions a desktop application
is usually built from — a menu bar, a navigation bar, a status bar and a right panel — around your
content. Derive your main window from it and the frame of the application is done.

Only the title bar is fixed. Every region is a property that is empty by default and takes no room
while it is: a `ShellWindow` that sets none of them is a title bar above its `Content`, and that
content can be anything at all. A region is filled in XAML like any other content property, or at
startup with one line of code: `AddTopMenuBar`, `AddNavigationBar`, `AddStatusBar`, `AddRightPanel`.

The window also owns the three host controls the dialog, overlay and info bar services drive. Its
markup places none: hand `DialogHost`, `OverlayHost` and `InfoBarHost` to the services at startup,
and they show over everything below the title bar.

## Regions

| Region | Property | Or, at startup | Where it goes |
|--------|----------|----------------|---------------|
| Title bar | `TitleBarIcon`, `Title`, `TitleBarLeadingContent`, `TitleBarTrailingContent` | — | Always there. From the left: icon, title, menu (if placed there), leading content. From the right: close, maximize, minimize, the panel button, trailing content. |
| Menu bar | `MenuBar` | `AddTopMenuBar` | `MenuBarPlacement`: a row of its own below the title bar, or in the title bar after the title. |
| Navigation bar | `NavigationBar` | `AddNavigationBar` | `NavigationBarPlacement`: left, top, right or bottom of the content. |
| Status bar | `StatusBar` | `AddStatusBar` | Along the bottom, over the whole width. |
| Right panel | `RightPanel` | `AddRightPanel` | Right of the navigation bar and the content, from the menu row down to the status bar, while `IsRightPanelOpen`. |
| Content | `Content` | `AddNavigationBar` with a `Service` | The room that is left. |
| Dialog, overlay, info bar | `DialogHost`, `OverlayHost`, `InfoBarHost` | — | Over everything below the title bar. Read-only: the window creates them. |

The window's own properties, beyond those of `Window`:

| Property | Type | Default | Role |
|----------|------|---------|------|
| `TitleBarIcon` | `object?` | `null` | Drawn before the title: an `Image`, a `PathIcon`, any content. `Window.Icon` is the task bar's icon and cannot be drawn in a window. |
| `IsTitleVisible` | `bool` | `true` | Whether `Title` is written in the title bar. |
| `TitleBarLeadingContent` | `object?` | `null` | Your items after the title: a search box, a few `ShellTitleBarButton`s. Takes the room left before the trailing content. |
| `TitleBarTrailingContent` | `object?` | `null` | Your items before the window buttons: an account button, a help button, as `ShellTitleBarButton`s. |
| `TitleBarHeight` | `double` | `44` | Height of the title bar. |
| `CornerRadius` | `CornerRadius` | `8` | Inherited from `Window`; the shell's theme sets it to the radius of the library's cards and dialogs. The radius of the window's corners where Avalonia draws the frame itself; see the notes. |
| `MenuBar` | `object?` | `null` | The menu bar, usually a `Menu`. |
| `MenuBarPlacement` | `ShellMenuBarPlacement` | `BelowTitleBar` | `BelowTitleBar` or `InTitleBar`. |
| `NavigationBar` | `object?` | `null` | The navigation bar, usually a `NavigationView`. |
| `NavigationBarPlacement` | `Dock` | `Left` | The side of the content the navigation bar sits on. |
| `StatusBar` | `object?` | `null` | The status bar, usually a `ShellStatusBar`. |
| `RightPanel` | `object?` | `null` | Content of the right panel. While `null` there is no panel, and no button for it in the title bar. |
| `RightPanelTitle` | `string?` | `null` | Written at the top of the panel, beside its close button. |
| `RightPanelWidth` | `double` | `320` | Width of the panel. |
| `IsRightPanelOpen` | `bool` | `false` | Whether the panel is shown. Binds two-way by default: the panel's close button and the title bar's button change it. |
| `IsRightPanelToggleVisible` | `bool` | `true` | Whether the title bar has a button that opens and closes the panel. |
| `DialogHost` | `ContentDialog` | — | For `IContentDialogService.RegisterHost`. |
| `OverlayHost` | `Overlay` | — | For `IOverlayService.RegisterHost`. |
| `InfoBarHost` | `InfoBar` | — | For `IInfoBarService.RegisterHost`. |

The four methods each take an action on an options object, fill the region, and return the window,
so they chain. Every options object exposes the real control it is about to place: nothing of
Avalonia's `Menu` or of the library's `NavigationView` is hidden behind it.

| Method | Options | Members |
|--------|---------|---------|
| `AddTopMenuBar` | `ShellMenuBarOptions` | `Menu` — the `Menu` itself; `Items` — its items; `Placement`. |
| `AddNavigationBar` | `ShellNavigationBarOptions` | `View` — the `NavigationView` itself; `Placement`; `DisplayMode`, `PaneSize` and `Logo`, which forward to the rail; `Service` — an `INavigationService` to follow. |
| `AddStatusBar` | `ShellStatusBarOptions` | `StatusBar` — the `ShellStatusBar` itself; `LeftItems`, `RightItems`; `AddText(text, right)`, which adds a `TextBlock` and returns it. |
| `AddRightPanel` | `ShellRightPanelOptions` | `Content`, `Title`, `Width` (320), `IsOpen` (`false`), `IsToggleVisible` (`true`). |

## Key types

| Type | Namespace | Role |
|------|-----------|------|
| `ShellWindow` | `Enigma.Avalonia.Desktop.Controls.Shell` | The window. Derive your main window from it. |
| `ShellWindowExtensions` | `Enigma.Avalonia.Desktop.Controls.Shell` | The four `Add…` methods, as extension members of `ShellWindow`. |
| `ShellMenuBarPlacement` | `Enigma.Avalonia.Desktop.Controls.Shell` | `BelowTitleBar` or `InTitleBar`. |
| `ShellTitleBarButton` | `Enigma.Avalonia.Desktop.Controls.Shell` | A `Button` for the title bar's two slots: flat, and as high as the bar, like the window's own buttons. |
| `ShellStatusBar` | `Enigma.Avalonia.Desktop.Controls.Shell` | A bar with items at its two ends: `LeftItems` (its XAML content) and `RightItems`. |
| `ShellMenuBarOptions`, `ShellNavigationBarOptions`, `ShellStatusBarOptions`, `ShellRightPanelOptions` | `Enigma.Avalonia.Desktop.Controls.Shell` | What the four methods hand to your action. |

## Usage

### A title bar above your own content

The smallest shell. The root element and the base class of the code-behind are both `ShellWindow`.
No `Background` is set: unlike a plain `Window`, the shell's theme paints the window.

```xml
<shell:ShellWindow xmlns="https://github.com/avaloniaui"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:shell="using:Enigma.Avalonia.Desktop.Controls.Shell"
                   x:Class="MyApp.Views.MainWindow"
                   Title="My App"
                   Width="1100"
                   Height="700">

  <!-- The window's content: a page, a docking host, a whole layout of your own. -->
  <TextBlock Text="Anything at all goes here."
             HorizontalAlignment="Center"
             VerticalAlignment="Center" />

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

### Adding the regions at startup

One line per region, in the composition root, before the window is shown. The same place registers
the window's three hosts with their services — and the storage provider, if you use the pickers.

```csharp
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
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
            var collection = new ServiceCollection();
            collection.AddSingleton<INavigationService, NavigationService>();
            collection.AddSingleton<IContentDialogService, ContentDialogService>();
            collection.AddSingleton<IOverlayService, OverlayService>();
            collection.AddSingleton<IInfoBarService, InfoBarService>();
            collection.AddSingleton<MainWindowViewModel>();
            collection.AddSingleton<MainWindow>();

            IServiceProvider services = collection.BuildServiceProvider();
            var mainWindow = services.GetRequiredService<MainWindow>();

            // The ViewModel fills the navigation service's entries: see the next section.
            mainWindow.DataContext = services.GetRequiredService<MainWindowViewModel>();

            mainWindow
                .AddTopMenuBar(menu =>
                {
                    menu.Items.Add(new MenuItem
                    {
                        Header = "_File",
                        Items = { new MenuItem { Header = "E_xit", Command = new RelayCommand(mainWindow.Close) } },
                    });
                })
                .AddNavigationBar(navigation =>
                {
                    navigation.Service = services.GetRequiredService<INavigationService>();
                    navigation.DisplayMode = NavigationDisplayMode.SmallIconWithTitleBeside;
                })
                .AddStatusBar(status =>
                {
                    status.AddText("Ready");
                    status.AddText("Version 1.0", right: true);
                })
                .AddRightPanel(panel =>
                {
                    panel.Title = "Details";
                    panel.Content = new TextBlock { Text = "Nothing selected.", Margin = new Thickness(16) };
                });

            // The shell's own hosts: nothing to place in the window's markup.
            services.GetRequiredService<IContentDialogService>().RegisterHost(mainWindow.DialogHost);
            services.GetRequiredService<IOverlayService>().RegisterHost(mainWindow.OverlayHost);
            services.GetRequiredService<IInfoBarService>().RegisterHost(mainWindow.InfoBarHost);

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
```

Leave a line out and that region is not there. Leave all four out and the window is the one of the
previous section.

Properties that belong to a host rather than to one dialog — the six `Dialog*` sizes, for instance —
are set on the host in the same place: `mainWindow.DialogHost.DialogMaxWidth = 900;`.

### Following the navigation service

With `navigation.Service` set, the rail and the window follow the service: the rail shows its
`Items` and `FooterItems`, the rail's selection and the service's are one, and the window's `Content`
is the service's `CurrentPage`. Nothing is bound by hand. The entries are the application's, filled
as the [navigation guide](navigation.md) describes:

```csharp
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;
using MyApp.Views;

namespace MyApp.ViewModels;

public class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel(INavigationService navigation)
    {
        navigation.Items.Add(new NavigationItem
        {
            Header = "Home",
            IconData = Geometry.Parse("M12,3L2,12H5V20H10V14H14V20H19V12H22L12,3Z"),
            PageType = typeof(HomePageView),
            PageViewModelType = typeof(HomePageViewModel),
        });
        navigation.FooterItems.Add(new NavigationItem
        {
            Header = "Settings",
            IconData = Geometry.Parse("M12,2L22,12L12,22L2,12L12,2Z"),
            PageType = typeof(SettingsPageView),
            PageViewModelType = typeof(SettingsPageViewModel),
        });

        // Opens the first page: the window shows it as soon as AddNavigationBar has run.
        navigation.SelectedItem = navigation.Items[0];
    }
}
```

A rail added this way also follows `NavigationBarPlacement`: at the top and at the bottom it lies
down, and on every side it draws its separator towards the content.

Without a `Service`, `AddNavigationBar` places the rail and nothing more: fill
`navigation.View.Items`, and set the window's `Content` yourself.

### Your own items in the title bar

The title bar has three places for the application: an icon before the title, a slot after the
title, and a slot before the window buttons. All three are content, so they are written in XAML.

```xml
<shell:ShellWindow xmlns="https://github.com/avaloniaui"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:shell="using:Enigma.Avalonia.Desktop.Controls.Shell"
                   xmlns:vm="using:MyApp.ViewModels"
                   x:Class="MyApp.Views.ToolWindow"
                   x:DataType="vm:ToolWindowViewModel"
                   Title="My App"
                   Width="1100"
                   Height="700">

  <shell:ShellWindow.TitleBarIcon>
    <PathIcon Data="M12,2L2,7L12,12L22,7L12,2Z"
              Width="16"
              Height="16"
              Foreground="{DynamicResource EnigmaAccentBrush}" />
  </shell:ShellWindow.TitleBarIcon>

  <shell:ShellWindow.TitleBarLeadingContent>
    <TextBox Text="{Binding SearchText}"
             PlaceholderText="Search"
             Width="260"
             Margin="12,0"
             HorizontalAlignment="Left"
             VerticalAlignment="Center" />
  </shell:ShellWindow.TitleBarLeadingContent>

  <!-- Buttons made for the title bar: flat and as high as the bar, like the window buttons beside
       them, with no style of yours. One goes in a slot as it is; several go in a horizontal panel. -->
  <shell:ShellWindow.TitleBarTrailingContent>
    <StackPanel Orientation="Horizontal">
      <shell:ShellTitleBarButton Command="{Binding HelpCommand}"
                                 ToolTip.Tip="Help"
                                 AutomationProperties.Name="Help">
        <PathIcon Data="M11,7H13V9H11V7M11,11H13V17H11V11M12,2A10,10 0 1,0 12,22A10,10 0 1,0 12,2Z"
                  Width="16"
                  Height="16" />
      </shell:ShellTitleBarButton>
      <shell:ShellTitleBarButton Content="Account"
                                 Command="{Binding AccountCommand}" />
    </StackPanel>
  </shell:ShellWindow.TitleBarTrailingContent>

  <TextBlock Text="{Binding SearchText}"
             HorizontalAlignment="Center"
             VerticalAlignment="Center" />

</shell:ShellWindow>
```

A `ShellTitleBarButton` is a `Button` — `Command`, `Content`, `Click` and `Flyout` are the button's —
with the look of the window's own buttons: no fill at rest, their fill under the pointer and when
pressed, at least as wide as one of them (46), and as high as the bar whatever `TitleBarHeight` is.
It needs no style. While a dialog or an overlay is open it is disabled with your other items, and
stays flat. Like the window's buttons it is not a tab stop, and a click on it leaves the keyboard
focus in the page; set `Focusable="True"` to make it one. Give an icon-only button a tooltip and an
`AutomationProperties.Name`: the library cannot know what it does.

Anything else in a slot is centred at its own height: the search box above is as high as a text box,
and a plain `Button` is as high as a button. That is why the title bar has a button of its own.

Dragging the title bar moves the window and double-clicking it maximizes or restores it — but a
press on a button, or on something that can take the keyboard focus, is that control's own. The
search box and the buttons above work as they do anywhere else, and so does a menu placed in the
title bar. An element that cannot take the focus and still has to keep its presses — a `Border` with
a pointer handler — opts out with Avalonia's own attached property:

```xml
<shell:ShellWindow xmlns="https://github.com/avaloniaui"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:chrome="using:Avalonia.Controls.Chrome"
                   xmlns:shell="using:Enigma.Avalonia.Desktop.Controls.Shell"
                   x:Class="MyApp.Views.BadgeWindow"
                   Title="My App">

  <shell:ShellWindow.TitleBarTrailingContent>
    <!-- Not focusable, so the title bar would take the press as the start of a drag. -->
    <Border chrome:WindowDecorationProperties.ElementRole="User"
            Background="{DynamicResource EnigmaAccentBrush}"
            CornerRadius="12"
            Width="24"
            Height="24"
            Margin="8,0"
            VerticalAlignment="Center"
            PointerPressed="OnBadgePressed" />
  </shell:ShellWindow.TitleBarTrailingContent>

</shell:ShellWindow>
```

### The regions in XAML

Every region is a content property, so a shell can be written without a line of C#. This is the
form to use when the regions bind to a ViewModel, or hold controls of your own: nothing requires a
`Menu`, a `NavigationView` or a `ShellStatusBar` in them.

```xml
<shell:ShellWindow xmlns="https://github.com/avaloniaui"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:nav="using:Enigma.Avalonia.Desktop.Controls.Navigation"
                   xmlns:shell="using:Enigma.Avalonia.Desktop.Controls.Shell"
                   xmlns:vm="using:MyApp.ViewModels"
                   x:Class="MyApp.Views.MarkupWindow"
                   x:DataType="vm:MarkupWindowViewModel"
                   Title="My App"
                   MenuBarPlacement="InTitleBar"
                   NavigationBarPlacement="Right"
                   RightPanelTitle="Inspector"
                   RightPanelWidth="280"
                   IsRightPanelOpen="{Binding IsInspectorOpen}"
                   Content="{Binding Navigation.CurrentPage}"
                   Width="1100"
                   Height="700">

  <shell:ShellWindow.MenuBar>
    <Menu>
      <MenuItem Header="_File">
        <MenuItem Header="_Save" Command="{Binding SaveCommand}" />
      </MenuItem>
      <MenuItem Header="_View">
        <MenuItem Header="_Inspector" Command="{Binding ToggleInspectorCommand}" />
      </MenuItem>
    </Menu>
  </shell:ShellWindow.MenuBar>

  <!-- A rail placed through the property is left as it is: on the right, the separator is moved to
       its left edge by hand. AddNavigationBar does this for you. -->
  <shell:ShellWindow.NavigationBar>
    <nav:NavigationView Items="{Binding Navigation.Items}"
                        FooterItems="{Binding Navigation.FooterItems}"
                        SelectedItem="{Binding Navigation.SelectedItem}"
                        DisplayMode="LargeIconWithTooltip"
                        BorderThickness="2,0,0,0" />
  </shell:ShellWindow.NavigationBar>

  <shell:ShellWindow.StatusBar>
    <shell:ShellStatusBar>
      <!-- The bar's content is its left end. -->
      <TextBlock Text="{Binding Status}" />

      <shell:ShellStatusBar.RightItems>
        <TextBlock Text="UTF-8" />
        <TextBlock Text="Ln 1, Col 1" />
      </shell:ShellStatusBar.RightItems>
    </shell:ShellStatusBar>
  </shell:ShellWindow.StatusBar>

  <shell:ShellWindow.RightPanel>
    <TextBlock Text="{Binding Status}"
               Margin="16"
               TextWrapping="Wrap" />
  </shell:ShellWindow.RightPanel>

</shell:ShellWindow>
```

`IsRightPanelOpen` binds two-way without saying so: the ViewModel opens and closes the panel, and it
hears about it when the user does — with the button in the title bar, or the one in the panel.

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Services;

namespace MyApp.ViewModels;

public class MarkupWindowViewModel : ObservableObject
{
    public MarkupWindowViewModel(INavigationService navigation)
    {
        Navigation = navigation;
        SaveCommand = new RelayCommand(OnSave);
        ToggleInspectorCommand = new RelayCommand(() => IsInspectorOpen = !IsInspectorOpen);
    }

    public INavigationService Navigation { get; }

    public RelayCommand SaveCommand { get; }

    public RelayCommand ToggleInspectorCommand { get; }

    public bool IsInspectorOpen { get; set => SetProperty(ref field, value); }

    public string Status { get; private set => SetProperty(ref field, value); } = "Ready";

    private void OnSave() => Status = "Saved";
}
```

### A window that configures itself

The four methods can be called from the window's own constructor. They are extension members, so
inside the class the receiver has to be written: `this.AddStatusBar(…)`, not `AddStatusBar(…)`.

```csharp
using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.Shell;

namespace MyApp.Views;

public partial class EditorWindow : ShellWindow
{
    private readonly TextBlock _position = new() { Text = "Ln 1, Col 1" };

    public EditorWindow()
    {
        InitializeComponent();

        this.AddStatusBar(status =>
        {
            // A text that never changes, at the left end.
            status.AddText("Ready");

            // An item the window keeps, to change it later. Any control can be an item.
            status.RightItems.Add(_position);
        });
    }

    public void ShowPosition(int line, int column) => _position.Text = $"Ln {line}, Col {column}";
}
```

### Changing the shell while the application runs

The regions are ordinary properties: assign them whenever you like. Setting one to `null` takes the
region away, with its room; assigning it again brings it back.

```csharp
using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.Shell;

namespace MyApp;

public static class ShellLayouts
{
    // The menu joins the title bar, the rail moves to the top, the status bar goes.
    public static void Compact(ShellWindow window)
    {
        window.MenuBarPlacement = ShellMenuBarPlacement.InTitleBar;
        window.NavigationBarPlacement = Dock.Top;
        window.StatusBar = null;
        window.IsRightPanelOpen = false;
    }
}
```

## What was verified, and where

The shell relies on window behaviour that differs between systems. This is what has been seen
working, and what has not.

| Where | What was run | Result |
|-------|--------------|--------|
| Avalonia's headless platform | The library's test suite, and rendered frames of every region in the Dark and Light variants | All regions, both menu places, the four rail sides, the hosts, the title bar's press rule, maximize and restore, the two-way panel binding. Title bar buttons in both slots: at rest, under the pointer, pressed, and disabled by a dialog. |
| Linux, X11 (Avalonia's X11 backend under KWin 6.8, through XWayland) | A shell with every region, and the showcase application, on a real window | No system title bar is drawn; Avalonia draws the border and the shadow, and the shadow fades out inside its 40 px, in both variants. The corners of the border, of the shadow and of the content are rounded, square while the window is maximized, and rounded again once it is restored; a `CornerRadius` changed while the window is shown is followed. The grips the window is resized by, read from the live window and hit at points across the room, cover the border and the 8 px next to it on every side, and nothing further out; a corner answers up to 16 px along each edge, and not over the content; the same after maximize and restore. The minimize, maximize, restore and close buttons act on the window. Menus open in real popups, a dialog opens over the content, the panel opens and closes. |
| Linux, X11 | Dragging the title bar, double-clicking it, resizing by the border, with a real pointer | **Not exercised.** The code path is covered on the headless platform only. |
| Windows | — | **Not run.** |
| macOS | — | **Not run.** |

On Windows and macOS the shell uses the same cross-platform window API as everywhere —
`WindowDecorations.BorderOnly`, `ExtendClientAreaToDecorationsHint`, `BeginMoveDrag`, `WindowState` —
but what those systems make of it (the frame, the shadow, snapping, and on macOS the absence of the
system's own buttons on the left) has not been looked at. Try your application on them before you
ship there.

## Notes

- A press in the title bar belongs to the first of these it meets, going up from what was pressed:
  a control that can take the keyboard focus, an element marked
  `WindowDecorationProperties.ElementRole="User"`, or the title bar itself — which then moves the
  window, or maximizes it on a double-click. A press in a popup opened from the title bar, a menu's
  for instance, never reaches the title bar.
- A `ShellTitleBarButton` asks for all the height it is offered while its `VerticalAlignment` is
  `Stretch`, its default: the slots centre their content, so that is what makes it as high as the
  bar, alone or in a horizontal panel. With another alignment, or a `Height`, it is a smaller button
  centred in the bar. It is as wide as its content and sits at the left of the room it is given
  (`HorizontalAlignment="Left"`): the leading slot takes all the room the bar has left, and the rest
  of it still moves the window. Its template has one part, `PART_ContentPresenter`, which carries
  the fill; the `Background` you set is its colour at rest.
- While a dialog or an overlay is open, your items in the title bar and the panel button are
  disabled, and so is a menu placed there. The window can still be moved, minimized, maximized and
  closed: the hosts cover everything *below* the title bar. The window carries the `:modal`
  pseudo-class meanwhile.
- The hosts are created by the window and cannot be replaced. The services hold one host each, so
  one `ShellWindow` at a time can be the application's dialog surface; see
  [dialogs, overlay and info bar](dialogs-overlay-infobar.md).
- `AddNavigationBar` with a `Service` needs a service that raises `PropertyChanged` —
  `INavigationService` has no change event of its own. The library's `NavigationService` does; another
  implementation must implement `INotifyPropertyChanged`, or the call throws an `ArgumentException`
  before it touches the window.
- With a `Service`, the window's `Content` is the service's: a value you assign is replaced by the
  next navigation. Before the service has a page, the content you set stays.
- The window stops following the service when it closes, or when its `NavigationBar` is replaced or
  set to `null`. The rail is then emptied, because an entry is a control and can be in one rail only:
  the service's entries are free for the next window.
- A closed `ShellWindow` whose rail followed a service that is still alive may stay in memory until
  those entries are drawn in another window. That is Avalonia's compositor keeping the last parent of
  a control that is no longer rendered, and it concerns any control an application keeps after
  closing its window. An application with one main window is not affected.
- A rail added with `AddNavigationBar` follows `NavigationBarPlacement`: its `Orientation` and its
  `BorderThickness` are set for the side. A bar assigned to `NavigationBar` is placed and otherwise
  left alone.
- Inside a class derived from `ShellWindow`, the four methods need their receiver: `this.AddTopMenuBar(…)`.
- The theme is looked up by `ShellWindow` for the class and for every class derived from it, so your
  `MainWindow` needs no theme of its own.
- The title bar stays in full screen; dragging and double-clicking it do nothing there.
- On X11 Avalonia draws the window's border and its shadow itself, and the shell themes both: the
  border takes `EnigmaBorderBrush`, and the shadow is a soft one with 40 px of room on every side.
  That room is part of the platform window, because Avalonia's X11 backend does not tell the window
  manager where the shadow is: a click in it does not reach a window behind, and the window manager
  places, snaps and tiles the window by its outer edge, shadow included. A maximized window has
  neither border nor shadow.
- Where Avalonia draws the frame, the window is resized from its border and from the 8 px next to
  it. Avalonia by itself resizes a window from the whole room of its shadow; the shell narrows the
  grips Avalonia lays around the window. A corner resizes the window in both directions from that
  band, up to 16 px along each of the two edges that meet at it; the content's own corner stays the
  content's. In the rest of the room the pointer keeps its arrow, and a press does nothing. That
  holds with a `WindowDecorationsTheme` of your own too, whatever room it gives the shadow; a room
  of 8 px or less is resized from as a whole.
- Where Avalonia draws the frame, the window has rounded corners: `CornerRadius`, 8 by default as
  for a dialog or a settings card, is the radius of the border, the shadow follows it, and the content
  is clipped to the inside of the border by the template's root, `PART_Frame`. Set `CornerRadius="0"`
  on the window for square corners. Maximized or in full screen the corners are square, whatever the
  radius. Where the system draws the frame, on Windows and macOS, the corners are the system's:
  `CornerRadius` changes nothing there, and the content is not clipped.
- To draw another border or another shadow, give the window a `WindowDecorationsTheme` of your own, a
  `ControlTheme` for Avalonia's `WindowDrawnDecorations`: the shell then leaves the decorations to it.
- The right panel has a fixed width, `RightPanelWidth`; the user cannot resize it, and it is always on
  the right.
- `ShellStatusBar` items are controls. Items at the left end are clipped when the bar is too narrow
  for both ends; those at the right end keep their room.
- The popups of a `Menu` keep Avalonia's own look; the shell styles the bar, not Avalonia's menus.
- The template exposes `PART_Frame`, `PART_TitleBar`, `PART_TitleBarIcon`, `PART_Title`, `PART_TitleBarMenu`,
  `PART_TitleBarLeadingContent`, `PART_TitleBarTrailingContent`, `PART_RightPanelToggleButton`,
  `PART_MinimizeButton`, `PART_MaximizeButton`, `PART_CloseButton`, `PART_MenuBar`,
  `PART_NavigationBar`, `PART_ContentPresenter`, `PART_StatusBar`, `PART_RightPanel`,
  `PART_RightPanelTitle`, `PART_RightPanelCloseButton`, `PART_RightPanelContent`, `PART_DialogHost`,
  `PART_OverlayHost` and `PART_InfoBarHost`. The window carries `:maximized`, `:modal`, `:menu-below`,
  `:menu-in-title-bar`, `:right-panel` and `:right-panel-open`; see [theming](theming.md) for the
  brush keys.
