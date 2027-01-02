# FEATURE-7918-PHASE03 — Title bar button control

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-corners-shadow-buttons

## Summary

The library has a button for the title bar of a `ShellWindow`: `ShellTitleBarButton`, in
`Enigma.Avalonia.Desktop.Controls.Shell`. It is a `Button` with a theme of its own: flat and square,
the hover and pressed fills of the window's own buttons, at least as wide as one of them (46), its
content in the foreground colour and in the tertiary one when disabled. It is as high as the bar, in
either slot, alone or in a horizontal panel of several, without a style of the application's.

The height is the point. The title bar's slots centre what they hold, so a control there is as high
as it asks to be: a plain `Button` styled to stretch, as the guide taught, stayed 16 px high in a bar
of 44. The new button asks for all the height it is offered while its `VerticalAlignment` is
`Stretch`. The slots are unchanged, so text, a text box or anything else already in one is laid out
as before.

## Files touched

- **Created** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellTitleBarButton.cs`,
  `src/Enigma.Avalonia.Desktop/Themes/Controls/Shell/ShellTitleBarButton.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellTitleBarButtonTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Themes/Fluent.axaml`,
  `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellWindow.cs` (XML docs of the two slots),
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs`, `docs/guides/shell.md`,
  `docs/roadmap.md`, `docs/plan/FEATURE-7918.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Horizontal alignment | `Left`, set by the theme | Not in the plan. The leading slot takes all the room the bar has left and stretches its content: a button with the default alignment covered the whole of it, and left nothing to drag the window by. A test double-clicks the rest of the slot and expects the window to maximize |
| Where the fills are set | On the template's presenter, by state; the control's `Background` is the colour at rest | A button the application gives a `Background` still answers to the pointer, as Fluent's does. A test covers it |
| Keyboard focus, when the application makes the button a tab stop | Nothing added | Avalonia draws its own focus frame around it, seen on a rendered frame |
| The guide's example | Two buttons in a horizontal panel, an icon one with a tooltip and an automation name, and a text one | It shows the two forms, and the panel is the part an application would otherwise have to find out |

## Deviations & follow-ups

- `HorizontalAlignment="Left"` was added to the theme (table above); the plan's §3.3 now says so.
- The window's own buttons are still `Button.chrome`, styled inside the window's template, and the
  trailing slot keeps its 8 px margin: an application's button does not touch the panel button.
  Both were out of scope.
- An application that copied the 1.5 guide's `Button.title-bar` style keeps what it had, a short
  button: the fix is to use the control. The next release notes have to say so, and `README.md` can
  name the control in its feature list then; neither was made wrong by this dev.
- There is no toggle or drop-down variant. `Flyout` works, as on any `Button`.

## Documentation sweep

`docs/guides/shell.md`: *Your own items in the title bar* uses the control and no longer gives a
style to copy; the two slot rows of the property table; *Key types*; the headless row of *What was
verified*; a note on how the button takes its height and its width. `README.md`, `CLAUDE.md`,
`docs/guides/README.md` and `docs/guides/theming.md` say nothing the dev made wrong.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7918-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors, no `AVLN`
  warning; `dotnet test --solution Enigma.Avalonia.slnx` 758 passed, 0 failed, 0 skipped.
- Tests added: `ShellTitleBarButtonTests`, 17 cases: the top and the height of the panel button in
  either slot; several in a panel; a bar height changed while the window is shown; at least 46 wide;
  the leading slot left to the title bar; another vertical alignment, no height limit, an explicit
  height; flat, hover, pressed; the fill as large as the button; disabled; a background of the
  application's; not a tab stop, and the focus left alone; the command, and a double-click that is
  not the title bar's; disabled while a dialog is open; text in a slot still centred at its own
  height. `ControlCatalog` lists the control, which adds 2 cases of `ControlTemplateTests`.
- The height tests were run once against the class with its height rule taken out: 5 of the 17
  failed, so they do test it.
- **Rendered frames** (headless Skia, nothing on the desktop session), Dark and Light: a title bar
  with a button in the leading slot and two in the trailing one, at rest, each under the pointer,
  pressed, the window's panel button under the pointer for comparison, and all of them disabled by an
  open dialog. Read from the live window: each button 43 high at the top of a 44 px bar, the icon one
  46 wide. Checked by eye: the fills are those of the panel button and as high.
- **Not exercised:** a real pointer on the X11 backend (no tool for synthetic pointer input here);
  Windows and macOS.
- Fix cycles used: 1 of 3 (an XML doc reference that did not resolve: `Avalonia.Input…` inside the
  library's namespace, gotcha 1 of `CLAUDE.md`).
