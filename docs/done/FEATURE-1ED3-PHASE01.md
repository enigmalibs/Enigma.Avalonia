# FEATURE-1ED3-PHASE01 — Taller title bar

**Completed:** 2027-01-01
**Run:** feature/2027-01-01-shell-frame-polish

## Summary

The title bar of a `ShellWindow` is 44 high by default, up from 40: a control of the usual 32 has 6 px
above and below it (5.5 under the separator), where it had 4. `TitleBarHeight` still sets any other
height. The window buttons, their glyphs and the title's font are unchanged.

## Files touched

- **Created** this file
- **Modified** `src/Enigma.Avalonia.Desktop/Controls/Shell/ShellWindow.cs`,
  `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ShellWindowTests.cs`, `ShellWindowRegionTests.cs`,
  `docs/guides/shell.md`, `docs/roadmap.md`, `docs/plan/FEATURE-1ED3.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The tests that place regions below a 40 px title bar | Their one constant, and one literal, follow the default | They describe the layout below the title bar, whatever its height; 13 of them failed on the new default |

## Deviations & follow-ups

- None from the plan.
- The next release notes have to say that the title bar is 4 px higher: an application that laid
  something out against 40 will see it. `RELEASENOTES.md` describes 1.5.0 and was left alone.
- The header of the right panel stays 40 high. It is not in the title bar, and was not asked for.

## Documentation sweep

`docs/guides/shell.md`: the default in the property table (an acceptance criterion). Nothing else
mentions the height: `README.md`, `CLAUDE.md` and the other guides were searched.

## Build/test evidence

- **Baseline of the run**, on the run branch before this dev: `dotnet build Enigma.Avalonia.slnx` 0
  warnings, 0 errors; `dotnet test --solution Enigma.Avalonia.slnx` 714 passed, 0 failed, 0 skipped.
- After this dev: `dotnet build Enigma.Avalonia.slnx --no-incremental` 0 warnings, 0 errors;
  `dotnet test --solution Enigma.Avalonia.slnx` 715 passed, 0 failed, 0 skipped.
- Test added: `ShellWindowTests.TheTitleBar_Is44High_WhenTheApplicationSetsNothing`.
  `TheTitleBar_HasTheHeightTheApplicationSets` still covers a height the application sets.
- Fix cycles used: 1 of 3 (the layout tests' expected title bar height).
- Not run on a real window: the change is one default, covered by layout on the headless platform.
