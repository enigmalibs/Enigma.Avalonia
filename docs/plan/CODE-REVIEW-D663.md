# CODE-REVIEW-D663 — [High] Numeric editors refuse the text their own `FormatString` produced

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-d663-own-format`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SOLID-02 in `docs/review/2026-12-30-solution.md`

## 1. Objective

When the editor's own `FormatString` writes group separators, accept well-formed ones back; keep refusing commas otherwise.

## 2. Context

With `FormatString="N2"` a `DoubleEditor` shows `1,234.50`; adding one digit makes the whole field invalid, because the parser refuses the comma the editor has just written. The user has to find and delete a separator they never typed. The guide itself shows `DoubleEditor` with `N2`.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Editors/DoubleEditor.cs:20`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/SingleEditor.cs:20`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/IntEditor.cs:19`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/LongEditor.cs:19`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/ShortEditor.cs:19`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/UIntEditor.cs:19`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/ULongEditor.cs:19`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/UShortEditor.cs:19`

**Rule** — review-standards `reference/solid.md` §Liskov substitution; docs/guides/editors.md *Driving an editor from code*.

## 3. Acceptance criteria

- [ ] An editor formatted with `N0`/`N2`/`#,##0` parses its own text after an edit.
- [ ] Without such a format a comma is still refused.
- [ ] Malformed grouping is always refused.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| When to accept group separators | Only when the format writes them (`N…`, or a custom format holding a comma) | A comma typed in an unformatted field may be a decimal separator | Accepting them everywhere: `1,500` meant as 1.5 would be stored as 1500 without a warning |
