# FEATURE-1ED3 — Shell window corners, shadow, title bar

**Status:** DONE
**Type:** FEATURE
**Run:** feature/2027-01-01-shell-frame-polish

## 1. Objective

Three changes to the look of `ShellWindow`, asked for by the maintainer after using it in applications:

| Part | Today | Wanted |
|---|---|---|
| Corners | Square | Rounded, with the radius of the editors (4) |
| Shadow | About 8 px, hard-edged | About the size of the system's window shadows (15 to 30 px), and much softer |
| Title bar | 40 high | A bit higher, so icons and items in it have room; not much higher |

## 2. Context & constraints

Read from the 12.1.4 assemblies (`Avalonia.Controls`, `Avalonia.Themes.Fluent`, `Avalonia.X11`):

- With `WindowDecorations="BorderOnly"`, the X11 backend asks Avalonia to draw the frame itself. Avalonia
  creates a `WindowDrawnDecorations`, a logical child of the window's host (the window's visual parent),
  themed through `Window.WindowDecorationsTheme`. Its template's `PART_WindowBorder` draws the border
  and carries the shadow as a `BoxShadow`.
- The platform theme sets `DefaultFrameThickness` 1, `DefaultShadowThickness` 8 and, under
  `:has-shadow`, `BoxShadow="0 2 10 2 #80000000"`. That shadow needs 14 px below the window and gets 8:
  it is cut off at the edge of the platform window, which is the hard edge the maintainer sees.
- The window itself is laid out inside the frame and the shadow (`TopLevelHost.DecorationInset`). It is
  a rectangle: rounding the frame alone leaves the content's corners over it.
- Maximized, Avalonia drops the border, the shadow and the resize grips (`HasBorder` becomes false);
  full screen drops everything.
- `ShellChrome.CreateDrawnBorderTheme` already derives a theme from the platform theme's to recolour
  the border; `ShellWindow` sets it at style priority, so a theme the application sets wins.
- `Border` clips to its rounded rectangle when `ClipToBounds` is set (`IVisualWithRoundRectClip`);
  `ContentPresenter` does not.
- `Window` inherits `TemplatedControl.CornerRadius`; the shell's theme does not use it yet.
- The X11 backend does not implement `SetShadowExtents` (12.1.4 and 12.2.2): the window manager is not
  told where the shadow is. The shadow margin is part of the platform window, and the resize grips
  cover the whole of it.
- The headless platform never draws decorations (`NeedsManagedDecorations` is false): unit tests cannot
  show a drawn frame. The real X11 backend can be run in an off-screen nested KWin.
- Windows and macOS draw the frame themselves, and cannot be run here.

## 3. Design

### 3.1 Title bar height

`TitleBarHeightProperty` defaults to 44. Nothing else in the title bar changes: the window buttons stay
46 wide with 10 px glyphs, the title stays at 12.

### 3.2 Shadow

`ShellChrome` builds one decorations theme (renamed from `CreateDrawnBorderTheme`), derived from the
platform theme's as today, which also:

