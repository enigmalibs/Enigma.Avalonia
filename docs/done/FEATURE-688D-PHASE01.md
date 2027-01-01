# FEATURE-688D-PHASE01 — Window and custom title bar

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

`ShellWindow` is a `Window` that draws its own title bar: an icon, the title, a leading and a trailing
slot for the application's items, and the minimize, maximize or restore, and close buttons. Its theme
asks the platform for a border and no title bar. The regions below the title bar come in PHASE02.

## Files touched

- **Created** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellWindow.cs`,
  `src/Enigma.Avalonia.Desktop/Themes/Controls/Shell/ShellWindow.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellWindowTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Themes/Fluent.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs`, `ControlTemplateTests.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Themes/ThemeVariantTests.cs`, `docs/roadmap.md`,
  `docs/plan/FEATURE-688D.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Font of the window | The theme is `BasedOn` the platform theme's `Window` theme | A theme of its own lost the platform font family and size: every page changed font |
| Double-click | Every second press of a run toggles, not only the second | Four quick clicks maximize then restore, as on a system title bar |
| Window buttons and the keyboard | Not focusable | The system's are not tab stops either; the window keeps the platform's shortcuts |
| A press on a control in a slot | Left to the control when it handles it | A button or a text box in the title bar must work; plain text still drags the window |
| Border Avalonia draws on X11 | Themed from the platform theme's decorations, border brush replaced by `EnigmaBorderBrush`, built in code | The stock border is a bright line on the dark variant. A second `ControlTheme` in XAML is ruled out by `ResourceKeyTests` (one per file, targets of this library only) |
| Where that theme is set | At style priority, and only when none is set | A `WindowDecorationsTheme` the application gives the window wins |
| Full screen | The title bar stays, and a press on it does nothing | A full-screen title bar is out of scope (plan §9) |

## Deviations & follow-ups

- The plan did not foresee the drawn-border theme (see the table). It adds no public member.
- `ControlCatalog.Realise` shows a window as it is, and `RealiseTogether` hosts every control at once
  while showing windows on their own; `ThemeVariantTests` and `ControlTemplateTests` use it.
- With `BorderOnly`, Windows gives the window no system menu (no `WS_SYSMENU`): a right-click on the
  title bar shows nothing. Read from the 12.1.4 Win32 backend, not run.
- On Windows the top resize band lies inside the title bar, as for any window with an extended client
  area: the first pixels of the buttons resize instead of clicking. Read from the backend, not run.

## Documentation sweep

`CLAUDE.md` (architecture block) and the guides do not know the `Shell` folder yet. Not edited here:
they are the subject of `FEATURE-688D-PHASE05`, once the public API of the shell is complete. Nothing
that exists was made wrong by this dev.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 617 passed, 0 failed, 0 skipped.
- Tests added: `ShellWindowTests`, 29 cases, and the `ShellWindow` entry of `ControlCatalog` (template
  applied, parts, hosted with every other control, variant switch).
- Rendered off-screen (Avalonia.Headless with Skia), Dark and Light: bare window, and title bar with icon,
  search box and button, maximized.
- **Run on the real X11 backend** (`Avalonia.X11.X11Window`) inside an off-screen KWin 6.8.4 with its own
  D-Bus session, XWayland and XDG directories, so nothing appeared on the desktop session. Observed: no
  system title bar; `WindowDecorations=BorderOnly`, `IsExtendedIntoWindowDecorations=False` (X11 does not
  extend), client 900×560 inside a 918×578 frame (Avalonia's 1 px border and 8 px shadow); the maximize
  button gives `Maximized` at 1280×800 and then restores; the minimize button gives `Minimized`; the close
  button closes. Composited screenshots checked by eye, both variants.
- **Not exercised:** dragging and double-clicking with a real pointer (the buttons were clicked through
  their `Click` event; the double-click is covered headless); Windows and macOS, on which nothing was run.
- Fix cycles used: 2 of 3 (a namespace collision in the new test file; then the double-click run and a
  second test that hosts every control in one panel).
