# FEATURE-7918-PHASE01 — Window corners of radius 8

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-corners-shadow-buttons

## Summary

Where Avalonia draws the frame of a `ShellWindow` itself (X11), the window's corners now have a radius
of 8, up from 4. It is one value: the shell's theme sets the window's inherited `CornerRadius`. The
border Avalonia draws is bound to it, its shadow follows, and the content is clipped to 7.5, the
inside of the border. The radius is the one of the library's surfaces, a dialog's card or a settings
card, and no longer the editors'.

## Files touched

- **Created** this file
- **Modified** `src/Enigma.Avalonia.Desktop/Themes/Controls/Shell/ShellWindow.axaml`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellCornerTests.cs`, `docs/guides/shell.md`,
  `docs/roadmap.md`, `docs/plan/FEATURE-7918.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What the default radius is tested against | 8, and the radius of a `SettingsCard`'s own frame | The test used to tie the window to the editors' 4. It now ties it to a surface of the library, and says it is wider than an editor's |
| The tests that changed the radius to 8 | They change it to 12 | 8 is the default now: setting it would no longer show that a changed radius is followed |

## Deviations & follow-ups

- The plan named the guide's verification row: it gives no radius, and was left as it is.
- The next release notes have to say that the corners of a shell window are wider: an application
  that set `CornerRadius="8"` itself can drop it, and one that wants the 1.5 look after this release
  sets `CornerRadius="4"`.
- Windows and macOS: nothing of this applies there, and nothing was run there.

## Documentation sweep

`docs/guides/shell.md`: the default in the property table, and the note on where the corners are
rounded. `README.md`, `CLAUDE.md`, `docs/guides/theming.md` and the XML docs of `ShellWindow` give no
radius.

## Build/test evidence

- **Baseline of the run**, on the run branch before this dev: `dotnet build Enigma.Avalonia.slnx
  --no-incremental` 0 warnings, 0 errors, no `AVLN` warning; `dotnet test --solution
  Enigma.Avalonia.slnx` 738 passed, 0 failed, 0 skipped.
- After this dev: the same build, 0 warnings, 0 errors, no `AVLN` warning; 738 passed, 0 failed, 0
  skipped.
- Tests: `ShellCornerTests.TheWindow_HasTheCornerRadiusOfACard` replaces
  `TheWindow_HasTheCornerRadiusOfAnEditor`; five other cases of the class follow the new default (the
  content's 7.5, the drawn border's 8, a changed radius of 12).
- **Run on the real X11 backend** inside an off-screen KWin with its own D-Bus session, XWayland and
  XDG directories; nothing appeared on the desktop session. Read from the live window, Light and Dark:
  normal, border radius 8 and content radius 7.5, the client area 520×340 as asked; maximized, both 0,
  no border and no shadow; restored, 8 and 7.5 again. The four corners enlarged 12 times from
  composited screenshots and checked by eye, both variants: the border, the shadow and the content
  turn together, no content over the border, the close button's corner inside the frame.
- **Not exercised:** Windows and macOS; full screen on a real window (no border there, as when
  maximized).
- Fix cycles used: 0 of 3.
