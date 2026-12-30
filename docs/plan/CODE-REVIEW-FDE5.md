# CODE-REVIEW-FDE5 — [Medium] The byte-array editors lack the safeguards of the other editors

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-fde5-byte-editors`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SOLID-05 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Bring them in line with `BaseEditor<T>`: commit only edited text, enable data validation on `Value`, and use the shared error state.

## 2. Context

Tabbing through a `HexadecimalEditor` replaces the bound array with a copy, so the view model sees a change nobody made and a form becomes "modified". Validation errors of the binding never show, because `Value` is registered without data validation. The message also changes on focus loss.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Editors/ByteArrayEditor.cs:18-20`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/ByteArrayEditor.cs:91-119`
- `src/Enigma.Avalonia.Desktop/Controls/Editors/ByteArrayEditor.cs:135-165`

**Rule** — review-standards `reference/solid.md` §Liskov substitution; docs/guides/editors.md *Notes*.

## 3. Acceptance criteria

- [x] Focus passing through leaves the same array instance bound.
- [x] A binding validation error shows in both editors.
- [x] One message for undecodable text.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