- sets `DefaultShadowThickness` to a uniform 24;
- replaces the shadow, under `:has-shadow` on `PART_WindowBorder`, with two soft layers:
  `0 1 6 0 #1A000000` and `0 4 32 0 #4D000000`, set on the X11 backend beside a window the system
  decorates (PHASE02's done doc has the measurements).

Invariants the values keep, and the tests check: every layer ends inside its room (offset, spread and
two standard deviations of its blur are at most 24), and no layer is more than a third opaque.

### 3.3 Corners

- The shell's theme sets `CornerRadius` to 4. It is the radius of the frame's outer edge, as an
  editor's is.
- The decorations theme gives `PART_WindowBorder` that radius, under `:has-border`; the shadow follows
  the border's shape by itself. The radius is bound to the window's `CornerRadius`: the theme is
  given once and never replaced (PHASE03's done doc says why).
- The window's template gets a root `Border`, `PART_Frame`, with `ClipToBounds`. `ShellWindow` sets
  its radius: the window's radius less half the frame's thickness while Avalonia draws the border,
  zero otherwise. So the content is square when maximized, in full screen, and wherever the system
  draws the frame.
- `ShellWindow` finds the `WindowDrawnDecorations` on its host when its template is applied, when it
  opens, and when its bounds or its `WindowState` change, and follows its `HasBorder` and
  `FrameThickness`. It lets go of it when it closes.
- The arithmetic is a pure function in `ShellChrome`, tested without a platform.

## 4. PHASE01 — Taller title bar

**Status:** DONE

1. Default of `TitleBarHeightProperty`: 44. XML doc of `TitleBarHeight`.
2. Test: a shell that sets nothing has a 44 px title bar.
3. `docs/guides/shell.md`: the property table.

**Acceptance**
- [x] A `ShellWindow` that does not set `TitleBarHeight` has a title bar 44 high.
- [x] A height the application sets is still the one used.
- [x] The guide gives 44 as the default.

## 5. PHASE02 — Larger, softer window shadow

**Status:** DONE

1. `ShellChrome`: the theme builder sets the shadow's room and the shadow, as in §3.2; its values are
   constants of `ShellChrome`.
2. Tests: the theme still derives from the platform theme's and still recolours the border; a
   `WindowDrawnDecorations` styled with it has a 24 px `DefaultShadowThickness`; the two invariants.
3. Run on X11 in an off-screen KWin: read the values back from the live decorations, check the size of
   the client area, compare screenshots with a system-decorated window, in both variants.
4. `docs/guides/shell.md`: what Avalonia draws on X11, and what the wider margin costs.

**Acceptance**
- [x] Where Avalonia draws the frame, the shadow's room is 24 px on every side.
- [x] No layer of the shadow is cut off by the edge of the platform window, and none is more than a
      third opaque.
- [x] The client area keeps the size the application asked for.
- [x] A `WindowDecorationsTheme` the application sets is still kept as it is.
- [x] The guide says that the shadow's room belongs to the window on X11.

## 6. PHASE03 — Rounded window corners

**Status:** DONE

1. Theme: `CornerRadius` 4; `PART_Frame` around the template's root.
2. `ShellChrome`: the border's radius in the decorations theme; finding the decorations; the radius of
   the content.
3. `ShellWindow`: follows the decorations, sets `PART_Frame`'s radius, builds the theme again when
   `CornerRadius` changes.
4. Tests: the theme's default radius; `PART_Frame` clips; square corners on the headless platform,
   which draws no frame; the pure function (border drawn or not, thick frame, radius 0); the drawn
   border follows a changed radius; an application's own decorations theme is not replaced.
5. Run on X11 in an off-screen KWin: corners rounded in the normal state, square when maximized and
   after restoring rounded again; enlarged screenshots of a corner, both variants.
6. `docs/guides/shell.md`: `CornerRadius`, `PART_Frame`, where the corners are rounded.

**Acceptance**
- [x] Where Avalonia draws the frame, a shell window in its normal state has corners of radius 4: the
      border, the shadow and the content.
- [x] Maximized or in full screen, the corners are square.
- [x] Where the system draws the frame, the content is not clipped.
- [x] `CornerRadius` on the window changes the radius; 0 gives square corners.
- [x] The guide documents the property, the part, and where the rounding applies.

## 7. Out of scope

- Telling the X11 window manager where the shadow is (`_GTK_FRAME_EXTENTS`, an input shape): it needs
  Xlib calls of the library's own, on a window Avalonia owns.
- Corners and shadow on Windows and macOS, where the system draws them.
- A public API for the shadow. An application that wants another sets `WindowDecorationsTheme`.
- Larger glyphs or a larger title font in the title bar.
- Release notes and the version: the next release item's.

## 8. Beyond the draft

| Dimension | Resolution |
|---|---|
| Security, input validation | Not applicable: no input surface |
| Performance | One rounded clip at the window's root |
| Concurrency | Not applicable: UI thread only |
| Error handling | No decorations found: square corners, nothing thrown |
| UX edge cases | Maximized, full screen, a theme of the application's, radius 0, the client size |
| Accessibility, internationalization | Not applicable: no text, no focus change |
| Observability | Not applicable |
| Compatibility | Three default looks change; no member is removed or renamed |
| Deployment, licensing | Not applicable: no dependency added |
| Testing | Headless tests per phase; the X11 backend in an off-screen KWin for what only it draws |
| Documentation | `docs/guides/shell.md`, in the phase that changes it |

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Where the corners are rounded | Where Avalonia draws the frame, in the normal state | Elsewhere the system owns the frame; a clip there cannot be tested here, and on a system with square frames it would notch the corners | Clipping on every platform |
| What the radius is, and where it is set | The window's inherited `CornerRadius`, 4 in the theme, the outer edge of the frame | An editor's 4 is its frame's outer edge too; an application changes it with a property it already has | A new `WindowCornerRadius` property; a radius for the content with a frame one pixel wider |
| How the window knows the frame is drawn | It follows `HasBorder` on the `WindowDrawnDecorations` of its host | It is the fact itself, and it follows maximize and restore | Guessing from the operating system; guessing from the window's position in its host |
| Who sets the clip's radius | `ShellWindow`, on `PART_Frame` | It depends on the frame's thickness, which a style cannot subtract | A public read-only property for a template binding |
| Size of the shadow's room | 24 px, uniform | The middle of the 15 to 30 the maintainer measured on the system's windows | 16 (still small), 32 (a wider invisible band), a taller bottom than top |
| The shadow itself | Two soft layers, at most 25 % opaque, ending inside their room; final values by eye | What reads as harsh is the cut-off and the 50 % black | Keeping the platform's shadow in a larger room |
| The wider invisible margin on X11 | Accepted, and written in the guide | The other way is Xlib code in a control library | Keeping 8 px, which cannot hold a soft shadow |
| Height of the title bar | 44 | "A bit", and "not too far": a 32 px control gets 6 px above and below | 48, the tall title bar of other toolkits, a fifth more |
| Glyphs and fonts of the title bar | Unchanged | The draft asks for height | Scaling them with the bar |
| Order of the phases | Title bar, shadow, corners | The riskiest last: a quarantine would not hold the other two | The draft's order |
| Release notes | Not touched | `RELEASENOTES.md` describes 1.5.0; the next release item writes the next one | An "unreleased" section |
