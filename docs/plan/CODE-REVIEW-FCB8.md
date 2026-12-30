# CODE-REVIEW-FCB8 — [Medium] `CollectionViewSource` depends on the order its members are set

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-fcb8-source-order`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SOLID-03 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Observe each description once, in the constructor's collection handler; make a cleared list report its items; apply the filter whenever a handler is added or removed.

## 2. Context

A `Filter` handler attached after `Source` is ignored in silence. A description added before `Source` is observed twice, so each edit refreshes the view twice, and it keeps refreshing the view after its removal; a cleared one does too. XAML attribute order therefore changes behaviour.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Data/CollectionViewSource.cs:47`
- `src/Enigma.Avalonia.Desktop/Data/CollectionViewSource.cs:68-110`
- `src/Enigma.Avalonia.Desktop/Data/CollectionViewSource.cs:112-144`
- `src/Enigma.Avalonia.Desktop/Data/CollectionViewSource.cs:148-170`

**Rule** — review-standards `reference/solid.md` §Single responsibility; docs/guides/data-collectionview.md *Notes*.

## 3. Acceptance criteria

- [x] One edit gives one refresh, whatever the order.
- [x] Removed and cleared descriptions no longer refresh the view.
- [x] A filter attached after `Source` applies at once.
- [x] Guide and showcase drop the ordering rules.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
