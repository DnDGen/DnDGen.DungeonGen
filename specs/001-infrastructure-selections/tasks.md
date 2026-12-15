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
- Naming (maintainer, 2026-12-15): an interface takes an `I` prefix and its implementation takes no
  prefix (`IContentsGenerator`, `ContentsGenerator`), not the older bare interface and `Domain`
  implementation. The existing ones were renamed in one mechanical commit; new types follow it.
- Test names follow the DnDGen constitution's II.1.b (1.2.0, merged in DnDGen/.github#19), and the
  constitution is re-read at the start of each phase:
  - **II.1.b.i** unit tests: the class is `<Class>Tests`, a test is `<Method>_<Context>_<Outcome>`
    (`From_SelectionWithLengthRoll_ReturnsAreaWithRolledLength`). The context names a logical group,
    never the input's values (`LowLevelParty`, not `PartyLevelOfSixOrLess`). `Constructor` and a
    property's own name stand in for the method. A `[TestCase]` test is named for the one rule its
    cases share, and a known defect keeps `BUG_`.
  - **II.1.b.ii** no method under test: IoC tests are `<Service>_Resolves_<Outcome>`
    (`AreaPercentileSelector_Resolves_AsNewInstance`); table tests are `<Table>_<Key>_<Outcome>`
    (`Rooms_Percentile_ReturnsArea`, `LakeContents_Name_ContainsEntries`), with the plural of the key
    for a whole-table test and the second table or constants as the key across two.
  - **II.1.b.iii** a name changes only when its file is next changed, in its own commit. The tests in
    files this branch changed were renamed in `6a34fb6`; a phase renames the tests of any file it
    changes the same way, as its own commit; files a phase does not touch keep their names.
  - **No dictated names (decided by the maintainer)**: a table test base class does not make its
    derived classes override a test, and nothing on it is `virtual`. `PercentileTests` has protected
    `AssertTableIsComplete()` and `AssertPercentile(...)`, `CollectionTests` has protected
    `AssertNamesAreComplete(names)` and `AssertOrderedCollection(name, entries)` (a name is the key of a
    collection, and its entries are the items in it). Each table test class writes its own tests with the
    names the rule gives: `Lakes_Percentiles_AreComplete`, `SidePassages_Percentile_ReturnsContent`,
    `LakeContents_Names_AreComplete`, `LakeContents_Name_ContainsEntries`.
- Test setup is not nested either: a helper that sets up a mock is a statement of its own
  (`SetUpAreaDescriptor`, `SetUpAreaSelections`), and never takes another setup call's result.
- Dice are set up with `mockDice.SetUpRoll("length roll", 9266)` and `SetUpRollSequence` (in
  `DiceMockExtensions`), which are Moq's fluent `Setup(d => d.Roll(roll).AsSum<int>())` as the other
  DnDGen repositories write it. A roll in a test is a named string, and the only default is `"0"`,
  an `AreaDataSelection`'s default dimension. No `ParseRoll` or `BuildRoll`.
- A test that reads the same thing twice asserts what a consumer cares about, that each read rolls
  again, not that the objects differ.
