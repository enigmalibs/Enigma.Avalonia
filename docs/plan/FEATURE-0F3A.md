# FEATURE-0F3A — Chosen looks: navigation and editors

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-01-chosen-looks

## 1. Objective

Bring the maintainer's choice from the look lab (`FEATURE-AA4E`) into the library, then delete the lab:

| Family | Choice |
|---|---|
| Settings card, content dialog, overlay, info bar | The current look stays |
| Navigation | `Rail` (Crisp), with the accent: strong on the left of the selected entry, subtle behind it |
| Editors | `Ink` (Crisp), with a 1 px frame while the editor does not have the focus |

## 2. Context & constraints

- The two looks exist as showcase-local themes: `LookLab/Looks/NavigationRail.axaml` and
  `LookLab/Looks/EditorInk.axaml`. They move into the library's own theme files; `ResourceKeyTests`
  allows one `ControlTheme` per control.
- `Rail` draws the selection inside the entry, and an entry does not know that it is selected: the lab
  sets a class by hand. The library needs a `:selected` pseudo-class on `NavigationItem`.
- The separator of a rail added with `AddNavigationBar` is set in code (`ShellNavigationLink.Shape`), so
  the 2 px line has to be changed there too.
- `docs/guides/editors.md` documents `PART_Border` as the element whose brush, thickness and fill an
  application restyles. That contract stays.
- Existing brushes only: no new palette key. `Brushes.axaml` and `Colors.axaml` also ship in Mobile and
  are not touched.

## 3. Design

**Navigation.** The rail has a 2 px line in `EnigmaBorderBrush`. The list item around an entry paints
nothing; the entry draws, from the back: hover band and two rules, accent tint, accent bar, icon and title.

| State | Look |
|---|---|
| At rest | Icon and title at 0.7 opacity |
| Under the pointer | Full strength, `EnigmaHoverBrush` band |
| Selected | `EnigmaAccentBrush` bar on the left edge, the same brush at low opacity over the cell, two neutral rules, semi-bold title |

Lying down (horizontal), the rules stand at the sides and the bar lies on the bottom edge. The four
display modes and their sizes do not change.

**Editors.** Window tone, 4 px corners, semi-bold title in the foreground tone, the unit on a band of its
own. Frame: 1 px `EnigmaBorderBrush` at rest, 1 px tertiary tone under the pointer, 2 px accent with the
focus; the error tone replaces the colour, never the thickness. The frame grows outwards into a 1 px
margin, as today, so neither the text nor the editor's size changes. The rule before the unit is 1 px in
every state, for the same reason.

## 4. PHASE01 — Navigation rail look

**Status:** DONE

1. `NavigationItem` gets `:selected`, set by its rail: when the selection changes, and when an entry
   arrives. A rail touches only the entries it holds, so an entry handed to another rail keeps the state
   that rail gave it.
2. `Rail`'s two templates replace the library's, with the accent; 2 px separator, in
   `ShellNavigationLink` as well.
3. Tests; `navigation.md`, `shell.md`, `theming.md`.

**Acceptance**
- [x] Exactly the selected entry carries `:selected`: after a click in either list, a change in code, a
      late entry, a cleared selection, and when the entry moves to another rail.
- [x] The bar and the tint are visible on the selected entry only, and both use the accent brush.
- [x] The separator is 2 px on all four sides of a shell, and an application's own `BorderThickness` wins.
- [x] The four display modes hold in both orientations and both variants, checked on frames.

## 5. PHASE02 — Editors look

**Status:** DONE

1. `Ink`'s two templates replace the library's, with the 1 px frame at rest.
2. Tests; `editors.md`, `theming.md`.

**Acceptance**
- [x] The frame is 1 px at rest, under the pointer and in error; 2 px with the focus, in error or not.
- [x] Taking the focus moves neither the text, the unit nor the editor's bounds, for both templates.
- [x] The unit's band stays inside the rounded frame, with and without action content, on frames.

## 6. PHASE03 — Remove the look lab

**Status:** TODO

1. Delete `samples/…/LookLab/`, its rail entry and its two registrations.

**Acceptance**
- [ ] No reference to the lab is left outside `docs/plan/`, `docs/done/` and the roadmap.
- [ ] The showcase starts, and every page on its rail opens without a reported failure.

## 7. Out of scope

Ribbon and docking; the framework's `TextBox` and `ComboBox`; new palette keys; Mobile; the version and
the release notes, which belong to the next release item.

## 8. Beyond the draft

| Dimension | Resolution |
|---|---|
| Security, input validation | Not applicable: appearance only |
| Performance | One pass over the rail's entries per selection change; rails are short |
| Concurrency | Not applicable: UI thread only |
| Error handling | Not applicable: no new failure path |
| UX edge cases | Late entries, cleared selection, entry moved between rails, every editor state |
| Accessibility | The selection is not carried by colour alone: bar, rules and semi-bold title. Text contrast on the tint checked in both variants |
| Observability | Not applicable |
| Compatibility | `:selected` is an addition. Styles on `PART_Root`, `PART_Icon`, `PART_Header` and `PART_Border` still apply; a style on the rail's `ListBoxItem` background no longer shows the selection — recorded for the release notes |
| Deployment, licensing | Not applicable |
| Testing | Headless tests per phase; frames for the look |
| Documentation | The guides, in the phase that changes them |

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which look "Veil Crisp" is, for navigation | `Rail` | It is the Crisp look of the Navigation tab. `Veil` is the Crisp overlay, which has neither a left edge nor a selected entry, and the draft keeps the current overlay | Carrying the overlay's traits over to the rail |
| How strong "strong-ish" is | The accent brush at full strength, on `Rail`'s 3 px bar | A thin bar needs the full colour to read as the accent | A wider or a translucent bar |
| How subtle the background is | The accent brush at low opacity, final value set on frames | Follows `AccentPalette` at run time without a new key | `EnigmaSelectionBrush`, which is today's strong fill |
| The rest of `Rail` | Unchanged and neutral | The draft names two places for the accent | Accent on the rules, the icon or the title |
| Bar when the rail is horizontal, or on the right | Bottom edge; left edge | As in the lab; a right-hand rail keeps the "left" the draft asks for | Following the rail's outer edge |
| How an entry knows it is selected | A `:selected` pseudo-class set by the rail | The follow-up recorded in `FEATURE-AA4E-PHASE03`; same mechanism as the display modes | A public `IsSelected` property, which nobody asked for |
| Frame in error, without the focus | 1 px, in the error tone | "1 px when not focused" has no exception | 2 px in error |
| How the frame grows | Into a 1 px margin, as in today's theme | Keeps `PART_Border` as the documented restyling hook | A second border drawn on top |
| The framework's `TextBox` and `ComboBox` | Unchanged | The draft says editors; those keys also ship in Mobile. Noted as a follow-up | Retoning them in the same item |
| The look lab | Deleted | `FEATURE-AA4E` §2: it goes once the choice is implemented, and all six families are decided | Keeping it in the showcase |
