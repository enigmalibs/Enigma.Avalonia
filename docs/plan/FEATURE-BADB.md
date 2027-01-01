# FEATURE-BADB — Narrower shell resize band

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-01-shell-resize-band

## 1. Objective

The maintainer, after seeing `FEATURE-7918` on a real window: the frame looks right, and the one thing
left is that the window is resized from an invisible band all around it that is far too wide ("40 px",
not measured). A smaller one is wanted.

| Part | Today | Wanted |
|---|---|---|
| Where the window is resized from, on X11 | The border and the whole room of the shadow: 41 px on every side | The border and a narrow band next to it |
| The shadow and its room | 40 px, two layers | Unchanged: "it looks great now" |

## 2. Context & constraints

Read from the 12.1.4 assemblies (`Avalonia.Controls`, `Avalonia.Base`, `Avalonia.X11`,
`Avalonia.Themes.Fluent`); `FEATURE-1ED3` and `FEATURE-7918` hold the rest of what Avalonia draws on
X11.

- The band is not the window manager's. Avalonia's `TopLevelHost`, the window's visual parent, has a
  visual child of an internal type, `ResizeGripLayer`, above the window. It holds eight transparent
  `Border`s, each with a resize cursor and a `WindowDecorationProperties.ElementRole` from `ResizeN`
  to `ResizeSW`.
- The host gives the layer one thickness per side, the frame's plus the shadow's (1 + 40). The layer
  arranges the four edge grips along the sides, between the corners, and the four corner grips as
  rectangles of that thickness in the corners. Every grip stretches in the rectangle it is given.
- On a left press the X11 backend asks the root for the role of the element under the pointer
  (`HitTestChromeElement`, an ordinary hit test that climbs to the first element with a role) and, for
  a resize role, hands the pointer to the window manager (`_NET_WM_MOVERESIZE`). The cursor is the
  grip's own. Nothing else decides where the window is resized from.
- A hit test honours a visual's bounds and its `Clip` geometry (`CompositionTarget.HitTestVisual`).
  `Layoutable.Margin` is applied by `Arrange` whoever the parent is, and a negative one enlarges.
- `FEATURE-1ED3` and `FEATURE-7918` left the band out of scope "for the same reason" as telling the
  window manager where the shadow is: Xlib calls of the library's own. That reason holds for the
  second only. The grips are reached through the visual tree with public API.
- The border Avalonia draws (`PART_WindowBorder`) is not hit-test visible: outside the grips, nothing
  in the shadow's room takes a press.
- Maximized, Avalonia drops border, shadow and grips: both thicknesses become 0 and the layer is
  hidden. Restored, they come back through `FrameThickness` and `ShadowThickness`, which raise
  `PropertyChanged`; `ShellWindow` already listens to the decorations for its corners.
- `ResizeGripLayer` is the same in 12.2.2; `TopLevelHost` differs only in the full screen popover.
- The headless platform draws no decorations, and a test cannot add a child to the host (internal
  type, protected children). The unit tests use a stand-in layer that arranges eight grips as
  Avalonia's does; the live grips are read on the X11 backend, in an off-screen nested KWin.
- The test application uses the headless drawing stubs, whose geometries answer a hit test by their
  bounds: a clipped shape is checked by its numbers in the unit tests, and hit on a real renderer.
- No tool for synthetic pointer input is installed: the window manager's part of a resize is not
  exercised. Windows and macOS draw the frame themselves and cannot be run here.

## 3. Design

### 3.1 The band

- `ShellChrome.DrawnResizeBand` = 8: how far outside the border the window is resized from. The border
  itself still resizes, so the band is 9 px deep from the content's edge with the default frame.
- Per side, the band is the frame's thickness plus 8, and never more than what Avalonia gives the
  grips: a room narrower than 8 px (the platform theme's own, or an application's) is left whole.
- A pure function gives each grip the margin that takes away what lies outside the band: an edge grip
  loses the outer part of its one side, a corner grip of its two.
- `ShellChrome` applies it: it looks, in the children of the window's host other than the window, for
  the children that carry a resize role, and sets their `Margin`. Nothing found, nothing changed.
