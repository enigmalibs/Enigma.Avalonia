# FEATURE-0F3A-PHASE01 — Navigation rail look

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-chosen-looks

## Summary

`NavigationView` and `NavigationItem` take the look lab's `Rail`, with the accent. The selected entry has
a 3 px bar of the accent on its left edge and a 12 % tint of the accent behind it, between two neutral
rules, with a semi-bold title. The other entries stand back until the pointer is over them, and the line
beside the rail is 2 px. An entry now knows that it is selected: its rail gives it `:selected`.

## Files touched

- **Created** `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/NavigationSelectionTests.cs`, this file
- **Modified** in `src/Enigma.Avalonia.Desktop/`: `Controls/Navigation/NavigationItem.cs`,
  `Controls/Navigation/NavigationView.cs`, `Controls/Shell/ShellNavigationLink.cs`,
  `Themes/Controls/Navigation/NavigationItem.axaml`, `Themes/Controls/Navigation/NavigationView.axaml`
- **Modified** in `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/`: `ControlCatalog.cs`,
  `NavigationViewTests.cs`, `ShellWindowConfigurationTests.cs` (the 2 px separator)
- **Modified** `docs/guides/navigation.md`, `docs/guides/shell.md`, `docs/guides/theming.md`,
  `docs/roadmap.md`, `docs/plan/FEATURE-0F3A.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Strength of the tint | 12 % | Compared with 16 % on frames, both variants: 12 % is the subtler one and still marks the entry |
| The tint and the band | Two layers, `PART_Tint` under `PART_Band` | The opacity applies to the accent only; the rules keep their own colour |
| Which entries a rail marks | Those it holds, each time | Unmarking "the previous entry" would reach into another rail once that entry has moved there |
| The part `Rail` called `PART_Back` | `PART_Band` | Says what it draws, now that it is public to `/template/` selectors |
| Separator of a shell's rail | A constant in `ShellNavigationLink`, 2 px | The link chooses the side in code, so the theme's setter does not reach it |

## Deviations & follow-ups

- **For the next release notes:** the selection is no longer drawn by the rail's `ListBoxItem`. An
  application that restyled `ListBoxItem:selected` inside the rail restyles `NavigationItem:selected`
  instead; the guide says so. An application that set `BorderThickness="1,0,0,0"` by hand keeps a 1 px
  line.
- A rail on the right of the content has the bar on the left edge too, which is the side of the content.
- The `enigma-avalonia-desktop` house skill is outside this repository and was not touched.

## Documentation sweep

`navigation.md` (the selected entry, the separator's values, the parts and `:selected`), `shell.md` (the
hand-placed separator of one sample), `theming.md` (the roles of three colours).

## Build/test evidence

- **Baseline of the run** (branch `feature/2027-01-01-chosen-looks` at `14fd79e`, before this dev's first
  change): `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 698 passed, 0 failed, 0 skipped. A clean baseline: the
  strict rule applies to every dev of the run.
- After this dev: build 0 warnings, 0 errors; 706 passed, 0 failed, 0 skipped.
- Tests added: `NavigationSelectionTests`, 8 cases — one entry marked after clicks in both lists and
  changes in code, late arrival, an entry that changes rail, the accent on the selected entry only in both
  orientations, the bar's place, the list item painting nothing, the pointer leaving the selected entry as
  it is.
- Rendered off-screen, Dark and Light: the four display modes, upright and lying down, with a selected, a
  hovered and plain entries; and the showcase's own window, where each of its 13 entries in turn is the
  only one marked.
- Contrast, computed from the palette (Dark / Light): title on the tint 6.6 / 12.2, resting title 4.5 / 5.6,
  accent bar on the rail 3.2 / 3.6.
- Fix cycles used: 0 of 3.
