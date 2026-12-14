# Implementation Plan: Infrastructure Data Selections for Areas, Traps, and Lists

**Branch**: `infrastructure-selections` (feature directory `specs/001-infrastructure-selections`) |
**Date**: 2026-12-14 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-infrastructure-selections/spec.md`

## Summary

Read every structured row through DnDGen.Infrastructure 8's selectors (#42), and give each meaning its
own named field. Internal selections replace the hand-rolled parsing: `AreaDataSelection` (real
lengths and widths), `TrapDataSelection`, `DoorDataSelection`,
`StairsDataSelection`, `AreaContentsDataSelection`, `ExitDataSelection`,
`SpecialAreaSizeDataSelection`, and `CaveDataSelection`. The dungeon-area tables read a descriptor
and a quantity as `TypeAndAmountDataSelection`, with the descriptor keying an `AreaDataSelection`.
Lists inside a row with other fields are `|`-joined sections; a table that is only a list is a key and a
collection table (`Lakes`, `Pools`). Internal only: released as 6.0.1, with one pull request
and one commit per model.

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

**Scale/Scope**: 9 models, 21 tables rewritten, 3 tables added (the descriptors, `LakeContents`,
`PoolContents`), 248 rows

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Label | Check | Status |
|---|---|---|
| I.1 | Emulates EncounterGen 7, CharacterGen 17, TreasureGen, and CreatureGen: `XDataSelection` in `Selectors/Selections`, `DataIndexConstants`, `Kernel.BindDataSelection`, tables tests with `DataHelper.Parse`. | Pass |
| I.2 | No new pattern: each is already in at least two DnDGen libraries. `IPercentileDataSelector<T>` itself is Infrastructure's, used here for the first time outside it (R1). | Pass |
| I.3 | No new comments. `AreaPercentileSelector` and the generators have none to keep. No nested calls: each step on its own line. Each concern in its own place: a selection per meaning, so no field is reused (the point of commits 5 to 11). | Pass |
| II (tests first) | Each commit changes its tests first and sees them fail for the expected reason. | Planned in tasks |
| II.2.a | Tables tests assert every row of every rewritten table. | Pass |
| II.3.a | Selections compared whole (`DataHelper.Parse` strings, `Is.EqualTo` on the whole `Area`), not field by field. | Pass |
| II.2.c (DungeonGen) | Baseline measured first; each model's commit re-measures. Nothing is removed as dead code. | Planned in tasks |
| III.1.b | Replaces hand-rolled parsing with the agreed selectors. | Pass |
| III.2 | Each model and the release are their own commits. | Pass |
| III.3 | No behaviour change. Any defect found is filed as an issue (the double-cavern contents, R6, is recorded, not fixed). | Pass |
| Release | MINOR 6.1.0: one public constant added (`AreaTypeConstants.EntranceExit`), no default or dependency change ([contracts/public-api.md](contracts/public-api.md)). Notes in `<PackageReleaseNotes>`; PR titled `6.1.0: <summary>`. | Planned in tasks |

Post-design re-check: the design adds no violation. The one open risk is that the unit tests of
`TrapGenerator`, `CaveGenerator`, and `DomainPoolGenerator` change their mocks (R7), which is
inherent to changing what they read.

## Commits

One commit per model, each pausing for the maintainer's review. Commits 1 to 3 are done.

1. **Baseline**: merged coverage and stress run time on `main` (in `tasks.md`, no code). Done.
2. **Traps**: `TrapDataSelection`. Done. Traps go before areas because `TrapGenerator` read its tables
   through `IAreaPercentileSelector`; converting areas first made it reject the old trap rows, which
   only the integration and stress tiers caught.
3. **Areas**: `AreaDataSelection` for every table that used the area encoding. Done. It mirrors
   today's values, so it still carries the repurposed length and width of commits 5 to 11.
4. **Lists**: `Lakes` and `Pools` return a key, and new collection tables `LakeContents` and
   `PoolContents` hold the lists (no selection: a selection with only a list is a collection).
5. **Dungeon areas**: `DungeonAreaFromDoor` and `DungeonAreaFromHall` rows become `Descriptor@Roll`
   (`IPercentileTypeAndAmountSelector`), with a new descriptor table of `AreaDataSelection`.
6. **Doors**: `DoorDataSelection`, `DoorTypes`.
7. **Stairs**: `StairsDataSelection`, `Stairs`.
8. **Area contents**: `AreaContentsDataSelection`, `Contents`.
9. **Exits**: `ExitDataSelection`, `RoomExits` and `ChamberExits`.
10. **Special area sizes**: `SpecialAreaSizeDataSelection`, `SpecialAreaSizes`.
11. **Caves**: `CaveDataSelection`, `Caves` (the double cavern's second cavern gets its own fields).
12. **Release**: `<Version>` 6.0.1, `<PackageReleaseNotes>`, final coverage and stress time, the PR
    description.

Commits 4 to 11 are independent of each other except in the files they share (`SelectorsModule.cs`,
`DataIndexConstants.cs`, `SelectorModuleTests.cs`, and `AreaPercentileSelector`, which loses a
consumer with each), so they run in the order above, simplest and most self-contained first. Each
commit reads its tables' current (area-grammar) rows with a throwaway script and rewrites them, so
each table is rewritten twice in total (commit 3, then its own).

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
├── Generators/          # TrapGenerator, CaveGenerator, DomainPoolGenerator, DungeonGenerator,
│                        # DoorGenerator, StairsGenerator, DomainContentsGenerator, the two
│                        # exit generators, and SpecialAreaGenerator change;
│                        # the other generators are untouched
├── IoC/Modules/         # SelectorsModule: Kernel.BindDataSelection<T>() x3
├── Selectors/
│   ├── Selections/      # AreaDataSelection, TrapDataSelection,
│   │                    # DoorDataSelection, StairsDataSelection, AreaContentsDataSelection,
│   │                    # ExitDataSelection, SpecialAreaSizeDataSelection, CaveDataSelection (new)
│   └── AreaPercentileSelector.cs   # reads AreaDataSelection; delimiter scanning deleted
└── Tables/
    ├── DataIndexConstants.cs       # new
    └── Areas/           # 21 XML tables rewritten, 1 added (the dungeon-area descriptors)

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
