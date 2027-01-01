# FEATURE-688D-PHASE02 — Menu, navigation, status, right panel

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

`ShellWindow` gains its four optional regions — a menu bar (below the title bar, or in it), a navigation
bar on any side of the content, a status bar, and a right panel that opens and closes — and owns the
three host controls the dialog, overlay and info bar services need. `ShellStatusBar` is the bar made
for the bottom edge: items at its two ends. Everything is set through properties here; the `Add…`
methods come in PHASE03.

## Files touched

- **Created** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellMenuBarPlacement.cs`, `ShellStatusBar.cs`,
  `src/Enigma.Avalonia.Desktop/Themes/Controls/Shell/ShellStatusBar.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellProbe.cs`, `ShellWindowRegionTests.cs`,
  `ShellStatusBarTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellWindow.cs`,
  `src/Enigma.Avalonia.Desktop/Themes/Controls/Shell/ShellWindow.axaml`,
  `src/Enigma.Avalonia.Desktop/Themes/Fluent.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs`, `ShellWindowTests.cs`,
  `docs/roadmap.md`, `docs/plan/FEATURE-688D.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What the hosts cover | Everything below the title bar: menu row, navigation, content, right panel, status bar | A dialog must block the whole application, and the window must still be movable and closable while it is open |
| Title bar while a dialog or an overlay is open | `:modal` disables the title-bar menu, the two slots and the panel toggle; the window buttons stay | The title bar is above the hosts, so nothing else would stop a click there. An info bar disables nothing |
| How the menu bar and the hosts reach the template | `ShellWindow` sets the presenters' `Content` in code, clearing the previous place first | The menu has two places and a control has one parent; a `{TemplateBinding}` on both would attach it twice |
| Region visibility | Pseudo-classes `:menu-below`, `:menu-in-title-bar`, `:right-panel`, `:right-panel-open` | The theme, or an application's style, decides what they look like; the class only states the facts |
| Title bar and menu row | The title bar drops its bottom line while the menu is below it | The two rows read as one block with a single separator |
| The buttons of the shell | One `Button.chrome` style for the window buttons, the panel toggle and the panel's close button | Same flat look everywhere; none is a tab stop |
| Panel toggle | Accent-coloured glyph while the panel is open, grey while disabled | The button says what it will do without a second icon |
| `IsRightPanelOpen` | Two-way by default; the buttons use `SetCurrentValue` | A view model bound to it follows the user, and the binding survives the click |
| Navigation side | The window docks the bar and leaves its shape to it | Orientation of a `NavigationView` is `AddNavigationBar`'s job (PHASE03); any control can be a navigation bar |
| Status bar items | Two `AvaloniaList<Control>`, `LeftItems` being the content property | The house pattern (`RibbonGroup.Items`); text tone and size are inherited from the bar, so an item can override them |
| A press on a control in the title bar | Left alone when anything between the source and the title bar can take the focus or carries the platform's `User` role, and when the source is not drawn in the title bar at all | Found while testing the title-bar menu: an entry without a sub-menu, and every entry of an open popup, leave the press unhandled and act on the release; the window would have started a move, or maximized on a double-click. Three tests fail without the guard |

## Deviations & follow-ups

- The press guard above is not in the plan; it changes PHASE01's rule ("a control that handles the
  press keeps it") into a wider one, documented on the class. PHASE05's guide has to state it, with the
  `WindowDecorationProperties.ElementRole="User"` opt-out for an element that cannot take the focus.
- `ShellProbe` holds the helpers the two shell test classes share; `ShellWindowTests` lost its own copy.
- The right panel has a fixed width set by `RightPanelWidth`; resizing it by dragging stays out of
  scope (plan §9).
- Keyboard: while a dialog is open the menu row is covered but not disabled. The showcase's own hosts
  behave the same way today; nothing was changed in `ContentDialog`.

## Documentation sweep

Nothing that exists was made wrong by this dev. The guides, the README and `CLAUDE.md` do not describe
the shell yet: that is `FEATURE-688D-PHASE05`, once the `Add…` methods exist.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 657 passed, 0 failed, 0 skipped.
- Tests added: `ShellWindowRegionTests` (30 cases), `ShellStatusBarTests` (5), three cases in
  `ShellWindowTests` for the press guard, and the `ShellStatusBar` entry of `ControlCatalog`; the
  `ShellWindow` entry now sets every region and lists the 23 named parts.
- The three press tests (`APressOnAnElementWithTheUserRole_IsNotTheTitleBars` and the two
  `AMenuInTheTitleBar_*`) were run once with the guard disabled and failed, then the file was restored
  and the whole suite run again.
- Rendered off-screen (Avalonia.Headless with Skia), Dark and Light: all regions; menu in the title bar;
  navigation at the top and on the right; a dialog and an info bar shown through their services.
- **Run on the real X11 backend** (`Avalonia.X11.X11Window`) inside an off-screen KWin with its own D-Bus
  session, so nothing appeared on the desktop session: the full shell with the menu in the title bar;
  the panel toggle opens the panel; the *File* menu opens in a real popup window (`PopupRoot`) below the
  title bar; a dialog shown through `ContentDialogService` covers everything below the title bar and
  sets `:modal`; maximize, restore, minimize and close still work. Composited screenshots checked by eye.
- **Not exercised:** a real pointer (clicks were raised through `Click`, menus opened through
  `MenuItem.Open`; presses are covered headless); Windows and macOS, on which nothing was run.
- Fix cycles used: 1 of 3 (a `using` dropped from `ShellWindowTests` while moving its helpers).
