# CODE-REVIEW-250B — [Low] The library's async policy differs from the house rules and is not written down

**Completed:** 2026-12-30
**Branch:** `review/code-review-250b-async-policy`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

The library's async methods take no `CancellationToken` and never use `ConfigureAwait(false)`. Both are right
here and look like omissions, so the next contributor would have "fixed" them. The solution rules now say why.

## Files touched

- Modified: `CLAUDE.md`

## Decisions taken at build time

None beyond the plan.

## Deviations & follow-ups

None.

## Documentation sweep

No document describes the changed behaviour.

## Build/test evidence

- Full solution build and the whole suite: TOTAL 556 tests, bad=0, 4s (run baseline: see `FEATURE-782D-PHASE01`).
- Documentation only. A search confirms that neither appears in the library's code.
- Fix cycles used: 0 of 3.
