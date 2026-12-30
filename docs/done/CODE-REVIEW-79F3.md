# CODE-REVIEW-79F3 — [Low] The password demo prints the password

**Completed:** 2026-12-30
**Branch:** `review/code-review-79f3-password-echo`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

The password demo wrote the typed text in clear on the page, in a sample people copy. It now says how many
characters were entered.

## Files touched

- Modified: `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs`

## Decisions taken at build time

None beyond the plan.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 556 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- The dialog's result line is the only place that read the text. No other showcase page shows a masked field.
- Fix cycles used: 0 of 3.
