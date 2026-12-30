# CODE-REVIEW-7187 — [Medium] The same setters are repeated instead of shared through a style

**Completed:** 2026-12-30
**Branch:** `review/code-review-7187-repeated-xaml`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

The rail's two lists carried the same eighteen lines of styles, and the showcase pages repeated the look of
their texts. Each group of setters now exists once.

## Files touched

- Modified: `samples/Enigma.Avalonia.Desktop.Showcase/App.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/BaseControlsPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/ChartsPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/CollectionViewPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/DialogsTestingPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/DockingTestingPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/DummyPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/EditorsTestingPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/NavigationDemoPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/RibbonTestingPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/ServicesTestingPageView.axaml`, `samples/Enigma.Avalonia.Desktop.Showcase/Views/SettingsPageView.axaml`, `src/Enigma.Avalonia.Desktop/Themes/Controls/Navigation/NavigationView.axaml`

## Decisions taken at build time

- **The rail's styles match its own two lists only** (`ListBox.rail`): the logo is the application's content
  and may hold a list too.
- **They stay in the template.** A control theme cannot reach the inside of a list's items.

## Deviations & follow-ups

- Two more groups went to `App.axaml` with the titles: `hint` had six copies, `section` three and six written
  out inline.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 521 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- All eleven pages were rendered in dark and light before and after: identical, pixel for pixel, except inside
  the charts. Those are animated, and differ between two renders of the same build too.
- Fix cycles used: 0 of 3.
