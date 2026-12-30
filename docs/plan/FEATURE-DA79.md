# FEATURE-DA79 — Full solution review

**Status:** DONE
**Type:** FEATURE
**Branch:** `feature/feature-da79-solution-review`
**Run:** feature/2026-12-30-accent-net10-release
**Depends on:** every item above it in this run

## 1. Objective

Run the house `/review` over the whole solution once the features are in, then plan one roadmap item
per finding, with the severity in its title, so that this same run fixes them all before the release.

## 2. Steps

1. Follow `review.md` (the command cannot be invoked by an agent, so its process is applied by hand):
   rulebook, Release baseline, ten dimensions, inline.
2. Write `docs/review/<date>-solution.md` and its HTML rendering.
3. Add one `CODE-REVIEW-HHHH` item per finding, highest severity first, title `[Severity] …`, each
   with its plan file and this run's marker.
4. Add the release item last, so that it is built after every fix.

## 3. Acceptance criteria

- [ ] The report covers every dimension, saying so when one is empty.
- [ ] Every finding has a roadmap item with its severity in the title.
- [ ] The 1.4.0 release item is planned as the run's last row.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item per finding, or one item with phases (house default) | One item per finding | The draft asks for it explicitly | A single multi-phase item |
| When the release is planned | With the findings | Row order is build order; planned now, it would be built before the fixes | Planning it first |
