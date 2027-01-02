# FEATURE-7918-PHASE04 — Showcase uses the title bar button

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-corners-shadow-buttons

## Summary

The About button in the showcase's title bar is a `ShellTitleBarButton`. It is 43 high at the top of
the 44 px bar, as the panel button beside it, and 46 wide; it was 16 high, centred in the bar. The
window's own `Button.title-bar` styles, eight of them, are gone: `MainWindow.axaml` holds no style at
all now.

The button's icon needs no style either. `ei:Icon` inherits its foreground, so it is drawn in the
button's: the foreground brush, and the tertiary one while a dialog disables the button.

## Files touched

- **Created** this file
- **Modified** `samples/Enigma.Avalonia.Desktop.Showcase/Views/MainWindow.axaml`, `docs/roadmap.md`,
  `docs/plan/FEATURE-7918.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The icon's colour | Left to inheritance | `Enigma.Icons.Avalonia` 1.1.1 registers `Icon.Foreground` on `TextElement.Foreground`, which inherits: the two styles that set it by hand are not needed |
| A name for the icon-only button | `AutomationProperties.Name="About"`, beside the tooltip | The guide asks applications for it; the showcase is the reference |

## Deviations & follow-ups

- None from the plan.
- The showcase has no test project: the acceptance criteria were checked on the live window and on
  rendered frames (below), not by a unit test.

## Documentation sweep

Nothing to edit: no guide, `README.md` or `CLAUDE.md` describes the showcase's title bar button. The
done docs of `FEATURE-688D` that mention the old style are records of what was done then.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7918-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors, no `AVLN`
  warning; `dotnet test --solution Enigma.Avalonia.slnx` 758 passed, 0 failed, 0 skipped.
- **The showcase's own application and main window on the headless platform** (Skia frames, nothing
  on the desktop session), Dark and Light. Read from the live window: the About button at 862, 0,
  46×43 and the panel button at 916, 0, 46×43 in a 1100 px window; foreground `#BCBEC4` (Dark) and
  `#1E1F22` (Light). With the pointer over it, the fill covers the whole height of the bar, as the
  panel button's does. A click opens the About dialog; while it is open the button is disabled, with
  no fill, and its icon is `#4E5157` (Dark) and `#A0A3AA` (Light), the tertiary foreground. Frames of
  the three states checked by eye in both variants.
- **The showcase started on the real X11 backend** inside an off-screen KWin with its own D-Bus
  session, XWayland and XDG directories: it opens maximized, and the About button is in the title
  bar beside the panel button. A screenshot was checked by eye.
- **Not exercised:** the pointer over the button on a real window (no tool for synthetic pointer
  input here); Windows and macOS.
- Fix cycles used: 0 of 3.
