# FEATURE-6373-PHASE01 — AccentPalette in Desktop

**Completed:** 2026-12-30
**Branch:** `feature/feature-6373-phase01-accent-desktop`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`Enigma.Avalonia.Desktop.Theming.AccentPalette`, merged after `Fluent.axaml`, re-colours the whole
theme from one `Accent`: the library's accent, hover and selection colours in both variants, and
FluentTheme's `SystemAccentColor*` keys, so check boxes, sliders and accent buttons follow too. The
docking drop preview, a literal blue until now, paints the accent.

## Files touched

- **Created** `src/Enigma.Avalonia.Desktop/Theming/AccentPalette.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Theming/AccentPaletteTests.cs`, this file
- **Modified** `src/Enigma.Avalonia.Desktop/Themes/Controls/Docking/DockingHost.axaml`,
  `docs/roadmap.md`, `docs/plan/FEATURE-6373.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Base class | `ResourceProvider`, answering lookups itself | One change notification per accent change; a `ResourceDictionary` would raise one per key |
| FluentTheme shades | FluentTheme's own lightness steps, reimplemented | Its `ColorPaletteResources` does the same but is documented for `FluentTheme.Palettes` only |
| Accent with an alpha channel | Alpha ignored | The accent fills buttons that carry text |

## Deviations & follow-ups

- The drop preview changes from `#007ACC` to the accent (`#3574F0` by default). For the 1.4.0 notes.
- The declaration from XAML is tested in PHASE02 and used by the showcase in PHASE03: a test here would
  need `Avalonia.Markup.Xaml.Loader`, a package the solution does not have.

## Documentation sweep

Guides and READMEs are PHASE03's subject.

## Build/test evidence

- Build 0 warnings, 0 errors; 369 passed, 0 failed, 0 skipped (16 cases added). Baseline: see
  `FEATURE-782D-PHASE01`.
- Derived from `#3574F0`, every hover and selection channel is within 6 units of the palette's own.
- Text on the selection keeps 4.5:1 or better for seven accents, white, black and yellow included.
- Showcase rendered off-screen with a purple and a yellow accent, Dark and Light: navigation rail,
  check boxes, radio buttons, drop preview and logo all follow.
- Fix cycles used: 0 of 3.
