# CODE-REVIEW-D663 — [High] Numeric editors refuse the text their own `FormatString` produced

**Completed:** 2026-12-30
**Branch:** `review/code-review-d663-own-format`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

With `FormatString="N2"`, `DoubleEditor` wrote `1,234.50` and then refused it after the smallest edit. All nine
numeric editors now parse through `InvariantNumber`, which accepts what the editor's own format writes.

## Files touched

- Modified: `docs/guides/editors.md`, `src/Enigma.Avalonia.Desktop/Controls/Editors/DoubleEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/IntEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/InvariantNumber.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/LongEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/ShortEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/SingleEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/UIntEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/ULongEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/UShortEditor.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs`

## Decisions taken at build time

- **What a format writes is found by formatting a sample number**, not by reading the format string: it
  covers `N`, `N0`, `#,##0` and any other custom format with the same two lines.
- **Integer editors accept a decimal point only if their format writes one** (`N`, `F2`), and only zeros after
  it. Without that, `N` on an `IntEditor` still could not read `1,234.00`.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/editors.md`: the three comma rules, for all numeric editors.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 435 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: every numeric editor against its own format, both edited and pasted; commas and decimals the format
  does not write are refused.
- Fix cycles used: 0 of 3.
