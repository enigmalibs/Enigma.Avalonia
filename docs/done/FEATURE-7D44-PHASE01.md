# FEATURE-7D44-PHASE01 — Display mode enum, rail and item

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-nav-look

## Summary

`NavigationView.DisplayMode` chooses among four ways of drawing the entries: a large or a small icon,
with the title below it, beside it, or as a tooltip. The default is the look the rail had, and a rail
that sets nothing is unchanged.

## Files touched

- **Created** `src/Enigma.Avalonia.Desktop/Controls/Navigation/NavigationDisplayMode.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/NavigationDisplayModeTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Navigation/NavigationView.cs`,
  `NavigationItem.cs`, `src/Enigma.Avalonia.Desktop/Themes/Controls/Navigation/NavigationView.axaml`,
  `NavigationItem.axaml`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ControlCatalog.cs`,
  `docs/roadmap.md`, `docs/plan/FEATURE-7D44.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Layout panel of an entry | A `DockPanel`: the icon docks on top or on the left, the title fills the rest | One template for the four layouts; a horizontal `StackPanel` would never trim a long title |
| Padding of a cell | On the entry (10; 13,9 beside; 11 small), none on the `ListBoxItem` | The entry has to fill its cell; 10 equals the former 8 + 1 + 1, so the default cell has the same size |
| `LabelMaxWidth` | Applies where the title is below the icon | Beside the icon a title is on one line and is trimmed by the rail's width instead |
| A tooltip the application set on an entry | Never replaced, never removed | The entry only manages the tooltip it set itself |
| Entry parts | `PART_Root`, `PART_Icon`, `PART_Header` now have names | The mode styles and the tests need to reach them |

## Deviations & follow-ups

- In a horizontal rail the logo touches the left edge. It did before this dev (its margin is the
  vertical rail's); left as it is.
- `NavigationItem` no longer has the theme margin of 1: the padding replaces it. An application that
  read `Margin` from an entry gets 0.

## Documentation sweep

`docs/guides/navigation.md` says `LabelMaxWidth` caps the label "in horizontal orientation only" and
does not know `DisplayMode`. Not edited here: that guide is the subject of `FEATURE-7D44-PHASE02`, the
next dev. Nothing else is stale.

## Build/test evidence

- **Baseline of the run** (branch `feature/2027-01-01-shell-nav-look` at `49230d9`, before this dev's
  first change): `dotnet build Enigma.Avalonia.slnx` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 556 passed, 0 failed, 0 skipped. A clean baseline: the
  strict rule applies to every dev of the run.
- After this dev: build 0 warnings, 0 errors; 586 passed, 0 failed, 0 skipped.
- Tests added: `NavigationDisplayModeTests`, 30 cases: the default, the pseudo-class on early and late
  entries, icon size and title per mode, title below or beside, tooltip per mode and following the
  title, an application's tooltip kept, size per mode in both orientations, an explicit size kept, a
  change at run time, the entry filling its cell.
- The four modes were rendered off-screen, vertical and horizontal, Dark and Light, and checked by eye.
- Fix cycles used: 0 of 3.
