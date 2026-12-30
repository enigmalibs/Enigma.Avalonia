# FEATURE-6373-PHASE02 — AccentPalette in Mobile

**Completed:** 2026-12-30
**Branch:** `feature/feature-6373-phase02-accent-mobile`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`Enigma.Avalonia.Mobile` ships the same `AccentPalette`, as `Enigma.Avalonia.Mobile.Theming.AccentPalette`:
one linked source file, its namespace chosen by a compilation constant.

## Files touched

- **Modified** `src/Enigma.Avalonia.Mobile/Enigma.Avalonia.Mobile.csproj`,
  `src/Enigma.Avalonia.Desktop/Theming/AccentPalette.cs`
- **Created** `tests/Enigma.Avalonia.Mobile.UnitTests/Theming/AccentPaletteTests.cs`,
  `AccentedTheme.axaml`, `AccentedTheme.axaml.cs`, this file
- **Modified** `tests/Enigma.Avalonia.Mobile.UnitTests/TestApp.axaml` (comment), `CLAUDE.md`,
  `docs/guides/mobile.md`, `docs/roadmap.md`, `docs/plan/FEATURE-6373.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Testing the XAML form | A compiled dictionary in the mobile test project | It is what an application compiles, and needs no extra package |
| Repeating the derivation tests | No | Same source file, covered by the desktop tests |

## Deviations & follow-ups

None.

## Documentation sweep

`CLAUDE.md` (architecture, gotcha 11) and the mobile guide said that the package holds no C# type:
corrected. The feature itself is documented in PHASE03.

## Build/test evidence

- Build 0 warnings, 0 errors; 373 passed, 0 failed, 0 skipped (4 cases added). Baseline: see
  `FEATURE-782D-PHASE01`. Fix cycles used: 0 of 3.
- The mobile assembly exports `AccentPalette` and nothing else, asserted by a test.
