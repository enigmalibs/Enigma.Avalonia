# CODE-REVIEW-0338 — [Medium] The showcase's demos leave the shared hosts altered

**Completed:** 2026-12-30
**Branch:** `review/code-review-0338-demo-hosts`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

After the wide or the tall dialog, every later dialog of the showcase kept its limit, and an overlay demo whose
task failed would have left the window blocked. The guides advise against both, and people copy the showcase.

## Files touched

- Modified: `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs`

## Decisions taken at build time

- **One helper for each pattern**: `ShowSizedDialogAsync` puts the previous limit back, and
  `RunBehindOverlayAsync` hides the overlay in a `finally`.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 522 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- In the showcase, run off screen: the wide and the tall dialog were opened one right after the other, and each
  had only its own limit; afterwards the host had 600 by unlimited again. A task that failed behind the overlay
  hid it and released the page.
- Fix cycles used: 0 of 3.
