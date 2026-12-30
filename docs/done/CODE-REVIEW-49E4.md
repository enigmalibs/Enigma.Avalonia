# CODE-REVIEW-49E4 — [Medium] The info bar tests wait on the real clock

**Completed:** 2026-12-30
**Branch:** `review/code-review-49e4-infobar-clock`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

Six fixed waits made the info bar tests slow and dependent on a quick machine. The info bar now starts its
countdown through an internal hook, and the tests put a clock there that stands still until they advance it.
They check the exact moment a bar closes, which waiting could not.

## Files touched

- Modified: `src/Enigma.Avalonia.Desktop/Controls/InfoBar/InfoBar.cs`, `src/Enigma.Avalonia.Desktop/Enigma.Avalonia.Desktop.csproj`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarDisplayDurationTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Services/InfoBarServiceTests.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/ManualClock.cs`

## Decisions taken at build time

- **`InternalsVisibleTo` for the test project**, in the library's csproj: the public API does not change. The
  hook's comment says it is only for tests.
- **One test keeps the real timer**, with a duration of 50 ms.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 543 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- No `Task.Delay` is left in the two files; the only one in the tests is the time limit of `TaskAssert`.
- With the cancellation of the countdown removed from the info bar on purpose, the tests fail.
- Fix cycles used: 0 of 3.
