# CODE-REVIEW-6EB3 — [High] `DecimalEditor` turns a comma decimal into another number

**Completed:** 2026-12-30
**Branch:** `review/code-review-6eb3-decimal-comma`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

`DecimalEditor` read `1,5` as 15 and `3,14` as 314, because .NET drops a group separator wherever it is.
A comma now has to group three digits, and a first group of zero (`0,500`) is refused too. Text such as
`1,999.99` still parses.

## Files touched

- Modified: `docs/guides/editors.md`, `src/Enigma.Avalonia.Desktop/Controls/Editors/BaseEditorOfT.cs`, `src/Enigma.Avalonia.Desktop/Controls/Editors/DecimalEditor.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/EditorRoundTripTests.cs`
- Created: `src/Enigma.Avalonia.Desktop/Controls/Editors/InvariantNumber.cs`

## Decisions taken at build time

- **The editor remembers whether it wrote the separators itself.** A strict rule alone would refuse
  `1,23.50`, which is what deleting one digit from `1,234.50` leaves. `BaseEditor<T>` follows each edit, and
  the rule applies only once somebody types or pastes a comma.
- **Replacing the whole text counts as typing**: `1`, `1,`, `1,5` over a formatted value is refused.
- **A zero-padded format** (`0,000`) writes a leading zero group, so it is accepted back for that format only.
- The rule lives in `InvariantNumber`, internal and generic, ready for the other eight editors.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/editors.md`: the comma rule and the editor's own separators. The table also still named the
  Enigma.Core decoders that `FEATURE-782D-PHASE02` removed; it now names `System.Convert`.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 426 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: 18 cases over valid groups, refused commas, edits around rendered separators and a padded format.
- Fix cycles used: 0 of 3.
