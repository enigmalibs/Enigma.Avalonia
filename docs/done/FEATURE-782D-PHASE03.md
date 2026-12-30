# FEATURE-782D-PHASE03 — NuGet package refresh

**Completed:** 2026-12-30
**Branch:** `feature/feature-782d-phase03-nuget-refresh`
**Run:** feature/2026-12-30-accent-net10-release

## Summary

| Package | From | To | Reaches consumers |
|---|---|---|---|
| `Enigma.Icons.Avalonia` | 1.0.0 | 1.1.1 | no (showcase) |
| `LiveChartsCore.SkiaSharpView.Avalonia` | 2.1.0-dev-365 | 2.2.0 | no (showcase) |
| `Microsoft.Extensions.Hosting` | 10.0.14 | 10.0.16 | no (showcase) |

Held: the Avalonia set at 12.1.4 (12.2.2 is out), `xunit.v3` at 3.2.2 (4.0.4 is out),
`Microsoft.Extensions.Hosting` on 10.x (11.0.1 is out). `CommunityToolkit.Mvvm` 8.4.2 and
`AvaloniaUI.DiagnosticsSupport` 2.2.3 are the latest. `Directory.Packages.props` says why each is held.

No Enigma.Icons package is a dependency of either library; only the showcase uses them.

## Files touched

- **Modified** `Directory.Packages.props`, `docs/roadmap.md`, `docs/plan/FEATURE-782D.md`
- **Created** this file

## Deviations & follow-ups

- Moving the tests to xunit 4.x waits for an `Avalonia.Headless.XUnit` that accepts it.

## Documentation sweep

No document names a showcase package version. Nothing stale.

## Build/test evidence

- Build 0 warnings, 0 errors; 353 passed, 0 failed, 0 skipped. Baseline: see `FEATURE-782D-PHASE01`.
- The same tree with the Avalonia set at **12.2.2**, in a throwaway copy: 0 warnings, 353 passed.
- `dotnet list package --vulnerable --include-transitive`: none reported.
- Showcase rendered off-screen (headless, Skia): Home, Charts, Settings and Base Controls draw, and the
  charts follow both theme variants with LiveCharts 2.2.0.
- Fix cycles used: 0 of 3.
