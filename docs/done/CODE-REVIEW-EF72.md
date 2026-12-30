# CODE-REVIEW-EF72 — [Medium] Disabled ribbon buttons and settings cards look enabled

**Completed:** 2026-12-30
**Branch:** `review/code-review-ef72-disabled-look`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A disabled ribbon button or settings card looked like an enabled one, and a command that could not run was
ignored in silence. The three controls that run a command now follow it the way Avalonia's `Button` does.

## Files touched

- Modified: `docs/guides/ribbon.md`, `docs/guides/settings-cards.md`, `src/Enigma.Avalonia.Desktop/Controls/CommandWatcher.cs`, `src/Enigma.Avalonia.Desktop/Controls/ContentDialog/ContentDialog.cs`, `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonButton.cs`, `src/Enigma.Avalonia.Desktop/Controls/Ribbon/RibbonToggleButton.cs`, `src/Enigma.Avalonia.Desktop/Controls/SettingsCard.cs`, `src/Enigma.Avalonia.Desktop/Themes/Controls/Ribbon/RibbonButton.axaml`, `src/Enigma.Avalonia.Desktop/Themes/Controls/Ribbon/RibbonDropDownButton.axaml`, `src/Enigma.Avalonia.Desktop/Themes/Controls/Ribbon/RibbonToggleButton.axaml`, `src/Enigma.Avalonia.Desktop/Themes/Controls/SettingsCard.axaml`, `src/Enigma.Avalonia.Desktop/Themes/Controls/SettingsCardExpander.axaml`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/ContentDialogCommandTests.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/CommandStateTests.cs`, `tests/Enigma.Avalonia.Desktop.UnitTests/Controls/CountingCommand.cs`

## Decisions taken at build time

- **`IsEnabledCore`, not `IsEnabled`.** The command's say is combined with the application's own value, which
  is never overwritten.
- **A card's own icon, texts and chevron are dimmed, not the card.** Its content has a disabled look already
  and would fade twice.
- **The command is watched on screen only**, through the `CommandWatcher` the dialog uses.
- **A toggle asks its command before it flips, and again after**: the flip may change the answer.
- **The press ends when the control is disabled.** A command that disables itself left it looking pressed.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/ribbon.md`, `docs/guides/settings-cards.md`: both notes on the missing disabled state replaced.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 504 tests, bad=0, 5s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: 23 cases over the five controls. `CountingCommand` is now shared by two test classes.
- Rendered enabled and disabled side by side, in dark and light.
- Fix cycles used: 0 of 3.
