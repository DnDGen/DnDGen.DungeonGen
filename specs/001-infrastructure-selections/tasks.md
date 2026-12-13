---

description: "Task list for moving DungeonGen to Infrastructure's percentile data selectors"
---

# Tasks: Infrastructure Data Selections for Areas, Traps, and Lists

**Input**: [plan.md](plan.md), [spec.md](spec.md), [data-model.md](data-model.md),
[research.md](research.md), [quickstart.md](quickstart.md),
[contracts/public-api.md](contracts/public-api.md),
[contracts/table-formats.md](contracts/table-formats.md)

**Tests**: Required. The DnDGen constitution's II makes tests the spec: in each phase, change the
tests first, see them fail for the expected reason, then change tables and code.

**Organisation**: One phase per commit (plan, **Commits**; spec FR-007). Each phase ends with a
**Commit and stop** task: the maintainer reviews the commit before the next phase starts. Story
labels map to the spec:
- **US1**: consumers see no change.
- **US2**: every structured row is read one way (#42).
- **US3**: each step lands green, with coverage held (II.2.c (DungeonGen)).

**Conventions for every phase**:
- Selections follow EncounterGen's `ItemDataSelection`
  (`DnDGen.EncounterGen/Selectors/Selections/ItemDataSelection.cs`): an internal class deriving
  from `DataSelection<T>`, a constructor defaulting strings to `""` and lists to `[]`, two
  `public static Map` overloads, `SectionCount`, list items joined with `|`, and indices from
  `DnDGen.DungeonGen/Tables/DataIndexConstants.cs`.
- Selection tests follow EncounterGen's `ItemDataSelectionTests`
  (`DnDGen.EncounterGen.Tests.Unit/Selectors/Selections`): initialized defaults,
  `SectionCountIsN`, and `Map` both ways, including empty optional sections.
- Tables tests build expected rows with `DataHelper.Parse(new XDataSelection { ... })` and compare
  whole values (II.3.a).
- Table rewrites are done by a throwaway script in the session scratchpad, never committed. The
  script reads the *old* tables, asserts every row converts and describes the same values, and
  preserves indentation. The tables tests are the proof (research R4).
- "Verify" means [quickstart.md](quickstart.md): build, all five test tiers, and merged coverage.
  Record each commit's line and branch rates in **Coverage log** at the bottom. Neither may fall
  below the previous row's; if one does, find the uncovered lines and add cases before committing.
- No nested calls and no comments in new code (I.3).
- Review rules from the traps commit, applied to every phase:
  - Tables-test helpers are `protected` and non-virtual, named `AssertXPercentile` (not
    `XPercentile`), and take lists as arrays, never `/`-joined strings that are split again.
  - Selection tests join lists with the selection's `Delimiter`, never a hardcoded `'|'`.
  - Test values differ between cases that stand for different objects (low, mid, high).
  - Do not test states the data cannot produce (every trap row has 4 to 9 descriptions).
  - Collection properties on selections are `IEnumerable<string>`, as in EncounterGen,
    CreatureGen, and CharacterGen.
  - Modernize the files a phase touches (primary constructors, collection expressions,
    expression-bodied members) in their own commit after the phase's review fixes (III.2).

## Phase 1: Setup: baselines (commit 1)

Run on 2026-12-14 with `dotnet test <project> -c Debug --collect "Code Coverage" --settings
CodeCoverage.runsettings`, merged with `dotnet-coverage merge -f cobertura`. The stress tier ran in
Debug (the default configuration), not the CI's `Stress` configuration, which runs for much longer.
The public-surface snapshot (T005) is a one-file C# app, `dotnet run Surface.cs`, referencing the
project; it lists every exported type, its base type and interfaces, and every public and
protected member with constants' values (136 lines on `main`).

- [X] T001 Run all five tiers on `main` with `--collect "Code Coverage" --settings
  CodeCoverage.runsettings` and confirm each report covers only `DnDGen.DungeonGen.dll`
- [X] T002 Merge the five reports with `dotnet-coverage merge -f cobertura` and record the baseline
  line and branch rates as the first row of **Coverage log**
- [X] T003 Compare the per-tier reports: list, under **Random-only lines**, every line and branch
  of `DnDGen.DungeonGen.dll` reached only by the integration or stress tiers (these make merged
  coverage vary between runs)
- [X] T004 Record the stress tests' run time on `main` under **Stress log** as the "before" figure
  (default configuration, without coverage)
- [X] T005 Write the public-surface snapshot: a throwaway script in the scratchpad that lists every
  exported type and public member of the built `DnDGen.DungeonGen.dll` into
  `public-surface-before.txt` in the scratchpad (compared in T040)
- [X] T006 [US3] Commit and stop: "Record the coverage and stress baseline" (`tasks.md` only). Wait
  for the maintainer's review. If T003 found random-only lines, the maintainer decides whether
  unit cases for them come before Phase 2

## Phase 2: Traps (commit 2) [US1] [US2] [US3]

**Order**: Traps come before areas. `TrapGenerator` read its tables through `IAreaPercentileSelector`,
so converting the area selector first made it reject the still-old trap rows (`Need 5 sections,
got 1`). Only the integration and stress tiers saw it: the unit tests mock the selector and the
tables tests do not call it. With traps first, each commit is green on its own.

**Goal**: `TrapGenerator` reads `IPercentileDataSelector<TrapDataSelection>`; a trap's challenge
rating and DCs are no longer read from an area's contents and dimensions.

**Independent test**: The three trap tables tests, `TrapGeneratorTests`, and the IoC test pass.

### Tests first

- [X] T007 [P] [US2] Add `TrapDataSelectionTests` in
  `DnDGen.DungeonGen.Tests.Unit/Selectors/Selections/TrapDataSelectionTests.cs`: defaults,
  `SectionCountIsFive`, `Map` both ways, no descriptions, one and many descriptions,
  integer parsing of the challenge rating and both DCs; add an empty `TrapDataSelection` shell so
  they compile; see them fail
- [X] T008 [P] [US2] Rewrite `DnDGen.DungeonGen.Tests.Unit/Generators/ContentGenerators/TrapGeneratorTests.cs`
  to mock `IPercentileDataSelector<TrapDataSelection>` (low level at 6 and below, mid at 7 to 12,
  high above 12, with the boundaries 6, 7, 12, 13); see them fail
- [X] T009 [P] [US2] Add a `TrapPercentile` helper to
  `DnDGen.DungeonGen.Tests.Integration.Tables` (next to `AreaPercentileTests`) building the
  expected row with `DataHelper.Parse(new TrapDataSelection { ... })`, and switch
  `Areas/Traps/LowLevelTrapsTests.cs`, `MidLevelTrapsTests.cs`, and `HighLevelTrapsTests.cs` to it
  (same values); see them fail against the old tables
- [X] T010 [P] [US2] Add the `IPercentileDataSelector<TrapDataSelection>` resolution test to
  `SelectorModuleTests.cs`; see it fail

### Implementation

- [X] T011 [US2] Implement `TrapDataSelection` and its indices; T007 passes
- [X] T012 [US2] Bind it in `SelectorsModule.cs`; T010 passes
- [X] T013 [US2] Change `DnDGen.DungeonGen/Generators/ContentGenerators/TrapGenerator.cs` to take
  `IPercentileDataSelector<TrapDataSelection>` and map it to `Trap`; delete the
  `Contents.Miscellaneous.Single()` and the length and width reuse; T008 passes
- [X] T014 [US1] Rewrite the three trap tables under `DnDGen.DungeonGen/Tables/Areas/Traps` with the
  script; T009 passes
- [X] T015 [US3] Verify; record the Coverage log row
- [X] T016 [US3] Commit and stop: "Read trap rows through TrapDataSelection". Wait for the
  maintainer's review

## Phase 3: Areas (commit 3) [US1] [US2] [US3]

**Goal**: `AreaPercentileSelector` reads `IPercentileDataSelector<AreaDataSelection>`; no
delimiter scanning remains; the 13 area tables hold `Type@d|d@c|c@L@W` rows.

**Independent test**: The 13 area tables tests, `AreaPercentileSelectorTests`, and the IoC test pass,
and the integration and stress tiers are unchanged and green.

### Tests first (must fail for the expected reason)

Review rules applied here: `AssertAreaPercentile` is `protected` and non-virtual, the 13 tables tests
pass descriptions and contents as arrays (no `/`-joined strings), and the selection tests join with
`AreaDataSelection.Delimiter`.

- [X] T017 [P] [US2] Add `AreaDataSelectionTests` in
  `DnDGen.DungeonGen.Tests.Unit/Selectors/Selections/AreaDataSelectionTests.cs`: defaults
  (`Type` empty, lists empty, dimensions `"0"`), `SectionCountIsFive`, `Map` both ways, empty
  descriptions and contents, a list of one and of many, a roll dimension
  (`1d12*5+250`). Create `DataIndexConstants.cs` and an empty `AreaDataSelection` shell so the tests
  compile; see them fail
- [X] T018 [P] [US2] Rewrite `DnDGen.DungeonGen.Tests.Unit/Selectors/AreaPercentileSelectorTests.cs`
  to mock `IPercentileDataSelector<AreaDataSelection>` and `Dice`, keeping every case it has today
  (type only, descriptions, contents, length, width, length only, width only, no dimensions, roll
  expressions, many descriptions and contents); see them fail
- [X] T019 [P] [US2] Change the `AreaPercentile(...)` overloads in
  `DnDGen.DungeonGen.Tests.Integration.Tables/AreaPercentileTests.cs` to build the expected row
  with `DataHelper.Parse(new AreaDataSelection { ... })` (splitting the `/` description and
  contents arguments into lists, dimensions as strings), so the 13 area tables tests need no
  edit; see them fail against the old tables
- [X] T020 [P] [US2] Add to `DnDGen.DungeonGen.Tests.Integration.IoC/Modules/SelectorModuleTests.cs`
  a test that `IPercentileDataSelector<AreaDataSelection>` resolves; see it fail

### Implementation

- [X] T021 [US2] Implement `AreaDataSelection` in
  `DnDGen.DungeonGen/Selectors/Selections/AreaDataSelection.cs` and its indices in
  `DnDGen.DungeonGen/Tables/DataIndexConstants.cs` (data-model.md); T017 passes
- [X] T022 [US2] Bind it in `DnDGen.DungeonGen/IoC/Modules/SelectorsModule.cs` with
  `Kernel.BindDataSelection<AreaDataSelection>()`; T020 passes
- [X] T023 [US2] Rewrite `DnDGen.DungeonGen/Selectors/AreaPercentileSelector.cs` to take
  `IPercentileDataSelector<AreaDataSelection>` and `Dice`, map the selection to `Area`, and roll
  length and width once per read; delete every `IndexOf`, `Substring`, and `Split`; T018 passes
- [X] T024 [US1] Write the throwaway conversion script and rewrite the 13 tables under
  `DnDGen.DungeonGen/Tables/Areas` (`Caves`, `Chambers`, `DoorTypes`, `Halls`, `Rooms`, `SpecialHall`,
  `Stairs`, `Contents`, `SpecialAreaSizes`, `DungeonAreaFromDoor`, `DungeonAreaFromHall`,
  `ChamberExits`, `RoomExits`) to the area grammar, including the empty `Contents` row as `@@@0@0`;
  T019 passes
- [X] T025 [US3] Verify; record the Coverage log row

- [ ] T026 [US3] Commit and stop: "Read area rows through AreaDataSelection". Wait for the
  maintainer's review

## Phase 4: Lists (commit 4) [US1] [US2] [US3]

**Goal**: `CaveGenerator` and `DomainPoolGenerator` read `ContentsDataSelection`; no `Split('/')`
remains.

**Independent test**: `LakesTests`, `PoolsTests`, `CaveGeneratorTests`, `DomainPoolGeneratorTests`,
and the IoC test pass.

### Tests first

- [ ] T027 [P] [US2] Add `ContentsDataSelectionTests` in
  `DnDGen.DungeonGen.Tests.Unit/Selectors/Selections/ContentsDataSelectionTests.cs`: defaults,
  `SectionCountIsOne`, `Map` both ways, an empty row as an empty list, one item, many items; add
  an empty shell so they compile; see them fail
- [ ] T028 [P] [US2] Change the lake and pool cases in `CaveGeneratorTests.cs` and
  `DomainPoolGeneratorTests.cs` (`DnDGen.DungeonGen.Tests.Unit/Generators`) to mock
  `IPercentileDataSelector<ContentsDataSelection>`, keeping every case (nothing, lake, lake and
  encounter, encounter and treasure, magic pool); see them fail
- [ ] T029 [P] [US2] Change the expected rows in
  `Tests.Integration.Tables/Areas/Rooms/LakesTests.cs` and `PoolsTests.cs` to
  `DataHelper.Parse(new ContentsDataSelection { ... })`; see them fail against the old tables
- [ ] T030 [P] [US2] Add the `IPercentileDataSelector<ContentsDataSelection>` resolution test to
  `SelectorModuleTests.cs`; see it fail

### Implementation

- [ ] T031 [US2] Implement `ContentsDataSelection` and its index; T027 passes
- [ ] T032 [US2] Bind it in `SelectorsModule.cs`; T030 passes
- [ ] T033 [US2] Change `DnDGen.DungeonGen/Generators/AreaGenerators/CaveGenerator.cs` and
  `DnDGen.DungeonGen/Generators/ContentGenerators/DomainPoolGenerator.cs` to read the selection and
  loop its `Contents`; delete both `Split('/')`; T028 passes
- [ ] T034 [US1] Rewrite `Lakes.xml` and `Pools.xml` under `DnDGen.DungeonGen/Tables/Areas/Rooms`
  with the script; T029 passes
- [ ] T035 [US3] Verify; record the Coverage log row
- [ ] T036 [US3] Commit and stop: "Read the lake and pool lists through ContentsDataSelection". Wait
  for the maintainer's review

## Phase 5: Release (commit 5) [US3]

- [ ] T037 Set `<Version>` to `6.0.1` and replace `<PackageReleaseNotes>` with notes for this release
  only in `DnDGen.DungeonGen/DnDGen.DungeonGen.csproj`
- [ ] T038 Run the SC-001 search in [quickstart.md](quickstart.md); it must print nothing
- [ ] T039 Verify SC-004: final merged coverage is at least the baseline row, line and branch
- [ ] T040 Rebuild, regenerate the public surface as in T005, and diff it against
  `public-surface-before.txt`; the only difference allowed is none (contracts/public-api.md)
- [ ] T041 Record the stress run time under **Stress log** as the "after" figure; no change beyond
  the ±10% noise (I.2.b)
- [ ] T042 Draft the PR description (250 words or fewer, from the actual diff against `main`, stating
  what was verified and what was not), titled `6.0.1: <summary>`, reviewer `cidthecoatrack`
- [ ] T043 Commit and stop: "6.0.1: release notes and version". Wait for the maintainer's go-ahead
  before pushing or opening the PR

## Dependencies & Execution Order

- Phase 1 first. Phases 2, 3, and 4 are sequential (each commit lands green on the last); they
  share `SelectorsModule.cs`, `DataIndexConstants.cs`, and `SelectorModuleTests.cs`, so they are
  not parallel.
- Inside a phase, the tests-first tasks marked [P] touch different files and can run together; the
  implementation tasks follow in order.
- Phase 5 after Phase 4.

## Implementation Strategy

Phase 3 (areas) removes the biggest hand-rolled parser (US2) and is the heart of the change; Phase 2
(traps) goes first only because `TrapGenerator` depends on the area selector. Phase 4 repeats the
pattern on the smallest model. Stop after each commit for review (FR-007).

## Coverage log

| Commit | Lines | Branches | Notes |
|---|---|---|---|
| Baseline (`main`, `ba5e3ea`) | 100% (821 of 821) | no branch data in the Cobertura report; blocks 100% (1,193 of 1,193) | The CI report (`dotnet-coverage merge`, Cobertura) carries no branch rates, so "branch" is held by block coverage, which is 100%. Both must stay 100% |

| Traps (commit 2) | 100% (858 of 858) | blocks 100%, 0 not covered | 374 unit, 22 IoC, 565 tables, 1 integration, 2 stress tests pass; public surface identical to the baseline snapshot |

| Areas (commit 3) | 100% (840 of 840) | blocks 100%, 0 not covered | 434 unit, 23 IoC, 565 tables, 1 integration, 2 stress tests pass; public surface identical; only the two list `Split('/')` calls remain |

**Per-tier line coverage** of `DnDGen.DungeonGen.dll` (821 lines), each tier on its own: unit 95.6%
(785), IoC 17.3% (142), tables 6.1% (50), integration 69.5% (571), stress 93.8% (770). Test counts:
330, 21, 565, 1, 2.

**Random-only lines** (T003): none found. Comparing line hits, every line the integration and stress
tiers reach is also reached by the unit, IoC, and tables tiers together, so merged coverage does
not depend on random generation.

## Stress log

| Run | Before (`main`) | After (6.0.1) |
|---|---|---|
| Stress tests (2 tests, Debug configuration) | 2 s (7 s with build and coverage start-up) | |
