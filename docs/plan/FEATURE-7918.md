# FEATURE-7918 — Shell frame and title bar buttons

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-01-shell-corners-shadow-buttons

## 1. Objective

Three follow-ups on the look of `ShellWindow`, asked for by the maintainer after seeing
`FEATURE-1ED3` on a real window:

| Part | Today | Wanted |
|---|---|---|
| Corners | Radius 4 | "Too small": 2 to 4 more |
| Shadow | 24 px of room, at most 30 % black | "Too small": bigger, and a bit darker |
| A button of the application's in the title bar | As high as its content, centred in the bar | As high as the bar, like the panel button beside it, for every application built on the library |

## 2. Context & constraints

- `FEATURE-1ED3` built the frame: its plan and its three done docs hold what Avalonia draws on X11, how
  the shell themes it, and the measurements beside a window KWin decorates. Read them first.
- The corner radius is one value: the window's inherited `CornerRadius`, set by the shell's theme. The
  drawn border is bound to it, and the content is clipped to it less half the border's thickness.
- The shadow is two constants of `ShellChrome`: `DrawnShadowRoom` and `DrawnShadow`. The shadow already
  ends at the edge of its room (offset, spread and two standard deviations of its blur): a bigger
  shadow needs a bigger room.
- The room is part of the platform window on X11: Avalonia's backend does not tell the window manager
  where the shadow is (12.1.4 and 12.2.2). The window is resized from anywhere in it, a click there
  does not reach a window behind, and the window manager places and tiles the window by its outer edge.
- The title bar's four presenters centre their content (`VerticalContentAlignment="Center"`). Read from
  `Avalonia.Controls` 12.1.4: a presenter that does not stretch gives its child the smaller of its own
  size and its own desired size. A child is therefore as high as it asks to be, whatever its
  `VerticalAlignment`: the showcase's `Button.title-bar` style sets `Stretch` and gets 16 px.
- `docs/guides/shell.md` gives applications that same style to copy, with the same result.
- The window's own buttons are `Button.chrome`, styled in the template's `DockPanel.Styles`. A
  `ControlTheme`'s nested styles do not reach what an application puts in a slot (it is no template
  child of the window); a `Styles` collection in the template does, and then wins over the
  application's own window styles.
- `Button` marks a left press as handled (12.1.4), so a press on a button never reaches the title bar,
  focusable or not.
- The library has no string-keyed `ControlTheme`: every look it ships is the default theme of a type.
- The headless platform draws no frame: corners and shadow are looked at on the X11 backend, in an
  off-screen nested KWin. Windows and macOS cannot be run here.

## 3. Design

### 3.1 Corners

