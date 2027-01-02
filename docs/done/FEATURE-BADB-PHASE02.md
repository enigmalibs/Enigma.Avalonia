# FEATURE-BADB-PHASE02 — Corner grips along the edges

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-resize-band

## Summary

Where Avalonia draws the frame of a `ShellWindow` itself (X11), a corner now resizes the window from
an L: the band around the corner, and 16 px of the band of each of the two edges that meet at it.
PHASE01 had left the corners as 9 px squares, diagonally outside the window's corner.

A corner's grip is still Avalonia's one rectangle. The shell enlarges it with a negative margin on its
two inner sides, by the reach, and clips it to the L: a hit test honours a clip, so the part of the
rectangle over the corner of the window's content stays the content's. The corner grips come after
the edge grips in Avalonia's layer, so where an arm lies over the end of an edge's grip the corner is
the one that answers.

## Files touched

- **Created** this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellChrome.cs`, `ShellWindow.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellResizeGripTests.cs`,
  `ShellResizeGripStandIns.cs`, `docs/guides/shell.md`, `docs/roadmap.md`, `docs/plan/FEATURE-BADB.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The shape of the clip | One outline of six points (`PolylineGeometry`) | Two rectangles side by side have a seam where a pointer on a whole pixel would be on the edge of both; one outline has no inside edge |
| What the pure function returns | The six points, written for the top-left corner and mirrored | It is what is clipped to, so the tests check the clip itself, with a point-in-outline count of their own |
| When a clip is replaced | Only when its points differ | Narrowing runs on every change of the window's bounds; a new geometry each time is a new thing to render |
| What narrowing now takes | The frame's thickness too | An arm is as deep as the band, which is the frame plus 8 px; the window follows `FrameThickness` for it |
| A corner one of whose sides has no band | No reach, no clip | There is nothing to reach along; it is the state of a maximized window |
| A room of 8 px or less | The corners get their reach there too | The rule is the same everywhere: the band is the whole room, and a corner reaches along it |
| The margin of a corner without reach | A plain 0, not the negative of 0 | `-reach` with no reach is a negative zero: equal to 0, and printed as `-0` |

## Deviations & follow-ups

- The plan's function gave two rectangles for the L; it gives the outline (table above).
- The plan had the clipped shape hit on a headless Skia renderer with the stand-in layer. It was hit
  on the X11 backend instead, which renders with Skia too, and on Avalonia's own grips: the stand-in
  would have added nothing.
- PHASE01's function `ResizeGripMargin` takes the band as well, and `NarrowResizeGrips` the frame.
- A window whose content is narrower than 32 px has the arms of two corners meet along that side: it
  is resized by its corners there. Not clamped, as planned.
- The next release notes have to mention the band and the corners.
- Windows and macOS: nothing of this applies there, and nothing was run there.

## Documentation sweep

`docs/guides/shell.md`: the note on where the window is resized from gives the corners' reach, and
the X11 row of *What was verified* records it. `README.md`, `CLAUDE.md`, `RELEASENOTES.md` and the
other guides do not describe where a window is resized from.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-BADB-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors, no `AVLN`
  warning; `dotnet test --solution Enigma.Avalonia.slnx` 808 passed, 0 failed, 0 skipped.
- Tests, `ShellResizeGripTests`, 50 cases (30 before): the depth of the band for six frames and
  rooms; the margins of the corners with their reach, and of every grip where there is no band; the
  outline of each corner, with even and uneven bands, and none for an edge or a corner without a
  band; that each outline holds the band and both arms to the end of the reach and leaves out the
  square over the content's corner. On the stand-in layer: the corners' bounds, 25×25, and their
  clip; the edges unchanged and unclipped; a corner answers along both edges up to its reach and the
  edge beyond it; the clip is kept when nothing changed and replaced when the room changes; a room of
  8 or 3 px; a room that goes and comes back.
- The headless platform's geometries answer a hit only roughly: for an outline, by the triangles of
  each three points in turn, which covers the inside corner of an L (read from Avalonia.Headless
  12.1.4). So the unit tests do not press on the content's corner: the outline is checked by its
  numbers there, and the corner is hit on X11.
- **Run on the real X11 backend** inside an off-screen KWin with its own D-Bus session, XWayland and
  XDG directories; nothing appeared on the desktop session. A shell window of 520×340, Light and Dark,
  the same in both. Read from the live `ResizeGripLayer`: the corners `32, 32`, `545, 32`, `32, 365`
  and `545, 365`, each 25×25 with a clip of 25×25; the edges as in PHASE01, unclipped. Avalonia's
  chrome hit test at 54 points: along the band a corner answers 8 and 15.5 px from the corner of the
  content and the edge answers at 16.5 px, on both arms of the four corners; half a pixel inside the
  content's corner nothing of the frame answers (the close button at the top right, which is the
  content there); above an arm, beyond the band, nothing. Maximized: the layer is hidden, margins 0,
  no clip. Restored: the same bounds and the same 54 answers. The client area stays 520×340.
- **Not exercised:** a resize with a pointer, as in PHASE01; Windows and macOS.
- Fix cycles used: 1 of 3 (a new assertion compared a margin's text with `0`; Avalonia writes
  `0,0,0,0`. The library was not at fault).
