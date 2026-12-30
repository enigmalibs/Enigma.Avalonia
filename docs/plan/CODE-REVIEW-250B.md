# CODE-REVIEW-250B — [Low] The library's async policy differs from the house rules and is not written down

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-250b-async-policy`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** ASYNC-05 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Write the policy and its reasons in CLAUDE.md.

## 2. Context

No service takes a `CancellationToken` and nothing uses `ConfigureAwait(false)`. Both choices are right here, since a surface is cancelled by hiding it, Avalonia's pickers take no token, and every continuation touches controls. But the next contributor will "fix" them.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Services/IContentDialogService.cs:27-41`
- `src/Enigma.Avalonia.Desktop/Services/IOverlayService.cs:26-32`
- `src/Enigma.Avalonia.Desktop/Services/IInfoBarService.cs:26-32`
- `src/Enigma.Avalonia.Desktop/Services/IFileDialogService.cs:30-37`
- `src/Enigma.Avalonia.Desktop/Services/IFolderDialogService.cs:30`
- `src/Enigma.Avalonia.Desktop/Services/INavigationService.cs:24`
- `src/Enigma.Avalonia.Desktop/Services/INavigationViewModel.cs:20-26`

**Rule** — dotnet-async (an established policy is kept, and flagged).

## 3. Acceptance criteria

- [x] CLAUDE.md states both choices and why.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Add tokens instead | No | Adding a parameter to a public interface breaks every implementer and mock, for a token nothing underneath can honour | Overloads through extension methods: they could only pretend to cancel |
