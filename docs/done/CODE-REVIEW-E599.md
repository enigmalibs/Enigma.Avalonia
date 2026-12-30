# CODE-REVIEW-E599 — [Medium] Choosing a ribbon menu item leaves the menu open

**Completed:** 2026-12-30
**Branch:** `review/code-review-e599-menu-close`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A ribbon menu stayed open over the content after a choice, unlike any other menu. It now closes itself.

## Files touched

- Modified: `docs/guides/ribbon.md`, `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonDropDownButton.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/RibbonDropDownTests.cs`

## Decisions taken at build time

- **The closing is posted.** Avalonia raises `Click` before it runs the command, and closing the popup first
  would take the item, and its command, off the screen.
- **A press inside the open menu no longer reaches the button.** It bubbled up from the popup, so clicking a
  disabled item toggled the menu shut. The new test for that case failed first.

## Deviations & follow-ups

- The showcase needed no change: it never had the workaround, and its two menus simply close now.

## Documentation sweep

- `docs/guides/ribbon.md`: the sample loses its extra property, the note says what happens.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 507 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: three tests that click real items in the popup: an item, a command that closes the menu itself, a
  disabled item.
- Fix cycles used: 1 of 3.
