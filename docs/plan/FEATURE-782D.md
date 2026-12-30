# FEATURE-782D — .NET 10 only, fewer dependencies

**Status:** IN PROGRESS
**Type:** FEATURE
**Branches:** `feature/feature-782d-phase01-drop-net8`, `feature/feature-782d-phase02-drop-enigma-core`, `feature/feature-782d-phase03-nuget-refresh`
**Run:** feature/2026-12-30-accent-net10-release

## 1. Objective

Target .NET 10 alone in every library, stop bringing `Enigma.Core` (and through it
`BouncyCastle.Cryptography`, ~4.7 MB) to consumers, and refresh the NuGet packages that are worth
refreshing.

## 2. Context & constraints

- Desktop targets `net8.0;net10.0`; Mobile, the showcase and the tests already target `net10.0`.
  .NET 8 has been out of support since 2026-11-10.
- `Enigma.Core` backs two controls only, `Base64Editor` and `HexadecimalEditor`. Its
  `Base64Service` and `HexService` are thin wrappers over BouncyCastle's encoders, so copying them
  verbatim would keep the third-party dependency the draft wants gone.
- A package dependency's version is the **minimum** a consumer needs, so raising it is a
  compatibility decision, not housekeeping.
- `Avalonia.Headless.XUnit` requires `xunit.v3.extensibility.core [3.2.2, 4.0.0)`, in 12.2.2 too.

## 3. PHASE01 — Drop the net8.0 target

**Status:** DONE

1. Desktop: `<TargetFrameworks>net8.0;net10.0</TargetFrameworks>` → `<TargetFramework>net10.0</TargetFramework>`, comment updated.
2. Comments and documents that state the old pair: test csproj, `CLAUDE.md`, root `README.md`
   *Targets* line, `docs/RELEASE.md`.

**Acceptance**
- [x] No `net8.0` target left in any csproj; the build output holds `net10.0` only.
- [x] Documents that describe the present state name .NET 10 alone (history is left as written).

## 4. PHASE02 — Replace Enigma.Core in the editors

**Status:** TODO

1. `Base64Editor` and `HexadecimalEditor` encode and decode with the .NET base library, keeping what
   `Enigma.Core` did: lowercase hexadecimal output, either case accepted, embedded whitespace
   accepted, padded Base64.
2. Remove the `PackageReference` and the `PackageVersion`.
3. Compare old and new behaviour on valid, invalid and random input (throwaway harness, outside the
   repository) and keep the interesting cases as unit tests.
4. `README.md`, `SECURITY.md`, `docs/guides/editors.md`, `docs/RELEASE.md` no longer mention it.

**Acceptance**
- [ ] `Enigma.Core` and `BouncyCastle` are absent from the restore graph of Desktop.
- [ ] Every text the old encoders accepted decodes to the same bytes; any difference is recorded.
- [ ] Tests cover whitespace, case, odd digit counts, invalid characters and bad padding.

## 5. PHASE03 — NuGet package refresh

**Status:** TODO

| Package | From | To |
|---|---|---|
| `Enigma.Icons.Avalonia` (showcase) | 1.0.0 | 1.1.1 |
| `LiveChartsCore.SkiaSharpView.Avalonia` (showcase) | 2.1.0-dev-365 | 2.2.0 |
| `Microsoft.Extensions.Hosting` (showcase) | 10.0.14 | 10.0.16 |
| Avalonia set | 12.1.4 | held; the suite is also run against 12.2.2 |
| `CommunityToolkit.Mvvm`, `AvaloniaUI.DiagnosticsSupport` | latest | unchanged |
| `xunit.v3` | 3.2.2 | held: Avalonia's headless package excludes 4.x |

**Acceptance**
- [ ] The three showcase bumps build with 0 warnings and the showcase starts.
- [ ] The suite passes on the held 12.1.4 and, in a throwaway copy, on 12.2.2.
- [ ] `Directory.Packages.props` says why each held package is held.

## 6. Out of scope

Moving the test suite to xunit 4.x; removing `CommunityToolkit.Mvvm`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Copy Enigma.Core's code or reimplement it | Reimplement on `System.Convert` | The original wraps BouncyCastle; the draft's goal is fewer third-party libraries | A verbatim copy, which keeps BouncyCastle |
| Avalonia version | Keep 12.1.4 | It is the consumer's minimum: an app on 12.2.2 is unaffected, an app on an older 12.1.x would fail with NU1605. No known vulnerability | 12.2.2, which forces every consumer to move |
| `Microsoft.Extensions.Hosting` | 10.0.16 | Matches the .NET the showcase targets; 11 is not an LTS release | 11.0.1 |
| LiveCharts | 2.2.0 | A stable release replaces a prerelease pin | Staying on the prerelease |
