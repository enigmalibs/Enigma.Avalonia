# FEATURE-BADB-PHASE01 — Resize band of 8 px

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-resize-band

## Summary

Where Avalonia draws the frame of a `ShellWindow` itself (X11), the window is now resized from its
border and from the 8 px next to it: 9 px on every side, where it was the border and the whole 40 px
room of the shadow. The shadow and its room are as they were.

The band was never the window manager's. Avalonia lays eight transparent grips around the window, as
deep as the frame plus the shadow's room, and resizes the window on a press that hits one. The shell
now gives each of them a margin that keeps it next to the border. `ShellChrome` holds the band
(`DrawnResizeBand`), the arithmetic and the search for the grips; `ShellWindow` applies it wherever it
already follows Avalonia's decorations, and when their shadow's room changes.

## Files touched

- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellResizeGripTests.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellResizeGripStandIns.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellChrome.cs`, `ShellWindow.cs`,
  `docs/guides/shell.md`, `docs/roadmap.md`, `docs/plan/FEATURE-BADB.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What the margin is computed from | The shadow's room alone: what lies beyond 8 px of it, per side | The grips are as deep as frame plus room, and the band is frame plus 8: the frame cancels out. One thickness to follow, and the function takes no frame |
| When the window applies it | In `FollowDrawnDecorations`, and on a change of `ShadowThickness` | The first is where the decorations are found; the second is the only value the margins depend on. Maximize and restore go through it |
| How the hit is tested | A helper that repeats Avalonia's chrome hit test: the element hit, then the first role going up | It is what the X11 backend asks on a press, and it works on the headless platform |
| Where the stand-ins live | A file of their own, `ShellResizeGripStandIns.cs` | PHASE02 uses them too |

## Deviations & follow-ups

- The plan's pure function took the grips' thickness and the band; it takes the idle part of the room
  instead (table above). The behaviour is the plan's.
- **A press in the rest of the room still does not reach a window behind**, and the window manager
  still places and tiles the window by its outer edge: both need an X11 input shape or
  `_GTK_FRAME_EXTENTS`, out of scope here as in `FEATURE-1ED3` and `FEATURE-7918`. The guide says so.
- The corner grips are 9 px squares until PHASE02.
- The next release notes have to mention the narrower band.
- Windows and macOS: nothing of this applies there, and nothing was run there.

## Documentation sweep

`docs/guides/shell.md`: the note on what Avalonia draws on X11 no longer says the window is resized
from the whole room, a new note gives the band, and the X11 row of *What was verified* records the
grips. The XML remarks of `ShellChrome.DrawnShadowRoom` were corrected with the code. `README.md`,
`CLAUDE.md`, `RELEASENOTES.md` and the other guides do not describe where a window is resized from.

## Build/test evidence

- **Baseline of the run**, on the run branch before this dev: `dotnet build Enigma.Avalonia.slnx
  --no-incremental` 0 warnings, 0 errors, no `AVLN` warning; `dotnet test --solution
  Enigma.Avalonia.slnx` 758 passed, 0 failed, 0 skipped.
- After this dev: the same build, 0 warnings, 0 errors, no `AVLN` warning; 788 passed, 0 failed, 0
  skipped.
- Tests, `ShellResizeGripTests`, 30 cases: the band against the room; the idle part of a room, per
  side; the margin of each of the eight roles, and none for five roles that are no grip's. On a
  stand-in layer that arranges eight grips as Avalonia's `ResizeGripLayer` does: the grips cover the
  whole room before; narrowed, the bounds of all eight; a press beyond the band meets no grip on any
  side, a press in the band or on the border meets the side's, a press on the content none; a room of
  8 or 3 px is left whole; the band follows a room that goes and comes back, and one that differs per
  side; a title bar, a plain element, the window's place and a grip of the application's inside the
  window keep their margin; a host without grips, and a shell window on the headless platform, are
  left alone.
- **Run on the real X11 backend** inside an off-screen KWin with its own D-Bus session, XWayland and
  XDG directories; nothing appeared on the desktop session. A shell window of 520×340, Light and Dark,
  the same in both. Read from the live `ResizeGripLayer`, in the host's 602×422: top `41, 32, 520, 9`,
  bottom `41, 381, 520, 9`, left `32, 41, 9, 340`, right `561, 41, 9, 340`, and the corners 9×9 at
  `32` and `561` across, `32` and `381` down; each keeps its resize cursor. Avalonia's chrome hit
  test at 54 points: no role from the outer edge to 1 px beyond the band, the side's role from the
  first pixel of the band to the border, no role on the content. Maximized: the layer is hidden, the
  margins are 0. Restored: the same bounds and the same 54 answers. `ShadowThickness` 40, the two
  layers of the shadow, `FrameThickness` 1 and the 520×340 client area are unchanged; a composited
  screenshot shows the frame as before.
- **Not exercised:** a resize with a pointer. No tool for synthetic pointer input is installed, and a
  motion faked through XTEST is not delivered to the window under XWayland (tried: the pointer stays
  where the compositor has it). Windows and macOS, where the system draws the frame.
- Fix cycles used: 0 of 3.
