# FEATURE-1ED3-PHASE03 — Rounded window corners

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-frame-polish

## Summary

Where Avalonia draws the frame of a `ShellWindow` itself (X11), the window has rounded corners, with
the radius of the editors: the shell's theme sets the window's inherited `CornerRadius` to 4. The
border Avalonia draws takes that radius, its shadow follows it, and the window's content is clipped to
the inside of the border by a new root of the template, `PART_Frame`.

The window follows the decorations Avalonia draws around it: while they have a border the content is
rounded, and when they have none (maximized, full screen, or a platform that draws the frame itself)
the content is square.

## Files touched

- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellCornerTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellChrome.cs`, `ShellWindow.cs`,
  `src/Enigma.Avalonia.Desktop/Themes/Controls/Shell/ShellWindow.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs`, `ShellDecorationsTests.cs`,
  `ShellProbe.cs`, `docs/guides/shell.md`, `docs/roadmap.md`, `docs/plan/FEATURE-1ED3.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How a changed `CornerRadius` reaches the drawn border | The theme binds the border's radius to the window's; the theme is given once | Replacing the theme on a shown window was tried first: Avalonia rebuilds the decorations and does not lay them out again, and the border and the shadow were gone (seen on X11). A binding changes nothing but the radius |
| Radius of the content | The window's, less half the border's thickness: 3.5 | Avalonia strokes a uniform border along its centre line (`BorderRenderHelper`, 12.1.4), so its inner edge turns with half a thickness less, not a whole one as the plan said |
| When the window looks for the decorations | Template applied, opened, its bounds changed, its state changed | The window is laid out inside the decorations: its bounds move when they come or go. No Avalonia event says so |
| Clip of the root | Always on, with a radius of 0 where nothing is rounded | Content drawn past the window's edge would otherwise paint over the shadow's room on X11 |
| Testing the window's reaction without a drawn frame | The test hands the window decorations of its own and switches their border on through Avalonia's registered, internal `EnabledParts` property | The headless platform draws no frame. The name and the flag are read from 12.1.4 and the test says so |

## Deviations & follow-ups

- The plan rebuilt the theme when the radius changed, and subtracted the whole thickness of the
  border; both were changed (table above), and the plan's §3.3 now says what was built.
- **An Avalonia defect worth reporting upstream:** replacing `Window.WindowDecorationsTheme` after the
  window is shown leaves the new decorations unmeasured, so nothing of them is drawn until the window
  is resized. An application that swaps the theme itself at run time will meet it.
- Windows and macOS: nothing of this applies there, by design, and nothing was run there. Windows 11
  and macOS round the frame themselves; Windows 10 frames are square.
- With Avalonia's experimental X11 option `EnableDrawnDecorations`, the client area extends under the
  decorations and the window is no longer laid out inside them. The shell did not handle that mode
  before this dev and does not now.
- The next release notes have to mention the rounded corners, `PART_Frame`, and that `CornerRadius`
  now means something on a `ShellWindow`.

## Documentation sweep

`docs/guides/shell.md`: `CornerRadius` in the property table, the X11 row of *What was verified*, a
note on where the corners are rounded, and `PART_Frame` in the list of parts. `README.md`, `CLAUDE.md`
and `docs/guides/theming.md` say nothing the dev made wrong.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-1ED3-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors (no `AVLN`
  warning on the library); `dotnet test --solution Enigma.Avalonia.slnx` 738 passed, 0 failed, 0
  skipped.
- Tests added: `ShellCornerTests`, 18 cases: the window's radius is an editor's; the frame is the
  template's root and clips; square content where Avalonia draws no frame; rounded while the
  decorations have a border and square when they lose it; the content and the drawn border follow a
  changed radius, and 0 is square; a closed window lets go; an application's own theme is kept, also
  when it is set later and taken back; the arithmetic, per corner. `ControlCatalog` lists
  `PART_Frame`.
- **Run on the real X11 backend** inside an off-screen KWin with its own D-Bus session, XWayland and
  XDG directories; nothing appeared on the desktop session. Read from the live window, Light and Dark:
  normal, border radius 4 and content radius 3.5; maximized, both 0; restored, 4 and 3.5 again;
  `CornerRadius` set to 10 and then to 0 on the shown window, border 10 and 0, content 9.5 and 0, the
  border and the shadow still drawn and the client area still 520×340. Corners enlarged 14 times from
  composited screenshots and checked by eye, both variants: no content over the border. The showcase
  was started on the same backend: it opens maximized, with square corners and a 44 px title bar.
- **Not exercised:** Windows and macOS; full screen on a real window (the rule is the same as for
  maximized: no border, square).
- Fix cycles used: 2 of 3 (the catalog of template parts; then the theme replaced at run time, which
  the unit tests passed and the X11 run did not).
