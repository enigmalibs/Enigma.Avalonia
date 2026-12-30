# CODE-REVIEW-BF3A — [Low] Nine numeric editors carry the same `FormatValue`

**Completed:** 2026-12-30
**Branch:** `review/code-review-bf3a-format-value`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Nine editors carried the same `FormatValue`, and an application's own editor had to write it once more. The base
class now does it for every type that takes a format string, so a custom editor needs only a parser.

## Files touched

- Modified: `docs/guides/editors.md`, `src/Enigma.Avalonia.Desktop/Controls/Editors/BaseEditorOfT.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/DecimalEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/DoubleEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/IntEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/LongEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/ShortEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/SingleEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/UIntEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/ULongEditor.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/UShortEditor.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs`

## Decisions taken at build time

- **`FormatValue` is virtual instead of abstract**: overrides an application already has keep working.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/editors.md`: the custom editor example is shorter by that method.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 554 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- The existing tests of default and formatted text pass unchanged for all nine editors. Added: the guide's
  custom editor, and one with its own formatting.
- Fix cycles used: 0 of 3.