- `ShellWindow` calls it wherever it follows the decorations today (template applied, opened, bounds
  or state changed) and when the decorations' `FrameThickness` or `ShadowThickness` change.
- It applies whatever theme the decorations have: the band is not something a theme can express.
- The shadow, its room, the border, the corners and the size of the client area do not change.
- The rest of the room takes no part in anything: the pointer keeps its arrow, a press does nothing.
  It still belongs to the platform window: a press there does not reach a window behind.

### 3.2 The corners

A corner grip cut down to the band is a 9 px square, diagonally outside the window's corner: too
small a target, and not where a pointer coming along an edge looks for it.

- `ShellChrome.DrawnResizeCornerReach` = 16: how far a corner's grip reaches along each of the two
  edges that meet at it, measured from the corner of the content.
- The grip becomes an L: the square, one arm over the end of each edge's band. It is made with a
  negative margin on its two inner sides, which enlarges it by the reach, and a `Clip` that takes the
  part over the window's content back out. The content's corner is never covered.
- The corner grips come after the edge grips among the layer's children: where an arm lies over the
  end of an edge grip, the corner is the one hit.
- A room without a band (maximized: thickness 0) gets no reach and no clip.
- A window narrower than twice the reach: the arms of two corners meet and the edge between them has
  no grip of its own. It is still resized by its corners. Not clamped.

## 4. PHASE01 — Resize band of 8 px

**Status:** DONE

1. `ShellChrome`: `DrawnResizeBand`; the pure function for a grip's margin; the function that finds
   the grips under a host and applies it. The remarks of `DrawnShadowRoom` no longer say the window is
   resized from the whole room.
2. `ShellWindow`: narrows the grips when it follows the decorations, and when their frame or shadow
   thickness changes.
3. Tests: the band is narrower than the room; the margin of each of the eight roles, and of a role
   that is no grip; a band wider than the room changes nothing; uneven thicknesses. On a stand-in
   layer arranged as Avalonia's: each grip ends 8 px outside the border and still touches the content's
   edge; the client area and the layer are untouched; thickness 0 gives empty grips and no margin; a
   second call with other thicknesses follows; elements without a role, and the window itself, are
   left alone.
