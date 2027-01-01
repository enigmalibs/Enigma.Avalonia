# FEATURE-688D — Shell window with custom title bar

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-01-shell-nav-look

## 1. Objective

A developer builds an application on `ShellWindow`: a window that draws its own title bar (icon,
title, custom items, minimize, maximize or restore, close) and offers four optional regions, a top
menu, a navigation bar, a status bar and a right panel. Each region is added with one line at startup,
`shell.AddTopMenuBar(…)`, `shell.AddNavigationBar(…)`, `shell.AddStatusBar(…)`,
`shell.AddRightPanel(…)`, and is absent otherwise. The window's content stays entirely the
developer's; the title bar is the only fixed part.

## 2. Context & constraints

- Avalonia 12.1.4. `SystemDecorations` and the chrome hints of Avalonia 11 are gone; the window has
  `WindowDecorations` (`None`, `BorderOnly`, `Full`) and `ExtendClientAreaToDecorationsHint`, and any
  visual can carry a `WindowDecorationProperties.ElementRole`. Read from the 12.1.4 assemblies:
  - With `Full`, a platform that draws no title bar itself asks Avalonia to draw one, caption buttons
    included. With `BorderOnly` it never does, and border, shadow and resize grips stay.
  - Windows: extending the client area keeps the system frame; roles map to `HTCLOSE`,
    `HTMINBUTTON`, `HTMAXBUTTON`, and the pointer still reaches the element.
  - X11: extending the client area does nothing unless an experimental option is on. `BorderOnly`
    makes Avalonia draw border, shadow and grips itself. A press on a `TitleBar`-role element starts a
    window move and never reaches Avalonia, so a double-click cannot be seen.
- `Window.Icon` is a `WindowIcon`, which cannot be drawn: the title bar needs its own icon content.
- The library has no dependency on a DI container and must not gain one.
- Three services need a host control in the window (`RegisterHost`); today every application places
  the three hosts itself.
- `ResourceKeyTests`: one `ControlTheme` per template file, `Enigma*` brush keys only, every template
  merged in `Fluent.axaml`, every theme target in `ControlCatalog`. `ControlCatalog.Realise` puts a
  control inside a window, which a window cannot be.
- `Colors.axaml` and `Brushes.axaml` are compiled into the Mobile package too.
- No development machine for Windows or macOS is available to this run: live chrome behaviour
  (dragging, resizing, snapping) is not exercised on them.

## 3. Design

Namespace `Enigma.Avalonia.Desktop.Controls.Shell`.

### 3.1 `ShellWindow : Window`

Its theme sets `WindowDecorations="BorderOnly"` and `ExtendClientAreaToDecorationsHint="True"`, and
pads the root by `OffScreenMargin`. Layout, top to bottom:

```
title bar    [icon] [title] [menu, when placed here] [leading content] ··· [trailing content] [panel toggle] [–] [□] [×]
menu bar     (optional)
body         [navigation bar] [content] [right panel]      + dialog, overlay and info bar hosts above it
status bar   (optional)
```

| Property | Type | Default | Role |
|---|---|---|---|
| `TitleBarIcon` | `object?` | `null` | Content before the title: an `Image`, a `PathIcon`, anything |
| `IsTitleVisible` | `bool` | `true` | Whether `Title` is written in the title bar |
| `TitleBarLeadingContent` | `object?` | `null` | Custom items after the title |
| `TitleBarTrailingContent` | `object?` | `null` | Custom items before the caption buttons |
| `TitleBarHeight` | `double` | `40` | Height of the title bar |
| `MenuBar` | `object?` | `null` | The top menu, usually a `Menu` |
| `MenuBarPlacement` | `ShellMenuBarPlacement` | `BelowTitleBar` | Or `InTitleBar` |
| `NavigationBar` | `object?` | `null` | Usually a `NavigationView` |
| `NavigationBarPlacement` | `Dock` | `Left` | The side of the body it sits on |
| `StatusBar` | `object?` | `null` | Usually a `ShellStatusBar` |
| `RightPanel` | `object?` | `null` | The panel's content |
| `RightPanelTitle` | `string?` | `null` | Written in the panel's header |
| `RightPanelWidth` | `double` | `320` | Width of the panel |
| `IsRightPanelOpen` | `bool` | `false` | Two-way by default |
| `IsRightPanelToggleVisible` | `bool` | `true` | The toggle button in the title bar, shown when there is a panel |
| `DialogHost`, `OverlayHost`, `InfoBarHost` | the three host controls | created with the window | Handed to `RegisterHost` before the window is shown |

