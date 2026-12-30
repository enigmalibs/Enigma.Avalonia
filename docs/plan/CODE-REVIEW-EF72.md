# CODE-REVIEW-EF72 — [Medium] Disabled ribbon buttons and settings cards look enabled

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ef72-disabled-look`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** XAML-02 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Give the five templates the editors' disabled look, and disable the three command controls while their command cannot execute, as Avalonia's `Button` does.

## 2. Context

None of the five templates has a `:disabled` state, so the guide's advice to bind `IsEnabled` changes nothing on screen. Commands that cannot execute are ignored in silence too, and a toggle button flips although its command refuses to run.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Themes/Controls/Ribbon/RibbonButton.axaml:30-36`
- `src/Enigma.Avalonia.Desktop/Themes/Controls/Ribbon/RibbonToggleButton.axaml:30-46`
- `src/Enigma.Avalonia.Desktop/Themes/Controls/Ribbon/RibbonDropDownButton.axaml:74-80`
- `src/Enigma.Avalonia.Desktop/Themes/Controls/SettingsCard.axaml:62-70`
- `src/Enigma.Avalonia.Desktop/Themes/Controls/SettingsCardExpander.axaml:83`
- `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonButton.cs:72-76`
- `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonToggleButton.cs:102-107`
- `src/Enigma.Avalonia.Desktop/Controls/SettingsCard.cs:117-121`

**Rule** — avalonia; communitytoolkit-mvvm *Commands*; review-standards `reference/xaml.md` §Redundancy.

## 3. Acceptance criteria

- [x] A disabled control is visibly dimmed.
- [x] The three controls follow `CanExecute` and `CanExecuteChanged`.
- [x] A toggle whose command cannot run does not flip.
- [x] A card with `Content` is not disabled by a command it never runs.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
