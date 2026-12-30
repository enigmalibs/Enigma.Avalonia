# CODE-REVIEW-BF3A — [Low] Nine numeric editors carry the same `FormatValue`

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-bf3a-format-value`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SOLID-07 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Give `BaseEditor<T>` a default implementation based on `IFormattable`, still overridable, and delete the copies.

## 2. Context

The same lines are copied nine times; a tenth editor has to copy them again.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Editors/DecimalEditor.cs:29`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/DoubleEditor.cs:29`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/SingleEditor.cs:29`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/IntEditor.cs:28`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/LongEditor.cs:28`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/ShortEditor.cs:28`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/UIntEditor.cs:28`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/ULongEditor.cs:28`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/UShortEditor.cs:28`

**Rule** — dotnet-di-design (one parameterised implementation over copies).

## 3. Acceptance criteria

- [x] One implementation.
- [x] Formatting unchanged for all nine editors.
- [x] Existing overrides compile unchanged.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
