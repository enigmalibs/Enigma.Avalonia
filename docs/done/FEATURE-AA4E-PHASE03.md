# FEATURE-AA4E-PHASE03 — Navigation

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

A *Navigation* tab in the showcase's temporary *Look lab*: four working rails — today's look, then
**Rail**, **Pill** and **Glow** — and one selector that puts all four in the same display mode.
Nothing in the library changes.

| Name | Direction | What it changes |
|---|---|---|
| `Rail` | Crisp | No colour in the selection: a neutral band between two rules, a bar on the edge, a bolder title, and the other entries standing back; a 2 px line beside the rail |
| `Pill` | Soft | Each entry is a rounded pill set in from the rail's edges, filled with the selection colour when selected; the rail is a quieter tone with no line, and 4 px wider where it shows icons only |
| `Glow` | Accent | An accent bar on the rail's outer edge, a glow of the accent fading across the cell, the icon in the accent colour; the rail itself is today's |

## Files touched

- **Created** in `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/`: `NavigationLookView.axaml(.cs)`,
  `NavigationSample.axaml(.cs)`, `DisplayModeOption.cs`, `Looks/NavigationRail.axaml`,
  `Looks/NavigationPill.axaml`, `Looks/NavigationGlow.axaml`; and this file
- **Modified** `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/LookLabPageView.axaml` (the tab),
  `samples/Enigma.Avalonia.Desktop.Showcase/LookLab/LookLabPageViewModel.cs` (the display modes and
  the selected one), `docs/roadmap.md`, `docs/plan/FEATURE-AA4E.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What a preview hosts | `NavigationSample`: a `NavigationView` of its own with four entries and a footer entry, and the selected entry's name beside it | An entry is a control, so each rail needs its own; with no navigation service the rail selects and opens nothing |
| Where the selection is drawn | Inside the entry, in all three suggestions; the list item around it paints nothing | A pill set in from the edges, an indicator bar and a coloured icon cannot be drawn by the list item, which is one presenter with a background |
| How an entry knows it is selected | The sample sets a `selected` class on it from the rail's `SelectedItem` | The library has no such state: only the list item has `:selected`, and the entry is not its logical child. See the follow-up |
| The selector | A row of four choices with plain words, one click each, bound to one property of the page's ViewModel | Four looks in four modes are compared by flipping; a drop-down needs two clicks a flip |
| Muted entries in `Rail` | Opacity 0.7 on icon and title | The palette's secondary tone is too weak for an 11 px label; no new colour |
| The glow of `Glow` | The accent brush under an opacity mask | Fades to nothing without passing through grey, and follows the accent at run time |
| Horizontal orientation | Restated in every suggestion: rules at the sides, bar on the outer edge, glow rising from it | A theme that only works upright could not be moved into the library |

## Deviations & follow-ups

- **A chosen look needs one addition to the library:** a `:selected` pseudo-class on
  `NavigationItem`, set by `NavigationView` where it synchronises its two lists. The three themes
  then read `^:selected` where they read `^.selected` today, and `NavigationSample` loses its
  stand-in. Until then the suggestions cannot be applied to the application's own rail.
- The lab shows upright rails only. The horizontal styles were rendered once off-screen (below), not
  put on the page.
- Under *Current*, hover is drawn by the list item, as in the library today.
- `EnigmaHoverBrush` is close to the rail's surface in Dark, so hover is as faint in `Rail` and
  `Glow` as it is today; `Rail` also brings the hovered entry to full strength.

## Documentation sweep

Nothing documents the showcase's pages; nothing was made wrong.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-7D44-PHASE01.md`.
- After this dev: `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 698 passed, 0 failed, 0 skipped.
- Fix cycles used: 0 of 3.
- Rendered off-screen at 1280 × 1300, Dark and Light, in each of the four display modes, with the
  pointer-over state forced on one entry of every rail: a selected, a hovered and plain entries are
  on screen in every suggestion and every mode.
- Read from the running page: the three suggested rails and their entries have lab themes, the
  current one has none; every rail has `PART_ItemsListBox` and `PART_FooterListBox`; the rails are
  90, 56, 220 and 44 px wide in the four modes (`Pill`: 60 and 48 where icons only); the entries
  carry their title as a tooltip in the two tooltip modes and none in the two others.
- With real pointer events on the headless platform: a different entry clicked in each rail — the
  footer entry in one — is that rail's `SelectedItem` and the only entry marked selected, while the
  application's rail stays on *Look lab*.
- The four rails turned horizontal, in two display modes, Dark and Light: no fault, and each look
  holds.
