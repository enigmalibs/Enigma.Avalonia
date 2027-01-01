# FEATURE-7D44 — Navigation display modes

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-01-shell-nav-look

## 1. Objective

A developer chooses how the navigation rail draws its entries, with one enum: a small icon with a
tooltip, a small icon with the title beside it, a large icon with a tooltip, or a large icon with the
title below it. The last one is what the rail draws today, and stays the default.

## 2. Context & constraints

- `NavigationView` is a `TemplatedControl` with two `ListBox`es (`PART_ItemsListBox`,
  `PART_FooterListBox`); `NavigationItem` is a `TemplatedControl` too, drawn as a 24 px `PathIcon` over
  an 11 px label. The rail pushes `:vertical` / `:horizontal` onto every entry, late ones included
  (`OnEntryPrepared`).
- `PaneSize` (default 90) is the rail's width when vertical, its maximum height when horizontal.
  A 90 px rail around an 18 px icon would look wrong, so the width has to follow the mode.
- An entry's template root has no background, so only its ink receives the pointer (CLAUDE.md
  gotcha 6): a tooltip set on it would show over the icon's strokes only.
- `ControlCatalog` lists the named parts of every template; a new name must be added there.
- Library templates may reference `Enigma*` brush keys only (`ResourceKeyTests`).

## 3. Design

`NavigationDisplayMode`, in `Enigma.Avalonia.Desktop.Controls.Navigation`:

| Member | Icon | Title | Vertical width | Horizontal height |
|---|---|---|---|---|
| `LargeIconWithTitleBelow` (default) | 24 | below, 11 px | 90 | 90 |
| `LargeIconWithTooltip` | 24 | tooltip | 56 | 56 |
| `SmallIconWithTitleBeside` | 18 | beside, 13 px | 220 | 44 |
| `SmallIconWithTooltip` | 18 | tooltip | 44 | 44 |

- `NavigationView.DisplayMode` (styled property, default `LargeIconWithTitleBelow`).
- The sizes above are theme setters on `PaneSize`, selected by mode: a `PaneSize` the application sets
  itself still wins, and the property's default value stays 90.
- The rail gives each entry its mode the way it gives it its orientation: one pseudo-class among
  `:large-below`, `:large-tooltip`, `:small-beside`, `:small-tooltip`, set when the mode changes and when
  an entry is prepared. The entry's theme lays itself out from it.
- In the two tooltip modes the entry's `Header` is its tooltip; in the two title modes it has none.
- The entry fills its cell and has a transparent background, so the tooltip and the pointer work over
  the whole cell. The cell's padding moves from the `ListBoxItem` into the entry.

## 4. PHASE01 — Display mode enum, rail and item

**Status:** DONE

1. `Controls/Navigation/NavigationDisplayMode.cs`.
2. `NavigationView`: the `DisplayMode` property; the mode pushed to the entries with the orientation,
   late entries included.
3. `NavigationItem`: the pseudo-class and the tooltip applied from one internal method.
4. `Themes/Controls/Navigation/NavigationItem.axaml` and `NavigationView.axaml`: the four layouts in
   both orientations, and the `PaneSize` setters.
5. Tests: each mode's pseudo-class on early and late entries; tooltip present in the tooltip modes and
   absent in the others, following a `Header` change; `PaneSize` per mode and an explicit `PaneSize`
   winning; label visibility and icon size per mode; the default unchanged. `ControlCatalog` updated.

**Acceptance**
- [x] The four modes render as the table says, vertical and horizontal.
- [x] A rail that sets nothing looks and measures as before: same parts, 90 wide, icon over label.
- [x] An explicit `PaneSize` is kept in every mode.
- [x] Switching the mode at run time updates every entry, and an entry added later follows it.

## 5. PHASE02 — Showcase switch and guide

**Status:** TODO

1. Showcase: the Navigation page gets a *Display mode* card that switches the main rail while the
   application runs.
2. `docs/guides/navigation.md`: the property and the enum in the tables, a short usage section;
   `README.md`: the feature line.

**Acceptance**
- [ ] The showcase's rail changes mode from the Navigation page, checked on rendered frames.
- [ ] Every snippet added compiles against the public API.

## 6. Out of scope

A collapsible pane with a toggle button; per-entry display modes; badges. The selected-entry look is
`FEATURE-AA4E`'s subject, not this item's.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Names of the four members | `LargeIconWithTitleBelow`, `LargeIconWithTooltip`, `SmallIconWithTitleBeside`, `SmallIconWithTooltip` | Each name says both things the draft lists; "beside" holds in a right-to-left layout | `Compact` / `Expanded` style names, which hide the icon size |
| Default | `LargeIconWithTitleBelow` | It is today's look: no application changes appearance on update | The narrowest mode as a "modern" default |
| Rail width per mode | Theme setters on `PaneSize` | Keeps the public default at 90 and lets an explicit value win | `PaneSize` default `NaN` meaning automatic; a second property |
| Small icon size | 18 px | 16 px reads as a toolbar glyph in a rail; 18 keeps the weight of the 24 px one | 16 px, 20 px |
| Where the tooltip goes | On the entry, which now fills its cell | One place, works for the pointer over the whole cell | On the `ListBoxItem` container from the rail's code |
| How an entry learns its mode | A pseudo-class pushed by the rail, like the orientation | Same mechanism already tested for late entries | A public `DisplayMode` property on `NavigationItem` |