- The title bar moves the window on a left press (`BeginMoveDrag`) and toggles maximize on a
  double-click. It carries no `TitleBar` role, so it behaves the same on every platform.
- The caption buttons are `Button`s with `Click` handlers and the `MinimizeButton`, `MaximizeButton`
  and `CloseButton` roles. Minimize follows `CanMinimize`, maximize follows `CanMaximize`; the maximize
  glyph follows `WindowState`. They have automation names and no visible text.
- The title dims while the window is inactive.
- The hosts cover the body, not the title bar: the window can be moved and closed under a dialog.
- A region whose property is `null` takes no room.

### 3.2 `ShellStatusBar : TemplatedControl`

`LeftItems` and `RightItems`, two collections of controls, drawn at the two ends of a 26 px bar in the
secondary text tone.

### 3.3 Configuration methods

Extension members on `ShellWindow` (`ShellWindowExtensions`, same namespace; planned as instance methods,
see `docs/done/FEATURE-688D-PHASE03.md`), each returning the window, each taking an action that receives an
options object. Calling one again replaces the region.

| Method | Options | What the options give |
|---|---|---|
| `AddTopMenuBar` | `ShellMenuBarOptions` | `Menu` (the Avalonia `Menu` shown), `Items`, `Placement` |
| `AddNavigationBar` | `ShellNavigationBarOptions` | `View` (the `NavigationView` shown), `Placement`, `DisplayMode`, `PaneSize`, `Logo`, `Service` |
| `AddStatusBar` | `ShellStatusBarOptions` | `StatusBar` (the `ShellStatusBar` shown), `LeftItems`, `RightItems`, `AddText` |
| `AddRightPanel` | `ShellRightPanelOptions` | `Content`, `Title`, `Width`, `IsOpen`, `IsToggleVisible` |

`ShellNavigationBarOptions.Service` takes an `INavigationService`: the rail shows its entries, the two
selections follow each other, and the window's content shows `CurrentPage`. The window stops listening
when it closes or when the navigation bar is replaced.

`NavigationView` draws its separator on the side facing the content: its template takes
`BorderThickness` from the control, with today's values as theme defaults, and `AddNavigationBar` sets
it for the placement.

## 4. PHASE01 — Window and custom title bar

**Status:** DONE

1. `Controls/Shell/ShellWindow.cs`: the title bar properties, caption button and drag handling,
   `:maximized` pseudo-class.
2. `Themes/Controls/Shell/ShellWindow.axaml`, merged in `Fluent.axaml`.
3. Tests: template parts; title, icon and both content slots shown; `IsTitleVisible`; minimize,
   maximize, restore and close through the buttons; buttons hidden with `CanMinimize` / `CanMaximize`;
   the content presented. `ControlCatalog` learns to realise a window.

**Acceptance**
- [x] A `ShellWindow` with only `Title` and `Content` shows a title bar with three working buttons.
- [x] Nothing of the system title bar is requested (`BorderOnly`, client area extended).
- [x] Re-applying the template does not double a handler.

## 5. PHASE02 — Menu, navigation, status, right panel

**Status:** DONE

1. `ShellWindow`: the region properties, the three hosts, the right panel's toggle and close button.
2. `Controls/Shell/ShellStatusBar.cs`, `ShellMenuBarPlacement.cs`; `Themes/Controls/Shell/ShellStatusBar.axaml`.
3. Tests: each region present when set and collapsed when `null`; menu in both placements; navigation
   on the four sides; right panel opened, closed by its button, toggled from the title bar; the three
   services showing through the shell's hosts; status bar items at both ends.

