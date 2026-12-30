# CODE-REVIEW-6EB3 — [High] `DecimalEditor` turns a comma decimal into another number

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-6eb3-decimal-comma`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SOLID-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Accept a comma only where it groups three digits, as in `1,999.99`; report every other comma as invalid text.

## 2. Context

Typing `1,5` stores `15`, and `3,14` stores `314`, without an error: `NumberStyles.Number` drops commas wherever they are. In a locale that writes decimals with a comma, a price is silently ten or a hundred times too large. Every other numeric editor refuses the same text.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Editors/DecimalEditor.cs:20`

**Rule** — review-standards `reference/solid.md` §Liskov substitution (the editor breaks the contract its siblings keep); `reference/security.md` §Deserialisation and parsing.

## 3. Acceptance criteria

- [x] `1,5`, `3,14`, `1,2,3` and `12,34.5` are invalid and leave `Value` alone.
- [x] `1,999.99` and `-1,234,567` still parse.
- [x] The editors guide states the rule.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| What to do with `1,500` | Read it as 1500 | It is well-formed invariant grouping, and it is what `FormatString="N2"` itself writes | Refusing every comma: the editor could no longer read its own text |
