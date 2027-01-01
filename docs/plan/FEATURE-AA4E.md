# FEATURE-AA4E — Look lab: restyling suggestions

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-01-shell-nav-look

## 1. Objective

Temporary showcase pages that put several restyling suggestions of the main controls side by side,
each under a unique name, so that the maintainer can name favourites and order the final
implementation. The colours stay the palette's; what changes is border weight, radius, spacing,
elevation and where the accent appears. Nothing in the library changes look in this item.

## 2. Context & constraints

- `ResourceKeyTests` allows one `ControlTheme` per control in the library. The suggestions are
  therefore showcase-local themes, applied with `Theme="{StaticResource …}"`.
- A value written in a control template beats a plain style setter, so a variant of a control whose
  template hard-codes its look (cards, dialog, overlay, info bar, navigation) is a full template. The
  editors bind their chrome to the control, so their variants derive from the library theme.
- `ContentDialog`, `Overlay` and `InfoBar` fill their container and are hidden until `IsOpen`. Shown
  open inside a fixed-size frame they preview in place, without touching the application's hosts
  (finding `CODE-REVIEW-0338`). A previewed dialog must not take the focus.
- The lab is temporary: everything sits in one folder and one rail entry, to be deleted once the
  choice is implemented.

## 3. Design

One rail entry, *Look lab*, opening a page with one tab per family. Every tab shows the current look
first, then the suggestions, each in a titled frame with its name and one line saying what changes.

Three directions run through the families, so a whole direction can be chosen as well as single
variants:

| Direction | Idea |
|---|---|
| Crisp | Heavier, calmer borders (2 px), tighter radius, clear bands and dividers |
| Soft | No border, larger radius, elevation by shadow, more air |
| Accent | The accent as a marker: a stripe, a bar, a tinted icon |

| Family | Crisp | Soft | Accent |
|---|---|---|---|
| Settings card and expander | `Slate` | `Cloud` | `Beacon` |
| Content dialog | `Frame` | `Halo` | `Marquee` |
| Overlay | `Veil` | `Mist` | `Spotlight` |
| Info bar | `Banner` | `Toast` | `Stripe` |
| Navigation | `Rail` | `Pill` | `Glow` |
| Editors | `Ink` | `Pebble` | `Underline` |

Files: `samples/…/LookLab/` holds the page, its ViewModel, the frame control and one view per tab;
`LookLab/Looks/` holds one resource dictionary per look of a family (`SettingsCardSlate.axaml`…), its
themes keyed `Look<Control><Name>`. Existing brushes only. (Amended in PHASE01: one dictionary per
look, not per family, so that a chosen look is one file to move into the library.)

## 4. PHASE01 — Lab page, settings cards

**Status:** DONE

1. The lab page, its tabs and the preview frame style; the rail entry; DI registration.
2. `Slate`, `Cloud`, `Beacon` for `SettingsCard` and `SettingsCardExpander`: a clickable card, a card
   with content, a disabled card, an expander open and closed, for each.

**Acceptance**
- [x] The current look and the three suggestions are on screen together, named.
- [x] Each suggestion keeps every state the library theme has: hover, pressed, expanded, disabled.
- [x] Both variants render, checked on frames.

## 5. PHASE02 — Dialog, overlay, info bar

**Status:** TODO

1. `Frame`, `Halo`, `Marquee` for `ContentDialog`, previewed open with title, icon, text and three
   buttons.
2. `Veil`, `Mist`, `Spotlight` for `Overlay`, around the same busy card.
3. `Banner`, `Toast`, `Stripe` for `InfoBar`, in the four severities.

**Acceptance**
- [ ] Previews stay inside their frames and leave the application's hosts alone.
- [ ] Opening the tab does not move the keyboard focus into a preview.
- [ ] The template parts the controls look up are present in every suggestion.

## 6. PHASE03 — Navigation

**Status:** TODO

1. `Rail`, `Pill`, `Glow` for `NavigationView` and `NavigationItem`, each previewed as a working rail
   with a footer entry.
2. One selector on the tab switches every preview between the four display modes of `FEATURE-7D44`.

**Acceptance**
- [ ] Each suggestion shows selected, hover and normal entries in the four display modes.
- [ ] The previews select independently of the application's rail.

## 7. PHASE04 — Editors

**Status:** TODO

1. `Ink`, `Pebble`, `Underline` for the single-line editors and `MultiLineTextEditor`: empty with
   watermark, filled with unit, with leading and action content, in error, disabled.

**Acceptance**
- [ ] Focus, error and disabled states are visible for each suggestion.
- [ ] No suggestion moves the text when the editor takes the focus.

## 8. Out of scope

Changing any library theme; ribbon and docking, which follow once a direction is chosen; new palette
keys; persisting a choice. The final implementation is a later item, ordered by name.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Where the suggestions live | In the showcase, as keyed themes | The library keeps one theme per control and its tests; deleting the lab is one folder | A switchable "look" setting in the library, before anything is chosen |
| How many | Three per family, along three directions | Enough to compare, and a direction can be taken whole | One-off ideas per control with no common thread |
| Names | One unique word per suggestion | "Cloud" or "Marquee" names one thing in the whole lab | `Variant A/B/C`, repeated in every family |
| Page layout | One rail entry with tabs | Six more rail entries would crowd the rail | One page per family on the rail |
| Dialog, overlay, info bar | Previewed open in frames | Comparable at a glance; the shared hosts stay untouched | Buttons that restyle the real hosts |
| Families | The five the draft names, plus the info bar | It is the overlay family's third member | Ribbon and docking in this round |
| Colours | Existing brushes, with opacity where a tint is needed | "Almost the same colours" | New keys, which would also ship in Mobile |