**Acceptance**
- [x] Every region is optional and independent of the others.
- [x] A dialog shown through `IContentDialogService` appears inside the shell without any host in the
  application's own markup.
- [x] Region content inherits the window's `DataContext` and resources.

## 6. PHASE03 — Add… configuration API

**Status:** DONE

1. The four options classes and the four methods.
2. `NavigationView.axaml`: `BorderThickness` from the control, defaults unchanged.
3. Tests: each method fills its region from its options; a second call replaces the first; `null`
   action rejected; `Service` keeps rail, selection and content in step and is released on close and on
   replacement; the rail's separator faces the content on the four sides.

**Acceptance**
- [x] The four lines of the objective compile and produce a working shell.
- [x] A `ShellWindow` that calls none of them is a title bar and the developer's content.
- [x] A closed window is not kept alive by the navigation service: it stops listening to it, and the
  service's entries and page leave it. With Avalonia 12.1.4 the window object itself is collected only
  once those entries are drawn again (see `docs/done/FEATURE-688D-PHASE03.md`).

## 7. PHASE04 — Showcase runs on the shell

**Status:** TODO

1. `MainWindow` becomes a `ShellWindow`; `App.axaml.cs` adds menu, navigation, status bar and right
   panel with the four methods and registers the shell's hosts.
2. A *Shell* page that switches menu placement, navigation side and display mode, status bar and
   right panel while the application runs.

**Acceptance**
- [ ] Every existing page works as before inside the shell; the close confirmation still asks.
- [ ] The Shell page's switches act on the running window, checked on rendered frames.

## 8. PHASE05 — Shell guide and READMEs

**Status:** TODO

1. `docs/guides/shell.md` in the guides' shape; `docs/guides/README.md`; `README.md` features and quick
   start; `CLAUDE.md` architecture block; the navigation and dialogs guides where they describe host
   placement.

**Acceptance**
- [ ] Every snippet compiles against the public API.
- [ ] The guide says what was verified on which platform.

## 9. Out of scope

A user-resizable or left-side panel; a full-screen mode for the title bar; restyling Avalonia's `Menu`
popups to the palette; a DI extension method (`AddEnigmaShell`), since the library has no container;
the macOS traffic-light layout. Version number and release notes belong to the next release item.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| What the shell is | A `Window` subclass with a theme | The developer needs the window itself; XAML subclassing keeps working | A `UserControl` to drop in a plain window, which cannot draw the chrome |
| Decorations | `BorderOnly` with the client area extended | The only setting where no backend draws a second title bar | `Full` with a custom `WindowDecorationsTheme`, which puts the bar in a layer the application cannot fill |
| Dragging | `BeginMoveDrag` and a double-click handler | Identical on Windows, X11 and macOS | The `TitleBar` role, which swallows the press on X11 |
| Where the `Add…` methods live | On `ShellWindow` | One object to configure, as the draft sketches it | A separate builder; `IServiceCollection` extensions needing a new dependency |
| Shape of the configuration | Options objects exposing the real control | Discoverable shortcuts, and nothing of Avalonia's `Menu` or the rail is hidden | `Action<Menu>` alone, which leaves placement elsewhere; a menu mini-language |
| Hosts | Inside the shell, below the title bar | Removes boilerplate; a dialog never traps the window | Hosts left to the application; hosts over the title bar |
| Icon | `TitleBarIcon` as content | `WindowIcon` cannot be rendered | Reusing `Window.Icon` |
| Custom items | A leading and a trailing slot | Covers a search box, a toolbar, an account button without layout code | One stretching slot; three slots |
| Navigation side | Avalonia's `Dock` | No new enum for four well-known values | A shell-specific enum |
| Status bar | A small control with two item lists | Avalonia has none | A bare content slot only |
| Right panel | Fixed width, close button, title-bar toggle | What the draft names; resizing is a separate feature | A `GridSplitter` layout |
| Colours | Existing brushes only | The draft keeps the colours; no Mobile change | New title-bar colour keys |
| Visible strings | None hard-coded; automation names in English | The library has no localisation | Tooltips on the caption buttons |