4. Run on X11 in an off-screen KWin: the live grips' bounds, Light and Dark; the chrome hit test at
   points in the outer room (no role), in the band (the side's role) and in the content (no role);
   again after maximize and restore; the client area keeps the size asked for.
5. `docs/guides/shell.md`: the X11 note and the verification row.

**Acceptance**
- [x] Where Avalonia draws the frame, no grip reaches more than 8 px outside the border, on any side.
- [x] The border and the 8 px next to it still resize the window, by its four edges and four corners.
- [x] After maximize and restore, the band is the same.
- [x] A room narrower than the band is left as Avalonia lays it out.
- [x] The shadow, its room and the size of the client area are unchanged.
- [x] Where Avalonia draws no frame, or no grip is found, nothing changes and nothing is thrown.
- [x] Zero warnings, `AVLN` included; the guide gives the band.

## 5. PHASE02 — Corner grips along the edges

**Status:** TODO

1. `ShellChrome`: `DrawnResizeCornerReach`; the corner grips' margin takes the reach; a pure function
   gives the two rectangles of a corner's L in the grip's own coordinates; the applying function sets
   the `Clip` built from them, and clears it where there is no band.
2. Tests: the two rectangles for each corner, even and uneven thicknesses; an edge role has none. On
   the stand-in layer: each corner grip's bounds reach 16 px along both edges; its clip is set, and
   covers neither the content's corner nor anything outside the band; the edge grips are as in
   PHASE01; thickness 0 clears reach and clip.
3. Hit on a real renderer (headless Skia, the stand-in layer): the arms answer with the corner's
   role, the content's corner does not, the edge beyond the reach answers with the edge's role.
4. Run on X11 in an off-screen KWin: the same points on the live grips, the four corners.
5. `docs/guides/shell.md`: the X11 note.

**Acceptance**
- [ ] Each corner's grip is hit up to 16 px along each of its two edges, inside the band.
- [ ] No grip is hit over the window's content, its corners included.
- [ ] Beyond the reach, an edge is hit with its own role.
- [ ] Maximized, and where there is no band, no grip has a reach or a clip.
- [ ] Zero warnings, `AVLN` included; the guide gives the reach.

## 6. Out of scope

- Letting a press in the shadow's room reach a window behind, and telling the window manager where
  the shadow is (an X11 input shape, `_GTK_FRAME_EXTENTS`): Xlib calls of the library's own, on a
  window Avalonia owns. `FEATURE-1ED3` and `FEATURE-7918` left them out; the guide keeps saying so.
- The shadow, its room, the border and the corners.
- A public property for the band or the reach.
- Resizing on Windows and macOS, where the system owns the frame.
- Release notes and the version: the next release item's.

## 7. Beyond the draft

| Dimension | Resolution |
|---|---|
| Security, input validation | Not applicable: no input surface; the arithmetic never goes below zero |
| Performance | About sixteen property reads when the decorations or the window's bounds change, and eight margins that are usually unchanged; nothing per frame |
| Concurrency | Not applicable: UI thread only |
| Error handling | No host, no decorations or no grip found: Avalonia's own behaviour is kept, nothing thrown |
| UX edge cases | Maximized, full screen and restored; `CanResize` false (Avalonia hides the layer); a room narrower than the band; an application's own decorations theme; scaling (thicknesses are rounded by Avalonia); a very small window |
| Accessibility, internationalization | A pointer affordance only: resizing from the keyboard is the window manager's. No text |
| Observability | Not applicable |
| Compatibility | A behaviour change on X11 only; no public member is added, removed or renamed; the layer read here is the same in 12.1.4 and 12.2.2 |
| Deployment, licensing | Not applicable: no dependency added |
| Testing | Pure functions; a stand-in layer laid out by Avalonia on the headless platform; a real renderer for the clipped shape; the X11 backend in an off-screen KWin for the live grips |
| Documentation | `docs/guides/shell.md` in the phase that changes it; the XML remarks of `ShellChrome` |

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The type of the item | `FEATURE` | The wide band was a cost both earlier plans accepted and the guide documents; this changes that decision | `BUG`: nothing behaved other than as written |
| How wide the band is | 8 px outside the border, plus the border | "Smaller", with no figure given: 8 is about what desktops give their own windows, and still easy to hit | 4: hard to hit; 12 or 16: still feels apart from the window; the same as the frame (1): unusable |
| How it is narrowed | Margins on Avalonia's own grips, found by their role | Public API only, and it degrades to Avalonia's behaviour when nothing is found | Xlib (an input shape): native code in a control library, and it does not move the grips; reflection on `GripThickness`: internal, and the host overwrites it; a template of the shell's for the decorations: it would copy the platform theme's, and cannot remove Avalonia's layer |
| The shadow and its room | Unchanged | The maintainer says the frame looks great now | A narrower room, which undoes `FEATURE-7918` |
| The rest of the room | Inert, and documented | Click-through needs the Xlib calls two plans left out | An input shape in this item |
| The corners | An L reaching 16 px along each edge, in a phase of its own | A 9 px square is a poor target; 16 is twice the band, and covers the rounded corner with room to spare | The square alone; a larger square, which would cover the content's corner |
| The reach on a very small window | Not clamped | Such a window is still resized by its corners, and a clamp would make the grips depend on the window's size | Clamping to a share of the side |
| A public property | None: two internal constants | Nobody asked for a knob, and `FEATURE-1ED3` rejected one for the shadow | `ResizeBorderThickness` on `ShellWindow` |
| An application's own decorations theme | The band applies too | A theme cannot express the band, and a wide room of the application's would bring the complaint back | Leaving such a window to Avalonia's grips |
| When it is applied | Wherever the window follows the decorations, and when their thicknesses change | Those are the moments the grips come, go or move; the walk is two levels deep | A cache of the grips in the window; a timer |
| How the unit tests reach grips | A stand-in layer arranged as Avalonia's | The headless platform draws none, and the host takes no child from outside | Reflection into the host; no test of the layout at all |
| Order of the phases | Band, then corners | The second builds on the first, and a quarantine of the second leaves a working band | One phase |
| Release notes | Not touched | `RELEASENOTES.md` describes 1.5.0; the next release item writes the next one | An "unreleased" section |
