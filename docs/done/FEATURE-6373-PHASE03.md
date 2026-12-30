# FEATURE-6373-PHASE03 — Showcase picker & guides

**Completed:** 2026-12-30
**Branch:** `feature/feature-6373-phase03-accent-docs`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

The showcase's settings page has an *Accent colour* card that re-colours the running application, and
the guides and both READMEs explain `AccentPalette`.

## Files touched

- **Created** `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/AccentChoice.cs`, this file
- **Modified** the showcase's `App.axaml`, `ViewModels/SettingsPageViewModel.cs`,
  `Views/SettingsPageView.axaml`
- **Modified** `docs/guides/theming.md`, `docs/guides/mobile.md`, `docs/guides/README.md`, `README.md`,
  `src/Enigma.Avalonia.Mobile/README.md`, `docs/roadmap.md`, `docs/plan/FEATURE-6373.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Showcase at startup | An empty `AccentPalette` | The showcase keeps showing the theme's default look |
| The guide's retheming recipe | Overrides the background and surface colours, no longer the accent | `AccentPalette` is now the way to change the accent; the recipe covers the rest |

## Deviations & follow-ups

- The house skill `enigma-avalonia-desktop`, outside this repository, documents version 1.2.0 and does
  not know `AccentPalette`.

## Documentation sweep

The guides and READMEs above are this phase's subject. Nothing else was stale.

## Build/test evidence

- Build 0 warnings, 0 errors; 373 passed, 0 failed, 0 skipped. Baseline: see `FEATURE-782D-PHASE01`.
- Picker driven off-screen: Orange (Dark), Teal (Light), then *Theme default*, which gives back the
  original colours. Rendered frames checked by eye.
- The three code blocks added to the guides, extracted from the files, compile against the libraries
  with 0 warnings. The controls the guide names were checked: brushes resolved or live controls read.
- Fix cycles used: 0 of 3.
