# CODE-REVIEW-0273 — [Medium] Rows with equal sort keys change order when the view refreshes

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-0273-stable-sort`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** SOLID-04 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Sort with the stable LINQ ordering, keeping the source order between equal keys.

## 2. Context

`List<T>.Sort` is not stable. Sorting forty rows on a key with two values already shuffles each half, so adding one row makes unrelated rows jump on screen.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Data/CollectionView.cs:126-146`

**Rule** — review-standards `reference/solid.md` §Liskov substitution; docs/guides/data-collectionview.md *Notes*.

## 3. Acceptance criteria

- [ ] Equal keys keep the source order, ascending and descending.
- [ ] The guide no longer warns about it.
- [ ] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
