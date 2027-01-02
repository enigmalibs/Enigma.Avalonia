# FEATURE-7918-PHASE02 — Wider, darker window shadow

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-corners-shadow-buttons

## Summary

Where Avalonia draws the frame of a `ShellWindow` itself (X11), the shadow now has 40 px of room on
every side, up from 24, and its two layers are wider and darker: `0 2 8 #26000000` close to the edge
and `0 8 48 #66000000` below the window, where they were `0 1 6 #1A000000` and `0 4 32 #4D000000`.
Beside a window KWin decorates, it is now a shadow of the same kind: a little darker at the window's
edge, about as dark 4 to 8 px out, and down to nothing at 40 px where the system's goes on to 60.

Both values are still `ShellChrome`'s `DrawnShadowRoom` and `DrawnShadow`; nothing else moved.

## Files touched

- **Created** this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellChrome.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellDecorationsTests.cs`, `docs/guides/shell.md`,
  `docs/roadmap.md`, `docs/plan/FEATURE-7918.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Blur of the wide layer | 48, not the 52 first planned | At 52 the layer passes the tests' rule and still leaves a step of 3 levels (of 255) where the room ends below the window: a faint straight line on a light desktop, the defect `FEATURE-1ED3` removed. At 48 the step is 1, as it is on the three other sides |
| The other candidates | Rejected `0 6 46` and `0 4 48` | Both end as cleanly. The first is smaller below the window (75, 38, 20, 8 at the edge, 8, 16 and 24 px); the second has less depth below (69, 33, 16, 6) and more shadow above |
| Opacity | The wide layer at the cap, 40 % | Below it the shadow is lighter than the system's from the first pixels on; at it, the edge is darker than the system's and the rest is not |
| A test that the room is used | Added: the widest layer reaches at least three quarters of the room | The room is an invisible part of the window on X11: a later change must not keep a room the shadow does not need |

## Deviations & follow-ups

- The final blur differs from the plan's starting value (table above); the plan's §3.2 now gives what
  was built.
- **The invisible margin on X11 is 40 px now**, and it was 24: the window is resized from anywhere in
  it, a click there does not reach a window behind, and KWin places, snaps and tiles the window by its
  outer edge, so a tiled shell window shows 40 px of desktop around it. The guide says so. Telling the
  window manager where the shadow is still takes Xlib calls of the library's own, or a newer Avalonia.
- The shadow is still narrower than Breeze's, which fades out over 60 px. Matching it needs a room of
  about 56.
- The next release notes have to mention the new shadow and its room.

## Documentation sweep

`docs/guides/shell.md`: the room in the X11 row of *What was verified* and in the note on what
Avalonia draws on X11 (twice). `README.md`, `CLAUDE.md` and the other guides do not describe the
shadow.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7918-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors, no `AVLN`
  warning; `dotnet test --solution Enigma.Avalonia.slnx` 739 passed, 0 failed, 0 skipped.
- Tests, in `ShellDecorationsTests`: the room is 40; `NoLayerOfTheShadow_IsMoreThanTwoFifthsOpaque`
  replaces the cap of a third; `TheShadow_UsesItsRoom` is new; `EveryLayerOfTheShadow_EndsInsideItsRoom`
  is unchanged and passes on the new layers (the wide one reaches 36.7 px of 40).
- **Run on the real X11 backend** inside an off-screen KWin with its own D-Bus session, XWayland and
  XDG directories; nothing appeared on the desktop session. Read from the live decorations, Light and
  Dark: `ShadowThickness` 40 on every side, `BoxShadow` the two layers, `FrameThickness` 1. A window
  asked for at 520×340 has a 520×340 client area in a 602×422 platform window, before and after
  maximize and restore; maximized, no border and no shadow.
- Darkening of a light backdrop (`#E4E6E8`, out of 255) going away from the window's edge, from
  composited screenshots; the same in both variants:

  | Shadow | Side | At the edge | 8 px | 16 px | 24 px | 32 px | 40 px |
  |---|---|---|---|---|---|---|---|
  | Shell, now | bottom | 78 | 43 | 24 | 11 | 4 | 0 |
  | Shell, now | left, right | 53 | 24 | 11 | 4 | 1 | 0 |
  | Shell, now | top | 29 | 11 | 4 | 1 | 0 | 0 |
  | Shell, before | bottom | 53 | 22 | 6 | 0 | 0 | 0 |
  | Shell, before | left, right | 39 | 12 | 3 | 0 | 0 | 0 |
  | Shell, before | top | 26 | 6 | 1 | 0 | 0 | 0 |
  | Breeze | bottom | 66 | 49 | 35 | 23 | 13 | 7 |
  | Breeze | left, right | 47 | 31 | 19 | 11 | 6 | 3 |
  | Breeze | top | 28 | 17 | 8 | 4 | 2 | 0 |

- **Not exercised:** resizing by the shadow's room with a real pointer (no tool for synthetic pointer
  input here); Windows and macOS, where the system draws the shadow and nothing was run.
- Fix cycles used: 1 of 3 (the new test did not compile: Avalonia's `BoxShadows` is not a sequence).
