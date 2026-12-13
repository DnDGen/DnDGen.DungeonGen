# Implementation Plan: Infrastructure Data Selections for Areas, Traps, and Lists

**Branch**: `infrastructure-selections` (feature directory `specs/001-infrastructure-selections`) |
**Date**: 2026-12-14 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-infrastructure-selections/spec.md`

## Summary

Read area rows, trap rows, and the `Lakes` and `Pools` lists through DnDGen.Infrastructure 8's
`IPercentileDataSelector<T>` (#42). Three internal selections replace the hand-rolled parsing:
`AreaDataSelection`, `TrapDataSelection`, and `ContentsDataSelection`. Lists inside a row are
`|`-joined sections. `IAreaPercentileSelector` stays, so the area generators do not change.
Internal only: released as 6.0.1, with one pull request and one commit per model.

## Technical Context

**Language/Version**: C# on .NET 10 (`net10.0`)

**Primary Dependencies**: DnDGen.Infrastructure 8.0.1, DnDGen.RollGen 18.0.3,
DnDGen.EncounterGen 7.0.1, DnDGen.TreasureGen 13.0.2, DnDGen.CharacterGen 17.0.3, Ninject. None
change.

**Storage**: XML percentile tables embedded in `DnDGen.DungeonGen.dll`

**Testing**: NUnit and Moq; unit, IoC, tables, integration, and stress (DnDGen.Stress) projects;
coverage with `CodeCoverage.runsettings`, merged with `dotnet-coverage`

**Target Platform**: NuGet library, consumed by DnDGen.Web and others

**Project Type**: Library

**Performance Goals**: No measurable change (within the I.2.b ±10%). Row parsing moves from a
character scan to a `string.Split`, on rows of under 200 characters.

**Constraints**: Coverage never drops (II.2.c (DungeonGen)); no consumer-visible change (spec
Clarifications, Q: public API)

**Scale/Scope**: 3 models, 16 tables rewritten (13 area, 3 trap) plus 2 list tables, 248 rows

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Label | Check | Status |
|---|---|---|
| I.1 | Emulates EncounterGen 7, CharacterGen 17, TreasureGen, and CreatureGen: `XDataSelection` in `Selectors/Selections`, `DataIndexConstants`, `Kernel.BindDataSelection`, tables tests with `DataHelper.Parse`. | Pass |
| I.2 | No new pattern: each is already in at least two DnDGen libraries. `IPercentileDataSelector<T>` itself is Infrastructure's, used here for the first time outside it (R1). | Pass |
| I.3 | No new comments. `AreaPercentileSelector` and the generators have none to keep. No nested calls: each step on its own line. | Pass |
| II (tests first) | Each commit changes its tests first and sees them fail for the expected reason. | Planned in tasks |
| II.2.a | Tables tests assert every row of every rewritten table. | Pass |
| II.3.a | Selections compared whole (`DataHelper.Parse` strings, `Is.EqualTo` on the whole `Area`), not field by field. | Pass |
| II.2.c (DungeonGen) | Baseline measured first; each model's commit re-measures. Nothing is removed as dead code. | Planned in tasks |
| III.1.b | Replaces hand-rolled parsing with the agreed selectors. | Pass |
| III.2 | Each model and the release are their own commits. | Pass |
| III.3 | No behaviour change. Any defect found is filed as an issue (the double-cavern contents, R6, is recorded, not fixed). | Pass |
| Release | PATCH 6.0.1: no public member, default, or dependency change ([contracts/public-api.md](contracts/public-api.md)). Notes in `<PackageReleaseNotes>`; PR titled `6.0.1: <summary>`. | Planned in tasks |

Post-design re-check: the design adds no violation. The one open risk is that the unit tests of
`TrapGenerator`, `CaveGenerator`, and `DomainPoolGenerator` change their mocks (R7), which is
inherent to changing what they read.

## Commits

One commit per model, each pausing for the maintainer's review, in this order:

1. **Baseline**: record merged line and branch coverage and the stress run time on `main` before
   any change (in `tasks.md`, no code).
2. **Traps**: `TrapDataSelection`, `TrapGenerator` reads it, 3 tables rewritten, a trap helper in
   the tables tests.
3. **Areas**: `AreaDataSelection`, `AreaPercentileSelector` reads it and rolls the dimensions, 13
   tables rewritten, `AreaPercentileTests` builds expected rows with `DataHelper.Parse`.

   Traps go first because `TrapGenerator` reads its tables through `IAreaPercentileSelector`.
   Converting the area selector first made it reject the still-old trap rows, which only the
   integration and stress tiers caught (the unit tests mock the selector; the tables tests do not
   call it). With traps first, each commit is green on its own.
4. **Lists**: `ContentsDataSelection`, `CaveGenerator` and `DomainPoolGenerator` read it, `Lakes`
   and `Pools` rewritten.
5. **Release**: `<Version>` 6.0.1, `<PackageReleaseNotes>`, final coverage and stress time, the PR
   description.

## Project Structure

### Documentation (this feature)

```text
specs/001-infrastructure-selections/
├── spec.md
├── plan.md              # This file
├── research.md          # Phase 0
├── data-model.md        # Phase 1
├── quickstart.md        # Phase 1
├── contracts/
│   ├── public-api.md    # Phase 1: unchanged
│   └── table-formats.md # Phase 1: the new row grammars
└── tasks.md             # /speckit-tasks
```

### Source Code (repository root)

```text
DnDGen.DungeonGen/
├── Generators/          # TrapGenerator, CaveGenerator, DomainPoolGenerator change;
│                        # the other generators are untouched
├── IoC/Modules/         # SelectorsModule: Kernel.BindDataSelection<T>() x3
├── Selectors/
│   ├── Selections/      # AreaDataSelection, TrapDataSelection, ContentsDataSelection (new)
│   └── AreaPercentileSelector.cs   # reads AreaDataSelection; delimiter scanning deleted
└── Tables/
    ├── DataIndexConstants.cs       # new
    └── Areas/           # 18 XML tables rewritten

DnDGen.DungeonGen.Tests.Unit/                 # selection, selector, and generator tests
DnDGen.DungeonGen.Tests.Integration.IoC/      # BindDataSelection resolution
DnDGen.DungeonGen.Tests.Integration.Tables/   # AreaPercentileTests, trap, Lakes, Pools tests
DnDGen.DungeonGen.Tests.Integration/          # unchanged
DnDGen.DungeonGen.Tests.Integration.Stress/   # unchanged
```

**Structure Decision**: The existing five-project layout, with selections and
`DataIndexConstants` placed as in EncounterGen.

## Complexity Tracking

No violations to justify.