- A selection becomes a model through an internal static `Model.From(selection, ...)` factory, with an
  injected `Dice` where the selection holds rolls, as `Attack.From`, `Feat.From`, and `Damage.From` do
  (I.1). No `*Mapper` classes (the name belongs to Infrastructure's mappers). A selection that holds
  rolls is read again, and rolled again, for each model built from it (review of commit 5).
- A selection whose only field is a list is a collection. Where the table is a percentile table, the
  percentile row returns a plain key and a collection table holds the list; where several fields sit
  in one row, a selection is right (review of commit 4).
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
  `public-surface-before.txt` in the scratchpad (compared in T099)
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

- [X] T026 [US3] Commit and stop: "Read area rows through AreaDataSelection". Wait for the
  maintainer's review

## Phase 4: Lists (commit 4) [US1] [US2] [US3]

**Goal**: `Lakes` and `Pools` return a plain key and `LakeContents` and `PoolContents` (collection
tables) hold the lists; `CaveGenerator` and `PoolGenerator` read them through
`ICollectionSelector`; no `Split('/')` remains.

**Independent test**: `LakesTests`, `PoolsTests`, `LakeContentsTests`, `PoolContentsTests`,
`CaveGeneratorTests`, `PoolGeneratorTests`, and `TableNameConstantsTests` pass.

**Review**: Commit 4 first read the lists through a `ContentsDataSelection` with one list section.
Review pointed out that was a collection by another name, so a second commit replaced it (R4a). The
rule is in the conventions above.

### Tests first

- [X] T027 [P] [US2] Add a `CollectionTests` base to `Tests.Integration.Tables` (modelled on
  EncounterGen's) and `LakeContentsTests` and `PoolContentsTests` in `Areas/Rooms/`: every key the
  percentile table uses has a collection, no other does, and each collection's entries are as
  today, in order (including the empty `None`); see them fail
- [X] T028 [P] [US2] Change `LakesTests.cs` and `PoolsTests.cs` to assert the plain keys; see them
  fail against the old tables
- [X] T029 [P] [US2] Change the lake and pool cases in `CaveGeneratorTests.cs` and
  `PoolGeneratorTests.cs` to mock `IPercentileSelector` (the key) and `ICollectionSelector`
  (the list), keeping every case (nothing, lake, lake and encounter, encounter and treasure, magic
  pool); see them fail
- [X] T030 [P] [US2] Add the `LakeContents` and `PoolContents` cases to `TableNameConstantsTests`; see
  them fail

### Implementation

- [X] T031 [US2] Add `TableNameConstants.LakeContents` and `PoolContents`
- [X] T032 [US2] Add `LakeContents.xml` and `PoolContents.xml` under
  `DnDGen.DungeonGen/Tables/Areas/Rooms` with their `<EmbeddedResource>` entries
- [X] T033 [US2] Change `CaveGenerator.cs` and `PoolGenerator.cs` to read the key and then its
  collection; delete both `Split('/')`; T029 passes
- [X] T034 [US1] Rewrite the keys in `Lakes.xml` and `Pools.xml`; T028 passes
- [X] T035 [US3] Verify; record the Coverage log row
- [ ] T036 [US3] Commit and stop: "Read the lake and pool lists from collection tables". Wait for the
  maintainer's review

## Phase 5: Dungeon areas (commit 5) [US1] [US2] [US3]

**Goal**: `DungeonAreaFromDoor` and `DungeonAreaFromHall` rows are `Descriptor@Roll` read by `IPercentileTypeAndAmountSelector`; each descriptor keys an `AreaDataSelection` in a new table; `DungeonGenerator` stops using `Width` as a count.

**Independent test**: The two tables tests, the new descriptors test, `DungeonGeneratorTests`, and the IoC tests pass; integration and stress are unchanged and green.

**Decided (review)**: no mapper or selector class. `Area.From(selection, dice)` is an internal static factory (as `Attack.From`, `Feat.From`, `Damage.From` in CreatureGen and TreasureGen); `AreaPercentileSelector` takes a `Dice`; `DungeonGenerator` reads the type and amount, then selects the `AreaDataSelection` and builds the `Area` for each of the quantity (research R10).

### Tests first

- [X] T037 [P] [US2] Add a `CollectionTests` base to `DnDGen.DungeonGen.Tests.Integration.Tables` (modelled on EncounterGen's) and `DungeonAreaDescriptorsTests` in `Areas/`: each of the 14 descriptors maps to its `AreaDataSelection` (keeping every `30` length and `0` width, spec Clarifications), and the table's entries are exactly the descriptors the two percentile tables use; see it fail
- [X] T038 [P] [US2] Add an `AssertTypeAndAmountPercentile` helper (protected, non-virtual) in `Tests.Integration.Tables` and rewrite `Areas/DungeonAreaFromDoorTests.cs` and `DungeonAreaFromHallTests.cs` to assert each row as `DataHelper.Parse(new TypeAndAmountDataSelection { Type, Roll })`, dropping the `HasSpecificGenerator == width` assertion (each row's amount is explicit: `1d3` for `Door`, `1` otherwise); see them fail
- [X] T039 [P] [US2] Rewrite `DnDGen.DungeonGen.Tests.Unit/Generators/DungeonGeneratorTests.cs` for the new selector: quantity as a count of generator runs (0, 1, many), pass-through types, `NeedToGenerateNewHall`, the lone-hall width reset; see them fail
- [X] T040 [P] [US2] Add IoC tests that `IPercentileTypeAndAmountSelector` and `ICollectionDataSelector<AreaDataSelection>` resolve, and a unit test for the new `TableNameConstants` value (`AreaDescriptors`); see them fail

### Implementation

- [X] T041 [US2] Add `AreaDescriptors.xml` under `DnDGen.DungeonGen/Tables/Areas` with its `<EmbeddedResource>` and `TableNameConstants.AreaDescriptors`, writing the 14 entries with a throwaway script that reads today's rows (each entry equals the old row's type, descriptions, contents, length, and width with the width set to `0`)
- [X] T042 [US2] Add the internal static `Area.From(AreaDataSelection selection, Dice dice)` factory (`Models/Area.cs`), with its tests in `AreaFromTests`, and build `AreaPercentileSelector` with a `Dice` that it passes to the factory
- [X] T043 [US2] Change `DnDGen.DungeonGen/Generators/DungeonGenerator.cs` to read the type and amount from `IPercentileTypeAndAmountSelector` and, for each of the quantity, select the `AreaDataSelection` from the descriptor table and build the `Area` with `Area.From(selection, dice)`; keep every other branch as it is; the generator tests pass
- [X] T044 [US2] Rewrite the two tables to `Descriptor@Roll` with the script (the quantity of a type with no specific generator is `1`, research R10); the tables tests pass
- [X] T045 [US3] Verify; record the Coverage log row
- [ ] T046 [US3] Commit and stop: "Read dungeon areas as a descriptor and a quantity". Wait for the maintainer's review

## Phase 6: Doors (commit 6) [US1] [US2] [US3]

**Decided (maintainer, 2026-12-15)**: one `DoorDataSelection` with eight named fields and one table, `DoorTypes` unchanged in rows and ranges (research R11). Found on the way: two door tests had no `[Test]` attribute and never ran; a many-special-doors test was added after a mutation check.

**Goal**: `DoorGenerator` reads a `DoorDataSelection` with named stuck and locked DCs and a trap flag; no door DC is read from a length or width.

**Independent test**: `DoorTypesTests`, `DoorGeneratorTests`, `DoorDataSelectionTests`, and the IoC test pass.

### Tests first

- [X] T047 [P] [US2] Agree the `Special` rows' shape with the maintainer (research R11: modifiers as a second selection in the table or as fields on `DoorDataSelection`), and record it in `research.md` and `data-model.md` before writing tests
- [X] T048 [P] [US2] Add `DoorDataSelectionTests` (and the modifier selection's tests if separate): defaults, `SectionCount`, `Map` both ways, trap and no trap, stuck only, locked only, both, none. Selection tests follow the conventions above (defaults, `SectionCount`, `Map` both ways, empty and boundary cases, joined with the selection's `Delimiter`). Add an empty shell so they compile; see them fail
- [X] T049 [P] [US2] Rewrite `DnDGen.DungeonGen.Tests.Unit/Generators/AreaGenerators/DoorGeneratorTests.cs` to mock the door selector: stuck and locked descriptions from named DCs, special doors (slides, reinforced, non-wooden), stacking several specials, trap contents; see them fail
- [X] T050 [P] [US2] Rewrite `DoorTypesTests.cs` to assert rows through `DataHelper.Parse` of the door selection(s), and add the IoC resolution test; see them fail

### Implementation

- [X] T051 [US2] Implement the door selection(s) and indices; bind them in `SelectorsModule.cs`
- [X] T052 [US2] Change `DnDGen.DungeonGen/Generators/AreaGenerators/DoorGenerator.cs` to read them and build the `Area`, with no `Length > 0` or `Width > 0` DC logic; the generator tests pass
- [X] T053 [US2] Rewrite `DoorTypes.xml` with the script (current `AreaDataSelection` rows to the door grammar); the tables test passes
- [X] T054 [US3] Verify; record the Coverage log row
- [X] T055 [US3] Commit and stop: "Read door rows through DoorDataSelection". Wait for the maintainer's review

## Phase 7: Stairs (commit 7) [US1] [US2] [US3]

**Goal**: `StairsGenerator` reads a `StairsDataSelection` with a level change, a dead-end chance, and a chamber flag.

**Independent test**: `StairsTests`, `StairsGeneratorTests`, `StairsDataSelectionTests`, and the IoC test pass.

### Tests first

- [X] T056 [P] [US2] Add `StairsDataSelectionTests`: defaults, `SectionCount`, `Map` both ways, chamber and none, up (negative) and down levels, dead-end chance 0, 5, and 15, chimney and trap-door descriptions. Selection tests follow the conventions above (defaults, `SectionCount`, `Map` both ways, empty and boundary cases, joined with the selection's `Delimiter`). Add a shell; see them fail
- [X] T057 [P] [US2] Rewrite `StairsGeneratorTests.cs` to mock the stairs selector (level change, passive stairs, ending above level 1, chamber, dead-end chance); see them fail
- [X] T058 [P] [US2] Rewrite `Areas/Halls/StairsTests.cs` through `DataHelper.Parse`, and add the IoC resolution test; see them fail

### Implementation

- [X] T059 [US2] Implement `StairsDataSelection` and its indices; bind it
- [X] T060 [US2] Change `StairsGenerator.cs` to read it, with no `stairs.Length` or `stairs.Width` reuse and no `Contents.Miscellaneous.Contains(Chamber)`; the generator tests pass
- [X] T061 [US2] Rewrite `Stairs.xml` with the script; the tables test passes
- [X] T062 [US3] Verify; record the Coverage log row
- [X] T063 [US3] Commit and stop: "Read stairs rows through StairsDataSelection". Wait for the maintainer's review

## Phase 8: Area contents (commit 8) [US1] [US2] [US3]

**Goal**: `ContentsGenerator` reads an `AreaContentsDataSelection` with named minor and major feature quantities.

**Independent test**: `ContentsTests`, `ContentsGeneratorTests`, `AreaContentsDataSelectionTests`, and the IoC test pass.

### Tests first

- [X] T064 [P] [US2] Add `AreaContentsDataSelectionTests`: defaults, `SectionCount`, `Map` both ways, empty contents, one and many contents, rolls and `0` quantities. Selection tests follow the conventions above (defaults, `SectionCount`, `Map` both ways, empty and boundary cases, joined with the selection's `Delimiter`). Add a shell; see them fail
- [X] T065 [P] [US2] Rewrite the feature-count cases of `ContentsGeneratorTests.cs` (0, 1, many features, each roll rolled once per read); see them fail
- [X] T066 [P] [US2] Rewrite `Areas/Rooms/ContentsTests.cs` through `DataHelper.Parse`, including the empty row, and add the IoC resolution test; see them fail

### Implementation

- [X] T067 [US2] Implement `AreaContentsDataSelection` and its indices; bind it; decide and record where the quantity rolls happen (research R13)
- [X] T068 [US2] Change `ContentsGenerator.cs` to read it; the generator tests pass
- [X] T069 [US2] Rewrite `Contents.xml` with the script; the tables test passes
- [X] T070 [US3] Verify; record the Coverage log row
- [X] T071 [US3] Commit and stop: "Read area contents rows through AreaContentsDataSelection". Wait for the maintainer's review

## Phase 9: Exits (commit 9) [US1] [US2] [US3]

**Goal**: `RoomExitGenerator` and `ChamberExitGenerator` read an `ExitDataSelection` with an area-size threshold and a quantity.

**Independent test**: The two exits tables tests, the two generators' tests, `ExitDataSelectionTests`, and the IoC test pass.

### Tests first

- [X] T072 [P] [US2] Add `ExitDataSelectionTests`: defaults, `SectionCount`, `Map` both ways, door and hall, threshold 0, 600, 1200, and 1600, quantity `1`, `3`, and `1d4`. Selection tests follow the conventions above (defaults, `SectionCount`, `Map` both ways, empty and boundary cases, joined with the selection's `Delimiter`). Add a shell; see them fail
- [X] T073 [P] [US2] Rewrite `RoomExitGeneratorTests.cs` and `ChamberExitGeneratorTests.cs` for the exit selector (threshold met and not met, the area size at the boundary, quantity 0, 1, many); see them fail
- [X] T074 [P] [US2] Rewrite `RoomExitsTests.cs` and `ChamberExitsTests.cs` through `DataHelper.Parse`, and add the IoC resolution test; see them fail

### Implementation

- [X] T075 [US2] Implement `ExitDataSelection` and its indices; bind it
- [X] T076 [US2] Change both exit generators to read it, with no `selectedExit.Width++` or `Width--`; the generator tests pass
- [X] T077 [US2] Rewrite `RoomExits.xml` and `ChamberExits.xml` with the script; the tables tests pass
- [X] T078 [US3] Verify; record the Coverage log row
- [X] T079 [US3] Commit and stop: "Read exit rows through ExitDataSelection". Wait for the maintainer's review

## Follow-ups from checking the tables against the DMGs (2026-12-15)

Source of truth: the maintainer's PDFs of the AD&D 1st edition DMG (Appendix A, pp. 170-172) and the 3.5 DMG. Each table test cites its table; differences are noted there as `//INFO:`.

- [ ] T-DOOR [US2] **Door quantity from a hall** (table `DungeonAreaFromHall`, row `Door@1d3`, `DungeonGenerator`). The book (Table I, then the Table II footnote) checks the periodic check again right after a door, and each check has a 3 in 20 chance of another door; the 2013 code was `while (d20 <= 3)`, with one door per wall (left, right, ahead). `1d3` gives two or more doors two thirds of the time instead of about 15%.
  - Tests first: with the quantity rolled as 1, then a further door each time a 3 in 20 roll succeeds, at most 3 doors (one per wall). Cover 1, 2, and 3 doors, and the roll that stops the chain; see them fail against `1d3`.
  - **A data-only fix works, so no generator change is needed.** RollGen supports `min` and `max`. The quantity roll `1+min(1,max(0,1d20-17))*(1+min(1,max(0,1d20-17)))` (each `1d20` appears once: 3 in 20 for a second door, then another 3 in 20 for a third) measured 84.85% / 12.90% / 2.26% for 1 / 2 / 3 doors over 400,000 rolls, against the book's 85% / 12.75% / 2.25%. (Without the `min(1, ...)`, `max(0,1d20-17)` is 0 to 3, not 0 or 1, and the odds are wrong.)
  - Change the `Door` row's roll from `1d3` to that expression, and the `DungeonAreaFromHallTests` case to match; update its `//INFO:` note to say the roll reproduces the book's repeated check.
  - One door per wall is not enforced by this roll; check how `DungeonGenerator` places the door locations (the 2013 code ignored a second door on the same wall).
- [ ] T-STAIRS [US2] Restore the book's Table VI rows (`Stairs`). The whole table, d20 results as percentiles: down 1 level 25% (1 in 20 has a door that closes egress, `DeadEndChance` 5); down 2 levels 5% (2 in 20, 10); down 3 levels 5% (3 in 20, 15); up 1 level 5%; up dead end 5% and down dead end 5% (each with a 1 in 6 chance of a chute, down 2 and down 1 levels); chimney up 1 level 5%; chimney up 2 levels 5%; chimney down 2 levels 5%; trap door down 1 level 15%; trap door down 2 levels 5%; up 1 then down 2 with a chamber at the end 15%. That is 100%; the table now has down 1 level 30%, up 1 level 10%, and trap door down 1 level 20%, and no dead-end or chimney-down rows. Needs a decision on how to represent the chute (a `ChuteLevels` field with the 1 in 6 chance as a named constant, or description text only).
- [X] T-CONCEAL [US2] `TreasureConcealment`: 76-100 is "in a secret room nearby" (the book's 25%), as the maintainer agreed; visible treasure would be a contents row or flag, not a blank entry.
- [ ] T-SIDE [US2] `SidePassages`: keep the curves folded into the 45 degrees ahead rows (and record the reason), or add curve results. Awaiting the maintainer's choice.
- [ ] T-CROSS [US2] `RiverCrossing` and `ChasmCrossing`: no obstacle row. The 2013 code (`Dungeon.cs`) already rolled a d4 for a river or chasm, with 1-3 (75%) bridged and 4 (25%) a boat or jumping place, and for a stream 2-4 bridged and 1 nothing. No comment or commit message says why. Awaiting the maintainer's decision: keep (and record the reason) or add the book's obstacle result (bridge 50%, boat or jump 25%, obstacle 25%).

## Phase 10: Special area sizes (commit 10) [US1] [US2] [US3]

**Goal**: `SpecialAreaGenerator` reads a `SpecialAreaSizeDataSelection` with a size and a roll-again flag.

**Independent test**: `SpecialAreaSizesTests`, `SpecialAreaGeneratorTests`, `SpecialAreaSizeDataSelectionTests`, and the IoC test pass.

### Tests first

- [ ] T080 [P] [US2] Add `SpecialAreaSizeDataSelectionTests`: defaults, `SectionCount`, `Map` both ways, roll again and not. Selection tests follow the conventions above (defaults, `SectionCount`, `Map` both ways, empty and boundary cases, joined with the selection's `Delimiter`). Add a shell; see them fail
- [ ] T081 [P] [US2] Rewrite the size cases of `SpecialAreaGeneratorTests.cs` (one size, roll again once, roll again many times, sizes accumulate); see them fail
- [ ] T082 [P] [US2] Rewrite `SpecialAreaSizesTests.cs` through `DataHelper.Parse`, and add the IoC resolution test; see them fail

### Implementation

- [ ] T083 [US2] Implement `SpecialAreaSizeDataSelection` and its indices; bind it
- [ ] T084 [US2] Change `SpecialAreaGenerator.cs` to read it, with no `size.Width > 0` roll-again test; the generator tests pass
- [ ] T085 [US2] Rewrite `SpecialAreaSizes.xml` with the script; the tables test passes
- [ ] T086 [US3] Verify; record the Coverage log row
- [ ] T087 [US3] Commit and stop: "Read special area sizes through SpecialAreaSizeDataSelection". Wait for the maintainer's review

## Phase 11: Caves (commit 11) [US1] [US2] [US3]

**Goal**: `CaveGenerator` reads a `CaveDataSelection` whose double cavern has named second-cavern fields; no content is read as a size.

**Independent test**: `CavesTests`, `CaveGeneratorTests`, `CaveDataSelectionTests`, and the IoC test pass.

### Tests first

- [ ] T088 [P] [US2] Add `CaveDataSelectionTests`: defaults, `SectionCount`, `Map` both ways, a single cave, a double cavern with and without a pool, a lake, roll dimensions. Selection tests follow the conventions above (defaults, `SectionCount`, `Map` both ways, empty and boundary cases, joined with the selection's `Delimiter`). Add a shell; see them fail
- [ ] T089 [P] [US2] Rewrite the double-cavern cases of `CaveGeneratorTests.cs` (second cavern dimensions and contents, the first cave's contents cleared, `DoubleCavern` removed from the description); see them fail
- [ ] T090 [P] [US2] Rewrite `Areas/Rooms/CavesTests.cs` through `DataHelper.Parse`, and add the IoC resolution test; see them fail

### Implementation

- [ ] T091 [US2] Implement `CaveDataSelection` and its indices; bind it
- [ ] T092 [US2] Change `CaveGenerator.cs` to read it, with no `Contents.Miscellaneous.First()` or `Skip(1)` as sizes; the generator tests pass
- [ ] T093 [US2] Rewrite `Caves.xml` with the script; the tables test passes
- [ ] T094 [US3] Verify; record the Coverage log row
- [ ] T095 [US3] Commit and stop: "Read cave rows through CaveDataSelection". Wait for the maintainer's review

## Phase 12: Release (commit 12) [US3]

- [ ] T096 [US3] Set `<Version>` to `6.1.0` and replace `<PackageReleaseNotes>` with notes for this release only in `DnDGen.DungeonGen/DnDGen.DungeonGen.csproj`
- [ ] T097 [US3] Run the SC-001 searches in [quickstart.md](quickstart.md); both must print nothing
- [ ] T098 [US3] Verify SC-004: final merged coverage is at least the baseline row, line and block
- [ ] T099 [US3] Rebuild, regenerate the public surface as in T005, and diff it against `public-surface-before.txt`; the only difference allowed is the one added constant `AreaTypeConstants.EntranceExit` (contracts/public-api.md)
- [ ] T100 [US3] Record the stress run time under **Stress log** as the "after" figure; no change beyond the ±10% noise (I.2.b)
- [ ] T101 [US3] Draft the PR description (250 words or fewer, from the actual diff against `main`, stating what was verified and what was not), titled `6.1.0: <summary>`, reviewer `cidthecoatrack`
- [ ] T102 [US3] Commit and stop: "6.1.0: release notes and version". Wait for the maintainer's go-ahead before pushing or opening the PR

## Dependencies & Execution Order

- Phase 1 first. Phases 2 to 11 are sequential (each commit lands green on the last); they
  share `SelectorsModule.cs`, `DataIndexConstants.cs`, and `SelectorModuleTests.cs`, so they are
  not parallel.
- Inside a phase, the tests-first tasks marked [P] touch different files and can run together; the
  implementation tasks follow in order.
- Phase 12 after Phase 11.

## Implementation Strategy

Phases 2 and 3 (traps, areas) remove the hand-rolled parsers (US2). Phases 4 to 11 repeat the pattern on
the lists and on each table whose length, width, or contents meant something else (FR-009), simplest
and most self-contained first; phase 5 (dungeon areas) is the one that changes how "how many" is read. Stop after each commit for review (FR-007).

## Coverage log

| Commit | Lines | Branches | Notes |
|---|---|---|---|
| Baseline (`main`, `ba5e3ea`) | 100% (821 of 821) | no branch data in the Cobertura report; blocks 100% (1,193 of 1,193) | The CI report (`dotnet-coverage merge`, Cobertura) carries no branch rates, so "branch" is held by block coverage, which is 100%. Both must stay 100% |

| Traps (commit 2) | 100% (858 of 858) | blocks 100%, 0 not covered | 374 unit, 22 IoC, 565 tables, 1 integration, 2 stress tests pass; public surface identical to the baseline snapshot |

| Areas (commit 3) | 100% (840 of 840) | blocks 100%, 0 not covered | 434 unit, 23 IoC, 565 tables, 1 integration, 2 stress tests pass; public surface identical; only the two list `Split('/')` calls remain |

| Lists (commit 4, redone with collection tables) | 100% (837 of 837) | blocks 100%, 0 not covered | 437 unit, 23 IoC, 577 tables, 1 integration, 2 stress tests pass; public surface identical; no `Split('/')` left in the generators or selectors |

| Dungeon areas (commit 5, redone with `Area.From`, tests reviewed) | 100% (849 of 849) | blocks 100%, 0 not covered | 439 unit, 25 IoC, 592 tables, 1 integration, 2 stress tests pass; public surface identical; mutating the loop bound fails 56 tests, and selecting once instead of per quantity fails the 3 per-quantity tests |

| Doors (commit 6) | 100% (880 of 880) | blocks 100%, 0 not covered | 489 unit, 26 IoC, 592 tables, 1 integration, 2 stress tests pass; public surface identical; six mutations of the door logic are each caught |

| Stairs (commit 7) | 100% (892 of 892) | blocks 100%, 0 not covered | 546 unit, 27 IoC, 592 tables, 1 integration, 2 stress tests pass; public surface identical; eleven mutations of the stairs logic caught, after adding the chimney-to-level-1 case; the twelfth (`>` to `>=` in the direction label) differs only for a level change of 0, which no row has, so it is left uncaught rather than pinning an unintended behaviour |

| Stairs, surface exit (commit 7 amendment) | 100% (895 of 895) | blocks 100%, 0 not covered | 544 unit, 27 IoC, 592 tables, 1 integration, 2 stress tests pass; public surface differs only by `AreaTypeConstants.EntranceExit`; nine mutations of the stairs logic caught |

| Contents (commit 8) | 100% (923 of 923) | blocks 100%, 0 not covered | 593 unit, 28 IoC, 592 tables, 1 integration, 2 stress tests pass; public surface differs only by `AreaTypeConstants.EntranceExit`; ten mutations of the contents logic caught |

| Exits (commit 9) | 100% (948 of 948) | blocks 100%, 0 not covered | 656 unit, 29 IoC, 592 tables, 1 integration, 2 stress tests pass; public surface differs only by `AreaTypeConstants.EntranceExit`; nine mutations of each exit generator caught; no `Width--` left |

| Features fix (after commit 9) | 100% (974 of 974) | blocks 100%, 0 not covered | 673 unit, 30 IoC, 596 tables, 1 integration, 2 stress tests pass; public surface differs only by `AreaTypeConstants.EntranceExit`; nine mutations of the contents generator caught |

**Per-tier line coverage** of `DnDGen.DungeonGen.dll` (821 lines), each tier on its own: unit 95.6%
(785), IoC 17.3% (142), tables 6.1% (50), integration 69.5% (571), stress 93.8% (770). Test counts:
330, 21, 565, 1, 2.

**Random-only lines** (T003): none found. Comparing line hits, every line the integration and stress
tiers reach is also reached by the unit, IoC, and tables tiers together, so merged coverage does
not depend on random generation.

## Stress log

| Run | Before (`main`) | After (6.1.0) |
|---|---|---|
| Stress tests (2 tests, Debug configuration) | 2 s (7 s with build and coverage start-up) | |
