# FEATURE-6373 — One accent colour for every control

**Status:** IN PROGRESS
**Type:** FEATURE
**Branches:** `feature/feature-6373-phase01-accent-desktop`, `feature/feature-6373-phase02-accent-mobile`, `feature/feature-6373-phase03-accent-docs`
**Run:** feature/2026-12-30-accent-net10-release

## 1. Objective

A developer sets **one colour** and every control follows it, this library's and FluentTheme's alike,
in both variants, while the rest of the Enigma look stays as it is. Desktop and Mobile offer the same
thing.

## 2. Context & constraints

- `EnigmaAccentColor`, `EnigmaAccentHoverColor` and `EnigmaSelectionColor` exist but are three
  separate values per variant; overriding the first alone leaves a blue selection and a blue hover.
- Framework controls (`Button.accent`, used by `ContentDialog`'s primary button, `CheckBox`,
  `ToggleSwitch`, `Slider`, `ProgressBar`, `ListBox`…) follow FluentTheme's own
  `SystemAccentColor*` keys, which nothing in this library sets: they show the operating system's accent.
- `DockingHost`'s drop preview is a literal `#007ACC`, outside the palette.
- XAML cannot derive one colour from another, so the feature needs a C# type.
- `Application.Resources` wins over `Application.Styles`, which is how the `TextControl*` overrides
  already work.

## 3. Design

`AccentPalette : ResourceProvider`, namespace `Enigma.Avalonia.Desktop.Theming`, with one styled
property `Color? Accent`, merged **after** `Fluent.axaml`:

```xml
<ResourceInclude Source="avares://Enigma.Avalonia.Desktop/Themes/Fluent.axaml" />
<theming:AccentPalette Accent="#7A5AF8" />
```

- It answers for `EnigmaAccentColor`, `EnigmaAccentHoverColor`, `EnigmaSelectionColor` (per variant)
  and `SystemAccentColor` with its six `Dark1..3` / `Light1..3` shades (FluentTheme's own steps).
- The derivation is calibrated on the default accent: from `#3574F0` it gives the palette's own hover
  and selection, within a small tolerance. The Dark selection is darkened further when needed so that
  `EnigmaForegroundColor` text on it keeps WCAG AA contrast (4.5:1).
- `null` answers nothing, so the theme's own colours show. Setting the property at runtime re-colours
  the application in one step.
- Without an `AccentPalette`, nothing changes.
- The severity colours (info, success, warning, error) carry meaning and do not follow the accent.

## 4. PHASE01 — AccentPalette in Desktop

**Status:** DONE

1. `src/Enigma.Avalonia.Desktop/Theming/AccentPalette.cs`.
2. `DockingHost.axaml`: the drop preview paints `EnigmaAccentBrush` through opacity.
3. Tests: keys and values per variant, calibration, contrast for light accents, `null`, runtime change,
   a FluentTheme accent button and an Enigma editor both repainting, declaration from XAML.

**Acceptance**
- [x] One property re-colours this library's accent brushes and FluentTheme's accent brushes.
- [x] No literal accent colour is left in a control template.
- [x] Without an `AccentPalette`, every existing key keeps its value (existing tests unchanged).

## 5. PHASE02 — AccentPalette in Mobile

**Status:** DONE

1. Link the same source file into `Enigma.Avalonia.Mobile`, in namespace
   `Enigma.Avalonia.Mobile.Theming` (a conditional symbol, so an app that references both packages has
   no ambiguous type).
2. Tests in the mobile project; `CLAUDE.md` gotcha 11 updated (Mobile now holds one C# type).

**Acceptance**
- [x] Same type, same property, same derived values in both assemblies.
- [x] The mobile package still depends on Avalonia and Avalonia.Themes.Fluent only.

## 6. PHASE03 — Showcase picker & guides

**Status:** TODO

1. Showcase: an *Accent colour* card on the settings page (default plus a few colours), applied live.
2. `docs/guides/theming.md`: a section on the accent, the *Standard Avalonia controls* section updated;
   `docs/guides/mobile.md`, both READMEs: the feature and one snippet each.

**Acceptance**
- [ ] The picker re-colours the running showcase, checked on rendered frames.
- [ ] Every snippet added compiles against the public API.

## 7. Out of scope

A second accent per variant (overriding the keys by hand still works); computing a text colour for
accent-filled controls: FluentTheme paints white on them, and the guide says to pick an accent that
carries white text.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Form of the API | A resource provider usable in XAML and C# | One value, both variants, live updates, no static state | Documenting a dozen keys to override; a static `SetAccent` helper |
| Default appearance | Unchanged | A minor release should not re-colour existing applications, nor override an accent they set through `FluentTheme.Palettes` | Mapping `SystemAccentColor` to the Enigma blue by default |
| Sharing with Mobile | One linked source file, one namespace per assembly | Follows the palette's one-source rule | A copy; a third shared package |
| Light accents | Contrast floor on the Dark selection | Selected rows carry text; yellow or lime would make it unreadable | No guard |
