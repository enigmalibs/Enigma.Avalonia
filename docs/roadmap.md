# Enigma.Avalonia — Roadmap

Single persistent registry of every tracked work item in this solution. Summary only — full details
live in the linked plan files (`docs/plan/<ID>.md`); completion records in `docs/done/<ID>.md`.

Status vocabulary: `TODO`, `IN PROGRESS`, `DONE`, `ABANDONED`.
Row order is the intended build order — `/build` surfaces the topmost `TODO` first.

| ID               | Title                                                                     | Status      | Plan                          |
|------------------|---------------------------------------------------------------------------|-------------|-------------------------------|
| FEATURE-28E8     | Repository & solution scaffolding (root config, .slnx, project skeletons) | DONE        | docs/plan/FEATURE-28E8.md     |
| - PHASE01        | Root configuration & solution file                                        | DONE        | (in FEATURE-28E8.md)          |
| - PHASE02        | Three buildable project skeletons + smoke test                            | DONE        | (in FEATURE-28E8.md)          |
| FEATURE-22A5     | Control library — Enigma.Avalonia.Desktop                                 | DONE        | docs/plan/FEATURE-22A5.md     |
| - PHASE01        | Theme foundation & Enigma* resource keys                                  | DONE        | (in FEATURE-22A5.md)          |
| - PHASE02        | CollectionView data subsystem                                             | DONE        | (in FEATURE-22A5.md)          |
| - PHASE03        | Editors (16 controls, Enigma.Core encoding)                               | DONE        | (in FEATURE-22A5.md)          |
| - PHASE04        | Navigation controls & navigation service                                  | DONE        | (in FEATURE-22A5.md)          |
| - PHASE05        | ContentDialog, Overlay, InfoBar + their services                          | DONE        | (in FEATURE-22A5.md)          |
| - PHASE06        | Settings cards + file/folder dialog services                              | DONE        | (in FEATURE-22A5.md)          |
| - PHASE07        | Ribbon                                                                    | DONE        | (in FEATURE-22A5.md)          |
| - PHASE08        | Docking                                                                   | DONE        | (in FEATURE-22A5.md)          |
| FEATURE-6EB0     | Test suite (headless + unit)                                              | DONE        | docs/plan/FEATURE-6EB0.md     |
| - PHASE01        | CollectionView & service-contract unit tests                              | DONE        | (in FEATURE-6EB0.md)          |
| - PHASE02        | Headless control smoke & resource-key tests                               | DONE        | (in FEATURE-6EB0.md)          |
| FEATURE-57C8     | Showcase app — Enigma.Avalonia.Desktop.Showcase                           | DONE        | docs/plan/FEATURE-57C8.md     |
| - PHASE01        | App shell & host wiring                                                   | DONE        | (in FEATURE-57C8.md)          |
| - PHASE02        | Pages: Base controls, Editors, Dialogs, Services                          | DONE        | (in FEATURE-57C8.md)          |
| - PHASE03        | Pages: Ribbon, Docking, Navigation, CollectionView, Charts, Settings      | DONE        | (in FEATURE-57C8.md)          |
| FEATURE-2802     | Documentation (guides, packed README, SECURITY.md, CLAUDE.md)             | DONE        | docs/plan/FEATURE-2802.md     |
| - PHASE01        | Per-family guides + index                                                 | DONE        | (in FEATURE-2802.md)          |
| - PHASE02        | Packed README, SECURITY.md, CLAUDE.md                                     | DONE        | (in FEATURE-2802.md)          |
| FEATURE-1702     | Release preparation & NuGet publish runbook (1.0.0)                       | DONE        | docs/plan/FEATURE-1702.md     |
| - PHASE01        | Package metadata & third-party license audit                              | DONE        | (in FEATURE-1702.md)          |
| - PHASE02        | RELEASENOTES, PackageReleaseNotes, README what's-new callout              | DONE        | (in FEATURE-1702.md)          |
| - PHASE03        | docs/RELEASE.md, pre-flight, pack-verify, printed runbook                 | DONE        | (in FEATURE-1702.md)          |
| FEATURE-16A9     | `enigma-avalonia-desktop` house skill (target is outside this repo)       | DONE        | docs/plan/FEATURE-16A9.md     |
| FEATURE-66EB     | Accessibility baseline — **DEFERRED, do not build yet**                   | TODO        | docs/plan/FEATURE-66EB.md     |
| FEATURE-726D     | InfoBar auto-close after a duration                                       | DONE        | docs/plan/FEATURE-726D.md     |
| FEATURE-5ED6     | ContentDialog secondary background                                        | DONE        | docs/plan/FEATURE-5ED6.md     |
| FEATURE-0DB5     | Release 1.1.0 (routine)                                                   | DONE        | docs/plan/FEATURE-0DB5.md     |
| FEATURE-2501     | InfoBar pastel fills in the Dark variant                                  | DONE        | docs/plan/FEATURE-2501.md     |
| FEATURE-39BB     | Release 1.2.0 (routine)                                                   | DONE        | docs/plan/FEATURE-39BB.md     |
| FEATURE-8763     | Avalonia 12.1.4 (coupled set bump)                                        | DONE        | docs/plan/FEATURE-8763.md     |
| FEATURE-7555     | Enigma.Avalonia.Mobile theme library                                      | DONE        | docs/plan/FEATURE-7555.md     |
| - PHASE01        | Project, linked palette & tests                                           | DONE        | (in FEATURE-7555.md)          |
| - PHASE02        | Mobile guide & guides index                                               | DONE        | (in FEATURE-7555.md)          |
| - PHASE03        | Packaging, packed README & runbook                                        | DONE        | (in FEATURE-7555.md)          |
| FEATURE-D792     | Release 1.3.0 (Desktop + Mobile)                                          | DONE        | docs/plan/FEATURE-D792.md     |
| FEATURE-782D     | .NET 10 only, fewer dependencies                                          | DONE        | docs/plan/FEATURE-782D.md     |
| - PHASE01        | Drop the net8.0 target                                                    | DONE        | (in FEATURE-782D.md)          |
| - PHASE02        | Replace Enigma.Core in the editors                                        | DONE        | (in FEATURE-782D.md)          |
| - PHASE03        | NuGet package refresh                                                     | DONE        | (in FEATURE-782D.md)          |
| FEATURE-6373     | One accent colour for every control                                       | DONE        | docs/plan/FEATURE-6373.md     |
| - PHASE01        | AccentPalette in Desktop                                                  | DONE        | (in FEATURE-6373.md)          |
| - PHASE02        | AccentPalette in Mobile                                                   | DONE        | (in FEATURE-6373.md)          |
| - PHASE03        | Showcase picker & guides                                                  | DONE        | (in FEATURE-6373.md)          |
| BUG-2F62         | Buttons react to the right mouse button                                   | DONE        | docs/plan/BUG-2F62.md         |
| - PHASE01        | Settings cards                                                            | DONE        | (in BUG-2F62.md)              |
| - PHASE02        | Ribbon buttons                                                            | DONE        | (in BUG-2F62.md)              |
| FEATURE-31C3     | ContentDialog focuses its main button                                     | DONE        | docs/plan/FEATURE-31C3.md     |
| FEATURE-2C88     | Package icons & pack scripts                                              | DONE        | docs/plan/FEATURE-2C88.md     |
| - PHASE01        | Package icons                                                             | DONE        | (in FEATURE-2C88.md)          |
| - PHASE02        | Pack scripts & runbook                                                    | DONE        | (in FEATURE-2C88.md)          |
| FEATURE-DA79     | Full solution review                                                      | DONE        | docs/plan/FEATURE-DA79.md     |
| CODE-REVIEW-6EB3 | [High] DecimalEditor reads 1,5 as 15                                      | DONE        | docs/plan/CODE-REVIEW-6EB3.md |
| CODE-REVIEW-D663 | [High] Editors reject their own format                                    | DONE        | docs/plan/CODE-REVIEW-D663.md |
| CODE-REVIEW-DFB5 | [High] Dock drag outlives its capture                                     | DONE        | docs/plan/CODE-REVIEW-DFB5.md |
| CODE-REVIEW-EF9F | [High] Closing by IsOpen hangs ShowAsync                                  | DONE        | docs/plan/CODE-REVIEW-EF9F.md |
| CODE-REVIEW-B625 | [High] Overlapping dialogs share answers                                  | DONE        | docs/plan/CODE-REVIEW-B625.md |
| CODE-REVIEW-22D5 | [High] Rail can point at the wrong page                                   | DONE        | docs/plan/CODE-REVIEW-22D5.md |
| CODE-REVIEW-3D59 | [High] Dialogs run blocked commands                                       | DONE        | docs/plan/CODE-REVIEW-3D59.md |
| CODE-REVIEW-96F7 | [High] CollectionView leaks its pages                                     | DONE        | docs/plan/CODE-REVIEW-96F7.md |
| CODE-REVIEW-FCB8 | [Medium] CollectionViewSource set order                                   | DONE        | docs/plan/CODE-REVIEW-FCB8.md |
| CODE-REVIEW-0273 | [Medium] Equal rows change order                                          | DONE        | docs/plan/CODE-REVIEW-0273.md |
| CODE-REVIEW-FDE5 | [Medium] Byte editors lack safeguards                                     | DONE        | docs/plan/CODE-REVIEW-FDE5.md |
| CODE-REVIEW-3EF9 | [Medium] Showcase resolves pages by hand                                  | DONE        | docs/plan/CODE-REVIEW-3EF9.md |
| CODE-REVIEW-EF72 | [Medium] Disabled controls look enabled                                   | DONE        | docs/plan/CODE-REVIEW-EF72.md |
| CODE-REVIEW-E599 | [Medium] Ribbon menu stays open                                           | DONE        | docs/plan/CODE-REVIEW-E599.md |
| CODE-REVIEW-A501 | [Medium] Late rail entries are ignored                                    | DONE        | docs/plan/CODE-REVIEW-A501.md |
| CODE-REVIEW-3DDE | [Medium] Second template mishandled                                       | DONE        | docs/plan/CODE-REVIEW-3DDE.md |
| CODE-REVIEW-7187 | [Medium] Repeated XAML instead of styles                                  | DONE        | docs/plan/CODE-REVIEW-7187.md |
| CODE-REVIEW-F719 | [Medium] Failures leave no trace                                          | DONE        | docs/plan/CODE-REVIEW-F719.md |
| CODE-REVIEW-0338 | [Medium] Demos alter the shared hosts                                     | DONE        | docs/plan/CODE-REVIEW-0338.md |
| CODE-REVIEW-8FF6 | [Medium] NavigationFailed off UI thread                                   | DONE        | docs/plan/CODE-REVIEW-8FF6.md |
| CODE-REVIEW-D1F1 | [Medium] Docking and rail untested                                        | DONE        | docs/plan/CODE-REVIEW-D1F1.md |
| CODE-REVIEW-49E4 | [Medium] InfoBar tests wait on the clock                                  | DONE        | docs/plan/CODE-REVIEW-49E4.md |
| CODE-REVIEW-56A1 | [Medium] Editors accept NaN, infinity                                     | DONE        | docs/plan/CODE-REVIEW-56A1.md |
| CODE-REVIEW-6A30 | [Medium] Dead links in packed READMEs                                     | DONE        | docs/plan/CODE-REVIEW-6A30.md |
| CODE-REVIEW-BF3A | [Low] Nine copies of FormatValue                                          | DONE        | docs/plan/CODE-REVIEW-BF3A.md |
| CODE-REVIEW-F313 | [Low] Host registration accepts null                                      | DONE        | docs/plan/CODE-REVIEW-F313.md |
| CODE-REVIEW-250B | [Low] Async policy is not written down                                    | DONE        | docs/plan/CODE-REVIEW-250B.md |
| CODE-REVIEW-79F3 | [Low] Showcase prints the password                                        | DONE        | docs/plan/CODE-REVIEW-79F3.md |
| CODE-REVIEW-D152 | [Low] Unexplained null-forgiving                                          | DONE        | docs/plan/CODE-REVIEW-D152.md |
| CODE-REVIEW-B4CA | [Low] Three oversized files                                               | DONE        | docs/plan/CODE-REVIEW-B4CA.md |
| CODE-REVIEW-803B | [Low] Stale comments and leftovers                                        | DONE        | docs/plan/CODE-REVIEW-803B.md |
| FEATURE-73B2     | Release 1.4.0 of both packages                                            | DONE        | docs/plan/FEATURE-73B2.md     |
| FEATURE-7D44     | Navigation display modes                                                  | DONE        | docs/plan/FEATURE-7D44.md     |
| - PHASE01        | Display mode enum, rail and item                                          | DONE        | (in FEATURE-7D44.md)          |
| - PHASE02        | Showcase switch and guide                                                 | DONE        | (in FEATURE-7D44.md)          |
| FEATURE-688D     | Shell window with custom title bar                                        | DONE        | docs/plan/FEATURE-688D.md     |
| - PHASE01        | Window and custom title bar                                               | DONE        | (in FEATURE-688D.md)          |
| - PHASE02        | Menu, navigation, status, right panel                                     | DONE        | (in FEATURE-688D.md)          |
| - PHASE03        | Add… configuration API                                                    | DONE        | (in FEATURE-688D.md)          |
| - PHASE04        | Showcase runs on the shell                                                | DONE        | (in FEATURE-688D.md)          |
| - PHASE05        | Shell guide and READMEs                                                   | DONE        | (in FEATURE-688D.md)          |
| FEATURE-AA4E     | Look lab: restyling suggestions                                           | DONE        | docs/plan/FEATURE-AA4E.md     |
| - PHASE01        | Lab page, settings cards                                                  | DONE        | (in FEATURE-AA4E.md)          |
| - PHASE02        | Dialog, overlay, info bar                                                 | DONE        | (in FEATURE-AA4E.md)          |
| - PHASE03        | Navigation                                                                | DONE        | (in FEATURE-AA4E.md)          |
| - PHASE04        | Editors                                                                   | DONE        | (in FEATURE-AA4E.md)          |
| FEATURE-0F3A     | Chosen looks: navigation and editors                                      | DONE        | docs/plan/FEATURE-0F3A.md     |
| - PHASE01        | Navigation rail look                                                      | DONE        | (in FEATURE-0F3A.md)          |
| - PHASE02        | Editors look                                                              | DONE        | (in FEATURE-0F3A.md)          |
| - PHASE03        | Remove the look lab                                                       | DONE        | (in FEATURE-0F3A.md)          |
| FEATURE-24EC     | Release 1.5.0 of both packages                                            | DONE        | docs/plan/FEATURE-24EC.md     |
| FEATURE-1ED3     | Shell window corners, shadow, title bar                                   | DONE        | docs/plan/FEATURE-1ED3.md     |
| - PHASE01        | Taller title bar                                                          | DONE        | (in FEATURE-1ED3.md)          |
| - PHASE02        | Larger, softer window shadow                                              | DONE        | (in FEATURE-1ED3.md)          |
| - PHASE03        | Rounded window corners                                                    | DONE        | (in FEATURE-1ED3.md)          |
| FEATURE-7918     | Shell frame and title bar buttons                                         | DONE        | docs/plan/FEATURE-7918.md     |
| - PHASE01        | Window corners of radius 8                                                | DONE        | (in FEATURE-7918.md)          |
| - PHASE02        | Wider, darker window shadow                                               | DONE        | (in FEATURE-7918.md)          |
| - PHASE03        | Title bar button control                                                  | DONE        | (in FEATURE-7918.md)          |
| - PHASE04        | Showcase uses the title bar button                                        | DONE        | (in FEATURE-7918.md)          |
| FEATURE-BADB     | Narrower shell resize band                                                | IN PROGRESS | docs/plan/FEATURE-BADB.md     |
| - PHASE01        | Resize band of 8 px                                                       | DONE        | (in FEATURE-BADB.md)          |
| - PHASE02        | Corner grips along the edges                                              | TODO        | (in FEATURE-BADB.md)          |

`FEATURE-16A9`, `FEATURE-66EB`, `FEATURE-726D`, `FEATURE-5ED6`, `FEATURE-0DB5`, `FEATURE-2501`,
`FEATURE-39BB`, `FEATURE-8763` and `FEATURE-D792` are single-phase items — no phase rows. Everything
above `FEATURE-16A9`, and `FEATURE-7555`, is multi-phase: one branch, one commit and one
`docs/done/<ID>-PHASENN.md` per phase.

Each `CODE-REVIEW-HHHH` row is one finding of `docs/review/2026-12-30-solution.md`, single-phase, highest
severity first.

`FEATURE-66EB` is the one row `/build` must **skip** until the 1.0.0 line is published: it is
deliberately deferred, and picking it up early would break the 1:1 port contract that
`FEATURE-22A5` depends on.
