# CODE-REVIEW-7187 — [Medium] The same setters are repeated instead of shared through a style

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-7187-repeated-xaml`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** XAML-06 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Declare the list styles once in the `NavigationView` theme, and a `page-title` style once in the showcase's `App.axaml`.

## 2. Context

The rail's two lists carry the same eighteen lines of styles, and eleven pages repeat the three setters of their title. A change made in one copy only is a visual bug waiting to happen.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Themes/Controls/Navigation/NavigationView.axaml:26-44`
- `src/Enigma.Avalonia.Desktop/Themes/Controls/Navigation/NavigationView.axaml:51-69`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/BaseControlsPageView.axaml:11`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/ChartsPageView.axaml:32`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/CollectionViewPageView.axaml:32`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/DialogsTestingPageView.axaml:25`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/DockingTestingPageView.axaml:38`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/DummyPageView.axaml:16`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/EditorsTestingPageView.axaml:25`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/NavigationDemoPageView.axaml:34`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/RibbonTestingPageView.axaml:135`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/ServicesTestingPageView.axaml:26`
- `samples/Enigma.Avalonia.Desktop.Showcase/Views/SettingsPageView.axaml:26`

**Rule** — review-standards `reference/xaml.md` §Redundancy.

## 3. Acceptance criteria

- [x] One copy of each setter group.
- [x] Rail and page titles render as before.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
