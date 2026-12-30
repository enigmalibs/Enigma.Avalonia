# CODE-REVIEW-49E4 — [Medium] The info bar tests wait on the real clock

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-49e4-infobar-clock`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** TEST-02 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Start the countdown through an internal seam that tests replace with a clock they advance themselves.

## 2. Context

Six fixed waits cost about three seconds per run and depend on a quick machine: a pause longer than the 400 ms margin fails the restart test although the code is right.

**Locations** (at `21a87b8`)
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarDisplayDurationTests.cs:41`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarDisplayDurationTests.cs:93`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarDisplayDurationTests.cs:118`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarDisplayDurationTests.cs:138`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/InfoBarDisplayDurationTests.cs:142`
- `tests/Enigma.Avalonia.Desktop.UnitTests/Services/InfoBarServiceTests.cs:215`
- `src/Enigma.Avalonia.Desktop/Controls/InfoBar/InfoBar.cs:175-189`

**Rule** — review-standards `reference/tests.md` §Isolation and determinism.

## 3. Acceptance criteria

- [ ] No fixed wait is left in these two files.
- [ ] One test still proves that the real timer closes the bar.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How to inject the clock | An internal hook, visible to the test project | Nothing changes in the public API | `TimeProvider`: its timers fire off the UI thread and would need marshalling |
