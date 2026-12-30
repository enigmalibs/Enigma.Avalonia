# CODE-REVIEW-803B — [Low] Stale comments and unused leftovers

**Completed:** 2026-12-30
**Branch:** `review/code-review-803b-leftovers`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Six leftovers from the review: a field nothing read, a class nothing defined, and comments that sent the reader
to "§2.4.3" or "PHASE03" of an unnamed plan or described the default button wrongly.

## Files touched

- Modified: `samples/Enigma.Avalonia.Desktop.Showcase/Enigma.Avalonia.Desktop.Showcase.csproj`, `samples/Enigma.Avalonia.Desktop.Showcase/Program.cs`, `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/NavigationDemoPageViewModel.cs`, `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonDropDownButton.cs`, `src/Enigma.Avalonia.Desktop/Enigma.Avalonia.Desktop.csproj`, `src/Enigma.Avalonia.Desktop/Themes/Brushes.axaml`, `src/Enigma.Avalonia.Desktop/Themes/Controls/InfoBar.axaml`, `tests/Enigma.Avalonia.Desktop.UnitTests/Enigma.Avalonia.Desktop.UnitTests.csproj`, `tests/Enigma.Avalonia.Desktop.UnitTests/ThemeDictionaryTests.cs`

## Decisions taken at build time

- **The same bare plan references removed from the project files too.** References that name their plan stay.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 556 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- A search finds no bare phase or plan section any more in the source, the showcase and the tests.
- Fix cycles used: 0 of 3.
