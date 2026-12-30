# CODE-REVIEW-FDE5 — [Medium] The byte-array editors lack the safeguards of the other editors

**Completed:** 2026-12-30
**Branch:** `review/code-review-fde5-byte-editors`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Tabbing through a binary editor replaced the bound array with a copy, which a view model sees as a change.
The two editors now commit edited text only, show binding validation errors, and use one message.

## Files touched

- Modified: `docs/guides/editors.md`, `src/Enigma.Avalonia.Desktop/Controls/Editors/ByteArrayEditor.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ByteArrayEditorTests.cs`

## Decisions taken at build time

- **Leaving an edited editor rewrites the text only.** The value has followed the text key by key, so it is
  not assigned again: equal bytes in a new array would be one more change.
- **An untouched empty array stays an empty array.** It used to become `null` on the first focus loss.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/editors.md`: two notes that described the defects are gone, one says the array is kept.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 481 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: ten cases over both editors, with a view model that validates its payload.
- The cycle was a nested test view model the toolkit's generator could not reach.
- Fix cycles used: 1 of 3.
