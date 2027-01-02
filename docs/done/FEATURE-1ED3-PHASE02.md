# FEATURE-1ED3-PHASE02 — Larger, softer window shadow

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-frame-polish

## Summary

Where Avalonia draws the frame of a `ShellWindow` itself (X11), the shadow now has 24 px of room on
every side, up from 8, and is two soft layers that end inside that room: `0 1 6 #1A000000` close to the
edge and `0 4 32 #4D000000` below the window. The platform theme's own, `0 2 10 2 #80000000`, needs
more than its 8 px and is cut off by the edge of the platform window: that cut is the hard edge.

The theme the shell derives for Avalonia's decorations carries it, next to the border's brush. Its
builder is now `ShellChrome.CreateDrawnDecorationsTheme`, and the two values are `ShellChrome`'s
`DrawnShadowRoom` and `DrawnShadow`.

## Files touched

- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellDecorationsTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellChrome.cs`, `ShellWindow.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellWindowTests.cs`, `docs/guides/shell.md`,
  `docs/roadmap.md`, `docs/plan/FEATURE-1ED3.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The shadow's values | `0 1 6 #1A000000` and `0 4 32 #4D000000` | Measured beside a window KWin decorates with Breeze (table below): as dark as the system's at the edge, and down to nothing at 24 px |
| How "not cut off" is tested | Offset, spread and two standard deviations of the blur fit in the room | Avalonia's renderer blurs with a deviation of 0.288675 × blur + 0.5, much tighter than the blur's own number: the plan's rule (offset + blur + spread) allowed only a small, steep shadow |
| How faint a layer is | At most a third opaque | The system's shadow darkens the backdrop by 29 % at the edge; a 25 % cap could not match it in half the room |
| Room of the shadow | Kept at 24 | The shadow reads about half as wide as Breeze's, which fades over 45 px. A wider one needs a wider room, and the room is an invisible part of the window (below) |
| Where the decorations tests live | A file of their own, with the two that were in `ShellWindowTests` | That file is long, and PHASE03 adds more of them |

## Deviations & follow-ups

- The two invariants of the plan were replaced (table above); the plan's §3.2 and its acceptance line
  now state the ones built.
- **The shadow's room is part of the window on X11.** Avalonia's X11 backend does not implement
  `SetShadowExtents` (12.1.4, and 12.2.2): the window is resized from anywhere in the 24 px, a click
  there does not reach a window behind, and KWin places, snaps and tiles the window by its outer
  edge. It was so with 8 px; it is three times wider now. The guide says so. Changing it takes Xlib
  calls of the library's own (`_GTK_FRAME_EXTENTS`, an input shape), or a newer Avalonia that does it.
- `ShellChrome.DrawnShadowRoom` is the one value to raise for a shadow as wide as the system's (about
  40), at the price above; the blur has to follow, and the tests say how far.
- The next release notes have to mention the new shadow and its room.

## Documentation sweep

`docs/guides/shell.md`: the X11 row of *What was verified*, and two notes (what Avalonia draws on X11
and what the room costs; how an application draws its own). `README.md`, `CLAUDE.md` and the other
guides do not describe the shadow.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-1ED3-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 720 passed, 0 failed, 0 skipped.
- Tests: `ShellDecorationsTests`, 7 cases (5 new, 2 moved from `ShellWindowTests` and split): the
  theme derives from the platform theme's and only restyles the window border; the border's brush;
  the shadow; decorations styled with the theme keep 24 px and the platform's frame and template;
  every layer ends inside its room; no layer is more than a third opaque; an application's own theme
  is kept.
- **Run on the real X11 backend** inside an off-screen KWin with its own D-Bus session, XWayland and
  XDG directories; nothing appeared on the desktop session. Read from the live decorations, Light and
  Dark: `ShadowThickness` 24 on every side, `BoxShadow` the two layers, `FrameThickness` 1, the
  border in `EnigmaBorderBrush`. A window asked for at 520×340 has a 520×340 client area in a 570×390
  platform window, before and after maximize and restore; maximized, no border and no shadow.
- Darkening of a light backdrop (`#E4E6E8`, out of 255) going away from the window's edge, from a
  composited screenshot:

  | Shadow | Side | At the edge | 8 px | 16 px | 24 px |
  |---|---|---|---|---|---|
  | Shell | bottom | 53 | 21 | 6 | 0 |
  | Shell | left, right | 38 | 12 | 4 | 0 |
  | Shell | top | 26 | 6 | 1 | 0 |
  | Breeze | bottom | 66 | 51 | 36 | 24 |
  | Breeze | left, right | 45 | 31 | 19 | 11 |
  | Breeze | top | 27 | 18 | 9 | 4 |

- **Not exercised:** resizing by the shadow's room with a real pointer (no tool for synthetic
  pointer input here); Windows and macOS, where the system draws the shadow and nothing was run.
- Fix cycles used: 0 of 3.
