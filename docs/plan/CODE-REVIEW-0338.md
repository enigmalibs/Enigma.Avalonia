# CODE-REVIEW-0338 — [Medium] The showcase's demos leave the shared hosts altered

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-0338-demo-hosts`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** EXC-02 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Put the sizes back when the dialog has closed, and hide the overlay in `finally`.

## 2. Context

After the wide or the tall dialog, every later dialog keeps its limits, since the service does not reset sizes. Both overlay demos call `HideAsync` outside a `finally`: one exception and the window stays blocked. The guides forbid both, and people copy the showcase.

**Locations** (at `21a87b8`)
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs:277`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs:301`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs:410`
- `samples/Enigma.Avalonia.Desktop.Showcase/ViewModels/ServicesTestingPageViewModel.cs:463`

**Rule** — review-standards `reference/exceptions.md` §Disposal and `finally`; docs/guides/dialogs-overlay-infobar.md *Notes*.

## 3. Acceptance criteria

- [ ] The next dialog has the default limits.
- [ ] The overlay is hidden whatever the task does.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
