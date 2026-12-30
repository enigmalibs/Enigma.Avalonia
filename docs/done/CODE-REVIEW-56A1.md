# CODE-REVIEW-56A1 — [Medium] `DoubleEditor` and `SingleEditor` accept NaN and infinity as input

**Completed:** 2026-12-30
**Branch:** `review/code-review-56a1-non-finite`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`DoubleEditor` and `SingleEditor` stored `NaN`, `Infinity` and `1e999` as valid values. These pass range checks
written with `<` and `>` and fail much later, far from the field. They are now invalid text like any other.

## Files touched

- Modified: `docs/guides/editors.md`, `src/Enigma.Avalonia.Desktop/Controls/Editors/DoubleEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/InvariantNumber.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/SingleEditor.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs`

## Decisions taken at build time

- **One condition in the shared parser**, `InvariantNumber`, so every numeric editor follows the same rule.
- **`1e39` is refused by `SingleEditor` only**: the limit is the one of the editor's own type.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/editors.md`: the rule, next to the one about commas.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 552 tests, bad=0, 3s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: 9 cases on refused text, on the limit of each type and on values set from code.
- Fix cycles used: 0 of 3.
