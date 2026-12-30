# CODE-REVIEW-A501 — [Medium] `NavigationView` ignores entries that arrive after its template

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-a501-late-entries`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** XAML-04 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Mark an entry when its container is prepared, and synchronise the selection again when `Items` or `FooterItems` change.

## 2. Context

Entries bound or added once the rail is shown get no orientation class, so a horizontal rail lays them out wrongly, and a selection set before `Items` is never highlighted. An application that builds its rail after sign-in shows it without a selected page.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Controls/Navigation/NavigationView.cs:153-161`
- `src/Enigma.Avalonia.Desktop/Controls/Navigation/NavigationView.cs:218-244`
- `src/Enigma.Avalonia.Desktop/Controls/Navigation/NavigationView.cs:249-285`

**Rule** — avalonia; review-standards `reference/xaml.md` §Code-behind.

## 3. Acceptance criteria

- [ ] Entries added later carry the orientation class.
- [ ] A selection set before the entries is highlighted once they arrive.
- [ ] No subscription to the entries' collection outlives the view.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
