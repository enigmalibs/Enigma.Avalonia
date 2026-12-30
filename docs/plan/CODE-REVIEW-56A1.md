# CODE-REVIEW-56A1 — [Medium] `DoubleEditor` and `SingleEditor` accept NaN and infinity as input

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-56a1-non-finite`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SEC-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Refuse typed text that does not give a finite number. A value set from code is still displayed.

## 2. Context

`NaN`, `Infinity` and an overflowing `1e999` are stored as valid values. They pass every range check written with `<` and `>`, spread through calculations, and fail far from the field where they were typed.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Editors/DoubleEditor.cs:20`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/SingleEditor.cs:20`

**Rule** — review-standards `reference/security.md` §Deserialisation and parsing.

## 3. Acceptance criteria

- [x] `NaN`, `Infinity`, `-Infinity` and `1e999` are invalid text in both editors.
- [x] A non-finite `Value` set by the application still shows.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
