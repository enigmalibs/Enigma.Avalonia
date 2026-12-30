# CODE-REVIEW-F313 — [Low] Registering a null host is accepted and reported later, wrongly

**Completed:** 2026-12-30
**Branch:** `review/code-review-f313-null-host`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

A null host passed start-up, and the first dialog then failed with "has not been registered". The registration
now fails itself, and names the argument.

## Files touched

- Modified: `docs/guides/dialogs-overlay-infobar.md`, `docs/guides/file-folder-dialogs.md`, `src/Enigma.Avalonia.Desktop/Services/ContentDialogService.cs`, `src/Enigma.Avalonia.Desktop/Services/FileDialogService.cs`, `src/Enigma.Avalonia.Desktop/Services/FolderDialogService.cs`, `src/Enigma.Avalonia.Desktop/Services/IContentDialogService.cs`, `src/Enigma.Avalonia.Desktop/Services/IFileDialogService.cs`, `src/Enigma.Avalonia.Desktop/Services/IFolderDialogService.cs`, `src/Enigma.Avalonia.Desktop/Services/IInfoBarService.cs`, `src/Enigma.Avalonia.Desktop/Services/IOverlayService.cs`, `src/Enigma.Avalonia.Desktop/Services/InfoBarService.cs`, `src/Enigma.Avalonia.Desktop/Services/OverlayService.cs`
- Created: `tests/Enigma.Avalonia.Desktop.UnitTests/Services/HostRegistrationTests.cs`

## Decisions taken at build time

None beyond the plan.

## Deviations & follow-ups

None.

## Documentation sweep

- `docs/guides/dialogs-overlay-infobar.md` and `docs/guides/file-folder-dialogs.md` say so.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 556 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Added: two tests, on the five methods and on the previous host staying in place.
- Fix cycles used: 0 of 3.
