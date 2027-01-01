# FEATURE-688D-PHASE04 — Showcase runs on the shell

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

The showcase's main window is a `ShellWindow`. Its markup holds only the title bar's own items (mark,
page name, an *About* button); `App.axaml.cs` adds the menu, the rail, the status bar and the right
panel with the four `Add…` lines and registers the shell's three hosts. A new *Shell* page switches
every region while the application runs. Switching the rail's side uncovered a fault in
`NavigationView` — turning a rail that shows entries threw — which is fixed in the library's theme.

## Files touched

- **Created** in `samples/Enigma.Avalonia.Desktop.Showcase/`: `Services/ShellRegions.cs`,
  `ViewModels/ShellDemoPageViewModel.cs`, `ViewModels/PageInfoViewModel.cs`,
  `Views/ShellDemoPageView.axaml(.cs)`, `Views/PageInfoPanelView.axaml(.cs)`; and this file
- **Modified** in the showcase: `App.axaml.cs`, `ServiceCollectionExtensions.cs`,
  `Services/ShellSettings.cs`, `ViewModels/MainWindowViewModel.cs`, `ViewModels/HomePageViewModel.cs`,
  `Views/MainWindow.axaml(.cs)`, `Views/NavigationDemoPageView.axaml`, `Views/DummyPageView.axaml`
- **Modified** `src/Enigma.Avalonia.Desktop/Themes/Controls/Navigation/NavigationView.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/NavigationViewTests.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellNavigationServiceTests.cs`, `docs/roadmap.md`,
  `docs/plan/FEATURE-688D.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Where the regions' content is built | A `ShellRegions` singleton whose four `Configure…` methods are handed to the four `Add…` methods | `App.axaml.cs` stays the five-line wiring a reader copies, and the menu needs services (navigation, dialogs) that a static lambda in `App` would have to fetch by hand |
| How a page changes the window | Pages set `ShellSettings`; `ShellRegions.Follow` applies it to the window | The pattern PHASE02 of FEATURE-7D44 introduced for the display mode: a page ViewModel never sees the window |
| Taking a region away | The window's property is set to `null`, and set again to bring it back | That is what the property means; the controls are kept by `ShellRegions` in between |
| Title bar items | Written in `MainWindow.axaml` as property elements, with the window's own `Button.title-bar` style | The three slots are content properties: markup is their natural form, and it shows the other half of the API next to the `Add…` lines |
| The mark | An icon in the title bar (`TitleBarIcon`), no longer the rail's `Logo`; `MainWindowViewModel.Logo` removed | One mark is enough, and a ViewModel no longer builds a control |
| Default menu place | In the title bar | Saves a row; the Shell page switches it below |
| Right panel content | The page on screen and the names of its View and ViewModel types | Real use of a side panel, and useful to someone reading the showcase's source |
| `ShellRegions` takes `MainWindowViewModel` | Yes | The *Go* menu lists the page catalogue that ViewModel fills, so the order is now guaranteed by construction; it also supplies the one *About* command |
| Window height | 900 (was 800) | The title bar and the status bar are now inside the client area and the rail has one more entry: at 800 the rail scrolled |
| The rail fault | Fixed in the theme: the list's panel changes orientation instead of being replaced | See below |

## Deviations & follow-ups

- **Library fix in a showcase phase.** `NavigationView`'s horizontal style replaced the list's
  `ItemsPanel`. Entries are controls: with entries on screen, the new panel built its cells before the
  old ones had let go of them, and layout threw *"already has a visual parent"*. Nothing turned a
  populated rail before; `NavigationBarPlacement` does. The style now sets `Orientation` on the panel
  the list already has. Horizontal rails are therefore virtualised like vertical ones.
- A button placed in the title bar by an application has Fluent's look, including a grey box when a
  dialog disables the slot. The showcase styles its own (`Button.title-bar` in `MainWindow.axaml`).
  PHASE05's guide should show that style.
- Observed, not caused by this dev: `SIGTERM` stops the generic host (`Application is shutting down…`)
  but not the Avalonia lifetime; the window stays until it is closed.

## Documentation sweep

Nothing in `README.md`, `docs/guides/` or `CLAUDE.md` describes the showcase's window or the rail's
panel; nothing was made wrong. Four texts of the showcase itself said the rail is "on the left" and
now say "the rail".

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 698 passed, 0 failed, 0 skipped.
- Tests added: `TurningTheRail_WithEntriesOnScreen_KeepsThem` (`NavigationViewTests`) and
  `TheRailOfAService_MovesToAnotherSide_WithItsEntries` (3 cases, `ShellNavigationServiceTests`).
- Fix cycles used: 0 of 3. The rail fault was found on rendered frames, before the first full run.
- Rendered off-screen, Dark and Light, with the showcase wired as `App.axaml.cs` wires it:
  - each of the 12 pages selected in turn: the window's content is the page, the rail highlights it;
  - the Shell page's switches: panel open, menu below the title bar, rail on each of the four sides,
    three display modes, then menu, status bar and panel taken away and brought back;
  - the title bar's panel button writes `ShellSettings.IsRightPanelOpen` back (two-way binding);
  - the close button asks (*Quit the showcase*), *Cancel* keeps the window, *Leave* closes it;
  - an info bar, an overlay and the *About* dialog through the shell's hosts;
  - a 520 × 420 window: the rail scrolled to its end and back three times on each side, no fault.
- The real application (`Program.Main`, `App.axaml.cs`) was started once on the X11 backend inside an
  off-screen nested KWin: it shows the shell, 1280 × 900, as in the frames.
- **Not exercised:** pointer input on a real backend; Windows; macOS.
