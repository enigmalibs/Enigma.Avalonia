# CODE-REVIEW-96F7 — [High] A `CollectionView` keeps every discarded page alive

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-96f7-view-leak`
**Run:** feature/2026-12-30-accent-net10-release
**Finding:** PERF-01 in `docs/review/2026-12-30-solution.md`

## 1. Objective

Subscribe through Avalonia's weak event, so that the source does not keep the view.

## 2. Context

The view subscribes to its source with a strong handler that is only removed when `Source` changes. With the house pattern, transient page and singleton view model, every visit adds a view that the collection never lets go, together with the page whose `Filter` handler it calls; each one then filters and sorts again on every change. A probe dropped five pages: five views and five pages survived collection.

**Locations** (at `21a87b8`)
- `src/Enigma.Avalonia.Desktop/Data/CollectionView.cs:42-48`

**Rule** — review-standards `reference/performance.md` §Startup and UI; enigma-avalonia-desktop `reference/data-collectionview.md`.

## 3. Acceptance criteria

- [x] Dropped views and their pages are collected while the source lives.
- [x] A live view still follows its source.
- [x] The guide says to keep a reference to a hand-built view.
- [x] Zero warnings, whole suite green; guides in step with the change.

## Decisions taken autonomously

The recommended fix of the report, as written; choices made while building are in the completion doc.