The shell's theme sets `CornerRadius` to 8: the radius of the library's surfaces (the dialog's card,
the settings cards, the info bar, the overlay's card), no longer the editors' 4. Nothing else changes:
the border follows through its binding, and the content is clipped to 7.5.

### 3.2 Shadow

- `DrawnShadowRoom` becomes 40, uniform.
- `DrawnShadow` stays two layers, wider and darker: `0 2 8 #26000000` close to the edge, and
  `0 8 48 #66000000` below the window. They were set on the X11 backend beside a system-decorated
  window (PHASE02's done doc has the measurements, and why the blur is 48 and not the 52 first
  planned).
- Invariants, checked by the tests: every layer ends inside its room (the rule of `FEATURE-1ED3`,
  unchanged); no layer is more than 40 % opaque (it was a third); the widest layer reaches at least
  three quarters of the room, which is not kept wider than the shadow needs.
- Aim: at the window's edge about as dark as the system's shadow, still visible 24 px out, nothing left
  at 40.

### 3.3 Title bar button

A control of the library's, `ShellTitleBarButton`, in `Enigma.Avalonia.Desktop.Controls.Shell`:

- It derives from `Button`: `Command`, `Content`, `Click`, `Flyout` and `IsEnabled` are the button's.
- Its theme is its own (`StyleKeyOverride`), in `Themes/Controls/Shell/ShellTitleBarButton.axaml`,
  merged by `Fluent.axaml`. Flat and square; `EnigmaHoverBrush` under the pointer and
  `EnigmaPressedBrush` when pressed, as for the window's own buttons; foreground
  `EnigmaForegroundBrush`, `EnigmaForegroundTertiaryBrush` when disabled, with no fill; at least 46
  wide, the width of a window button; padding 12,0; font size 12; content centred; not a tab stop;
  as wide as its content, at the left of the room it is given, so that in the leading slot, which
  takes all the room the bar has left, the rest of the bar still moves the window. The template is
  one `ContentPresenter`, `PART_ContentPresenter`, which carries the fill.
- It is as high as the bar: while its `VerticalAlignment` is `Stretch`, which is the default, it asks
  for all the height it is offered, when that height is finite. A presenter that centres its content
  then arranges it over the whole height, and so does a panel that passes the height on (a horizontal
  `StackPanel` of several buttons). With another alignment, or an unbounded height, it is as high as
  its content. `Height`, `MinHeight` and `MaxHeight` apply as for any control.
- The window's slots, their margins and the window's own buttons are unchanged.

### 3.4 Showcase

The About button is a `ShellTitleBarButton`; the window's `Button.title-bar` styles go.

## 4. PHASE01 — Window corners of radius 8

**Status:** DONE

1. Theme: `CornerRadius` 8, and the comment above the theme.
2. Tests: the default radius, and that it is no longer tied to the editors'; the content's 7.5; the
   drawn border's 8.
3. Run on X11 in an off-screen KWin: border, shadow and content at the new radius, square when
   maximized; an enlarged corner, both variants.
4. `docs/guides/shell.md`: the property table, the X11 note, the verification row.

**Acceptance**
- [x] A `ShellWindow` that sets nothing has a `CornerRadius` of 8.
- [x] Where Avalonia draws the frame, the border has a radius of 8 and the content is clipped to 7.5.
- [x] Maximized, and where the system draws the frame, the corners are still square.
- [x] A radius the application sets is still the one used.
- [x] The guide gives 8 as the default.

## 5. PHASE02 — Wider, darker window shadow

**Status:** DONE

1. `ShellChrome`: `DrawnShadowRoom` 40; `DrawnShadow` as in §3.2; the XML docs of both.
2. Tests: the room; the cap of 40 %; the rule that every layer ends inside its room still holds.
3. Run on X11 in an off-screen KWin: read the values back from the live decorations; the client area
   keeps the size asked for; measure the darkening beside a system-decorated window, both variants,
   and settle the final values.
4. `docs/guides/shell.md`: the room in the note and in the verification row.

**Acceptance**
- [x] Where Avalonia draws the frame, the shadow's room is 40 px on every side.
- [x] No layer is cut off by the edge of the platform window, and none is more than 40 % opaque.
- [x] Measured on X11, the shadow is darker than `FEATURE-1ED3`'s at the edge and at 8, 16 and 24 px,
      on every side.
- [x] The client area keeps the size the application asked for.
- [x] A `WindowDecorationsTheme` the application sets is still kept as it is.
- [x] The guide gives the new room.

## 6. PHASE03 — Title bar button control

**Status:** DONE

1. `Controls/Shell/ShellTitleBarButton.cs`, `Themes/Controls/Shell/ShellTitleBarButton.axaml`, the
   `ResourceInclude` in `Fluent.axaml`.
2. Tests: the catalogue entry; in the trailing slot, in the leading slot and in a horizontal
   `StackPanel` of two, the button has the top and the height of the panel button; it follows
   `TitleBarHeight`; at least 46 wide, wider with a long text; its natural height with another
   `VerticalAlignment`, and with an unbounded height; an explicit `Height` wins; flat at rest, the
   hover and pressed brushes, no fill and the tertiary foreground when disabled; not a tab stop; a
   click runs its command; a double-click on it leaves the window's state alone; disabled while a
   dialog is open.
3. Rendered frames (headless Skia) of a title bar with one and with two buttons, at rest and under the
   pointer, Dark and Light.
4. `docs/guides/shell.md`: *Your own items in the title bar* uses the control in place of the style
   block; the key types; a note on how it takes its height.

**Acceptance**
- [x] A `ShellTitleBarButton` in either slot of a `ShellWindow` is as high as the panel button, and
      starts at the same height.
- [x] Several of them in a horizontal panel are each that high.
- [x] It needs no style of the application's to be flat, to react to the pointer, and to stay flat
      while disabled.
- [x] Content already in a slot (text, a text box) is laid out as before.
- [x] Zero warnings, `AVLN` included; the new type is documented.
- [x] The guide shows the control, and no longer the style block.

## 7. PHASE04 — Showcase uses the title bar button

**Status:** TODO

1. `samples/…/Views/MainWindow.axaml`: the About button is a `ShellTitleBarButton`; the
   `Button.title-bar` styles are removed; the icon keeps the foreground of the button's state.
2. Rendered frame of the showcase's title bar (headless Skia), Dark and Light, at rest and with the
   button under the pointer; the button's bounds read from the live window.
3. The showcase started on the X11 backend in the off-screen KWin.

**Acceptance**
- [ ] The showcase's About button has the height and the top of the panel button beside it.
- [ ] Its icon is drawn in the foreground brush, and in the tertiary one while a dialog is open.
- [ ] `MainWindow.axaml` holds no style for title bar buttons.
- [ ] The About command still runs from the button.

## 8. Out of scope

- The window's own buttons (`Button.chrome`): their look and their markup stay.
- The alignment and the margins of the title bar's slots.
- A toggle or a drop-down variant of the title bar button.
- Telling the X11 window manager where the shadow is, and narrowing the band the window is resized
  from: `FEATURE-1ED3` left both out, for the same reason.
- Corners and shadow on Windows and macOS, where the system draws them.
- Release notes and the version: the next release item's.

## 9. Beyond the draft

| Dimension | Resolution |
|---|---|
| Security, input validation | Not applicable: no input surface |
| Performance | One wider blur on the frame Avalonia draws on X11; nothing per frame in the title bar |
| Concurrency | Not applicable: UI thread only |
| Error handling | An unbounded height: the button is as high as its content, nothing thrown |
| UX edge cases | Maximized and full screen; several buttons; a long text; disabled while a dialog is open; a bar height changed at run time; the button used outside a title bar |
| Accessibility, internationalization | Not a tab stop by default, like the window's buttons; `Focusable="True"` opts in. The name and the tooltip of an icon-only button are the application's. No text of the library's |
| Observability | Not applicable |
| Compatibility | Two default looks change, and the shadow's margin on X11 grows from 24 to 40 px; one public type is added; no member is removed or renamed; content already in a slot is laid out as before |
| Deployment, licensing | Not applicable: no dependency added |
| Testing | Headless tests per phase; rendered frames for the title bar; the X11 backend in an off-screen KWin for the frame |
| Documentation | `docs/guides/shell.md` in the phase that changes it; XML docs on the new type |

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The new radius | 8 | The top of "2 to 4 more": a second request for larger should not need a third. It is the radius of the library's dialogs, cards and info bars, and of Windows 11's windows | 6, the cautious end; 7, on no grid |
| Size of the shadow's room | 40 px, uniform | The shadow fills its room already, so only a wider room makes it bigger; at 40 it is still visible 24 px out, as the system's is. `FEATURE-1ED3` named 40 as the value for that | 32: fades out near 20 px, and risks a third round; 48: a wider invisible band; a taller bottom than top, rejected by `FEATURE-1ED3` |
| How much darker | Layers up to 40 % opaque, final values measured beside the system's shadow | "A bit darker": the platform theme's 50 % black is what read as harsh | Keeping the cap of a third; no cap |
| The cost of the wider room on X11 | Accepted, and written in the guide | The maintainer asked for a bigger shadow knowing the room is the window's; the other way is Xlib code in a control library | Keeping 24 px, which cannot hold a bigger shadow |
| Where the button's height is fixed | In the library | The draft says it: buttons of applications built on the library have to look right, not only the showcase's | Fixing the showcase's style only |
| The form it takes | A control, `ShellTitleBarButton`, with its own theme | Every look the library ships is a type's default theme; an application's styles can still change it; it does not depend on the template of Fluent's button | A `title-bar` class styled inside the window's template: wins over the application's own styles, and cannot make the button higher; a string-keyed theme: the library has none |
| How it gets the bar's height | It asks for all the height it is offered | Works in a slot as it is and in a panel of several, and changes nothing for other content | Slots that stretch their content: text and text boxes already in a slot would move or grow, a break of 1.5.0; a `Height` bound to `TitleBarHeight`: one pixel too high above the separator |
| Whether it is a tab stop | No, by default | The window's own buttons are none, and a click does not take the focus away from the page | A tab stop by default |
| Its width | At least 46, padding 12,0 | An icon button has the pitch of the window buttons; a text button grows | The 14,0 padding of the showcase's style: 44 wide, off the pitch by two |
| The window's own buttons | Unchanged | The draft is about the application's buttons | Rebuilding them on the new control |
| The slots' margins | Unchanged | Other content relies on them; a gap before the window's buttons tells the application's buttons apart | Dropping the trailing slot's right margin |
| Order of the phases | Corners, shadow, button, showcase | The three parts are independent; the showcase needs the control | The draft's order, which is the same |
| Release notes | Not touched | `RELEASENOTES.md` describes 1.5.0; the next release item writes the next one | An "unreleased" section |
