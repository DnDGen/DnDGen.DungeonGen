# Feature Specification: Read Tables Through Infrastructure's Data Selectors, With Area and Trap Rows as Selections

**Feature Branch**: `infrastructure-selections`

**Created**: 2026-12-14

**Status**: Draft, clarified 2026-12-14

**Input**: "Update Infrastructure: use the new TypeAndAmount selectors and Data selectors"
([#42](https://github.com/DnDGen/DnDGen.DungeonGen/issues/42)).

DnDGen.Infrastructure 8 reads structured table rows for its consumers. A `DataSelection<T>`
subclass maps one `@`-separated entry to a typed object, and `IPercentileDataSelector<T>` returns
those objects from a percentile table (`ICollectionDataSelector<T>` does the same for collection
tables). TreasureGen, CreatureGen, CharacterGen (17.0.0) and EncounterGen (7.0.0, spec 001) have
all moved to them and deleted their hand-rolled parsing. DungeonGen already references
Infrastructure 8.0.1, but still parses its rows by hand. Doing the same as the others is I.1
(emulate what exists across DnDGen) and III.1.b (replace outdated patterns with the agreed ones).

DungeonGen parses three kinds of row by hand today:

- **Area rows.** `AreaPercentileSelector` takes a row such as `Cave(Double cavern)[80/90/Pool]{35x50}`
  apart by scanning for `(`, `[`, `{`, `x`, and `/`, and rolls the two dimensions. 133 rows in 13
  tables are read this way: `Caves`, `Chambers`, `DoorTypes`, `Halls`, `Rooms`, `SpecialHall`,
  `Stairs`, `Contents`, `SpecialAreaSizes`, `DungeonAreaFromDoor`, `DungeonAreaFromHall`,
  `ChamberExits`, and `RoomExits`.
- **Trap rows.** `TrapGenerator` reads its three tables (`LowLevelTraps`, `MidLevelTraps`,
  `HighLevelTraps`, 105 rows) through the same area encoding, and so reuses its fields for
  something else: the trap's challenge rating is the single `Contents.Miscellaneous` entry
  (`[1]`), its search DC is the area's length, and its disable device DC is the area's width
  (`{20x20}`).
- **`/`-joined lists.** `Lakes` and `Pools` rows (`Lake/Encounter`, `Pool/Treasure`) are split on
  `/` by `CaveGenerator` and `DomainPoolGenerator`.
- **Dimensions that are not dimensions.** The area encoding's length and width, and its contents,
  carry other meanings in most of the tables that use it (found by reading the generators on
  2026-12-14; the traps above are one case). Only `Halls`, `Rooms`, `Chambers`, `SpecialHall`,
  and the single caves use them as a length and a width.

| Table(s) | Rows | `Length` is | `Width` is | Read by |
|---|---|---|---|---|
| `DungeonAreaFromDoor`, `DungeonAreaFromHall` | 15 | the area's length (`30`; read only for pass-through halls) | how many of the type to generate (`1d3` doors); `0` for types with no specific generator | `DungeonGenerator` |
| `DoorTypes` | 34 | the "Stuck" Break DC; on `Special` rows, a DC bonus | the "Locked" Break DC; on `Special` rows, the bonus for non-wooden doors | `DoorGenerator` |
| `Stairs` | 9 | levels down (negative is up) | percent chance of a dead end | `StairsGenerator` |
| `Contents` | 16 | how many minor features (a roll) | how many major features (a roll) | `DomainContentsGenerator` |
| `RoomExits`, `ChamberExits` | 14 | the area size above which one more exit is added | how many exits (a roll) | `RoomExitGenerator`, `ChamberExitGenerator` |
| `SpecialAreaSizes` | 7 | the size | an amount to add, and non-zero means roll again | `SpecialAreaGenerator` |
| `Caves` | 8 | the length | the width; and on double caverns the first two contents are the second cavern's length and width | `CaveGenerator` |

## Clarifications

### Session 2026-12-15 (amendment)

- Q: Stairs and chimneys that would go above level 1: dead end, or a way out? → A: A way out, and the
  release becomes **6.1.0** (maintainer is the table designer and approved a MINOR). This adds one
  public constant, `AreaTypeConstants.EntranceExit` (`"Entrance/Exit"`), so "Public API unchanged"
  below applies to everything else. Stairs (and a chimney, which also keeps the hall) that reach
  level 0 or above return an `Entrance/Exit` area described `Up to the surface` instead of a dead
  end. The dead end remains for the dead-end chance.

### Session 2026-12-14

- Q: Does the public API change? → A: No (not asked: it follows from the DnDGen constitution, which
  makes internal changes a PATCH). Unchanged. `Area`, `Trap`, `Contents`, and every `*Constants` class keep
  their members and values. The tables are undocumented embedded resources and the selectors are
  `internal`, so the change is invisible to a consumer. A PATCH release (6.0.1) per the DnDGen
  constitution ("internal changes").
- Q: Should a trap row become its own selection instead of staying in the area format? → A: Yes
  (confirmed 2026-12-14). A trap row is `Name@descriptions@CR@SearchDC@DisableDeviceDC`, in its own
  selection. Same values, same table names, no public change. All 105 trap rows have whole-number
  DCs, so nothing is rolled.
- Q: Should the other repurposed uses of length, width, and contents be fixed in this change? → A:
  Yes, added to this pull request (confirmed 2026-12-14). Each meaning gets its own selection, with
  named fields, so no selection reuses a field for something else. `AreaDataSelection` stays, for the
  tables where length and width are a length and a width.
- Q: How should the dungeon-area tables (`DungeonAreaFromDoor`, `DungeonAreaFromHall`) read "how many"?
  → A: Each row is a descriptor and a quantity, `Descriptor@Roll`, read through
  `IPercentileTypeAndAmountSelector` (which rolls the quantity). The descriptor is a plain name
  (`Hall, straight ahead`, `Door`) that keys an `AreaDataSelection` in a new collection table, as
  EncounterGen keys `CreatureData` by creature name. No new selection type (confirmed 2026-12-14).
- Q: Do the `30` lengths and `0` widths in those rows mean anything? → A: Yes, and they are kept as
  they are. A length of `30` is how long that stretch is (read for pass-through halls, and a
  description of the stretch where the generator makes its own). A width of `0` means "the same width
  as before"; a width means a new hall or a changed width. In an `AreaDataSelection`, `0` is
  "unspecified", not a measurement.
- Q: How should the lists in `Lakes` and `Pools` be read? → A: As collections (decided in review,
  2026-12-14; first answered as a selection with one `|` list, which was only a collection in
  disguise). The percentile table returns a plain key (`Lake and encounter`, `None`) and a collection
  table (`LakeContents`, `PoolContents`) holds that key's list, read through `ICollectionSelector`.
  A selection is for a row with several fields; a row that is only a list is a collection. The `/`
  encoding goes, and the "nothing" rows are the key `None`, whose collection is empty.
- Q: One pull request with a commit per model, or a pull request per model? → A: One pull request,
  one commit per model (trap, area, list; traps first because `TrapGenerator` reads its tables
  through the area selector), work paused after each commit for the maintainer's
  review, one release, 6.0.1 (confirmed 2026-12-14).

### Background to the questions

- **Public API (Q1)**: The only public types are `IDungeonGenerator`, `DungeonGenModuleLoader`,
  `Area`, `Contents`, `DungeonTreasure`, `Pool`, `Trap`, and the constants classes. `Area.Type`,
  `Descriptions`, `Contents`, `Length`, and `Width` are what the area rows map to today.
- **Traps (Q2)**: `Trap` already has `Name`, `Descriptions`, `ChallengeRating`, `SearchDC`, and
  `DisableDeviceDC`. Only the table encoding squeezes them into an area's shape.
- **Lists (Q3)**: No table contains `@` or `|` as data today (checked across every embedded XML
  table on 2026-12-14), so the default separator and `|` are both free.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Consumers generate the same dungeons (Priority: P1)

As a consumer, I expect dungeons to be generated as before: the same areas, halls, rooms, caves,
chambers, doors, exits, stairs, traps, pools, and lakes, with the same descriptions, contents, and
dimensions, from the same dice rolls. There is no difference a consumer can see.

**Why this priority**: The change is internal. Any difference a consumer can see is a defect.

**Independent Test**: The integration and stress tests pass unchanged. Every value the code read
before the change is still asserted by a tables test, read through the new selection types.

**Acceptance Scenarios**:

1. **Given** a dungeon level and encounter specifications, **When** a dungeon is generated from a
   door or from a hall, **Then** it satisfies every assertion the integration and stress tests make
   today.
2. **Given** any table this change rewrites, **When** its tables test runs, **Then** every
   percentile range still maps to the same values (type, descriptions, contents, length and width
   rolls, trap challenge rating and DCs, list entries).

---

### User Story 2 - A maintainer reads every structured row one way (Priority: P1)

As the maintainer, I expect DungeonGen to read structured rows the way TreasureGen, CreatureGen,
CharacterGen, and EncounterGen do. Each row shape is an internal `XDataSelection` in
`Selectors/Selections`, read through `IPercentileDataSelector<T>`.

**Why this priority**: This is what #42 asks for, and it lets a change to one DnDGen library be
repeated in the others.

**Independent Test**: No hand-rolled selection, delimiter scan (`IndexOf('(')` and the like), or
`/`-split of a row remains, and no selection holds a value under a name that means something else
(no `Width` that is a count, no contents that are sizes). Each new selection type has unit tests for
its defaults, section count, and `Map` in both directions.

**Acceptance Scenarios**:

1. **Given** the source, **When** it is searched, **Then** the delimiter scanning in
   `AreaPercentileSelector`, the `Split('/')` in `CaveGenerator` and `DomainPoolGenerator`, and
   `TrapGenerator`'s reuse of an area's length, width, and contents for a trap's DCs and challenge
   rating are gone.
2. **Given** a new `XDataSelection`, **When** the kernel is loaded, **Then**
   `IPercentileDataSelector<XDataSelection>` resolves, bound with `Kernel.BindDataSelection<X>()`.

---

### User Story 3 - Each step lands green (Priority: P2)

As the maintainer, I expect the work split by model (areas, traps, lists), so each part can be
reviewed and reverted on its own. Coverage must not drop at any step (II.2.c (DungeonGen)).

**Independent Test**: After each model's commit, the full test suite passes and merged coverage is
at least the baseline.

---

### Edge Cases

- **Rolled dimensions**: Length and width are rolls (`1d12*5+250`, `1d6-2`) as well as numbers,
  and the roll's own text contains `x`, `*`, `+`, and `-`. They stay rolls in the selection and are
  rolled with `Dice` once per read, as `AreaPercentileSelector` does today. A row with no
  dimensions reads as 0 by 0.
- **Empty sections**: Rows with no type (`Contents`: `[Encounter]`), no descriptions, no contents,
  or no dimensions keep exactly `SectionCount` sections, or `DataHelper` throws. The "nothing" rows
  of `Lakes` and `Pools` are the key `None`, whose collection is empty (an empty collection is a
  collection with only a name).
- **List order and repeats**: Contents like `[60/60]` and `[80/90/Pool]` (double caverns) keep their
  order and duplicates.
- **Trap challenge rating**: Today `Convert.ToInt32` of the lone `Contents.Miscellaneous` entry. A
  trap's challenge rating, search DC, and disable device DC stay integers in the generated `Trap`.
  All 105 rows have whole-number DCs (`{20x20}`), so the DCs are plain integers in the selection and
  nothing is rolled.
- **Placeholders and rolls inside plain rows**: `ALIGNMENT`, `DESTINATION`, and dice expressions
  in `MagicPoolPowers` and `AdditionalGalleryStairs` are replaced by the generators after the
  read. They stay as they are.
- **Separators**: Descriptions contain `/`, `,`, `(`, `)`, and `'` (for example
  `Mechanical/proximity trigger/manual reset/DC 20 Reflex save avoids/10' deep, 1d6 fall damage`).
  Only `@` and `|` are structural afterwards.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Each multi-field row MUST be read through an internal `DataSelection<T>` subclass in
  `DnDGen.DungeonGen/Selectors/Selections`, with a defaulting constructor, static `Map` overloads,
  and section positions in a `DataIndexConstants`, as in CharacterGen, TreasureGen, CreatureGen,
  and EncounterGen.
- **FR-002**: Area rows MUST be read through `IPercentileDataSelector<AreaDataSelection>` (type,
  descriptions, contents, length roll, width roll), and `AreaPercentileSelector`'s delimiter
  scanning MUST be removed. Rolling the dimensions MAY stay in a selector that returns `Area`.
- **FR-003**: Trap rows MUST be read through their own selection (name, descriptions, challenge
  rating, search DC, disable device DC), and `TrapGenerator` MUST NOT read a trap's values from an
  area's length, width, or contents.
- **FR-004**: Lists inside a row with other fields (the descriptions and contents of an area or trap)
  MUST be `|`-joined sections. A table whose rows are only a list (`Lakes`, `Pools`) MUST return a
  plain key from the percentile table and keep the list in a collection table, and
  `CaveGenerator`'s and `DomainPoolGenerator`'s `Split('/')` MUST be removed.
- **FR-009**: A table's rows MUST NOT reuse a field for another meaning. Each meaning in the table
  above MUST be its own named field of its own selection: dungeon areas (a descriptor and a quantity,
  FR-010), doors, stairs, area contents (feature counts), exits, special area sizes, and caves
  (double-cavern second cavern).
- **FR-010**: `DungeonAreaFromDoor` and `DungeonAreaFromHall` rows MUST be `Descriptor@Roll`, read
  through `IPercentileTypeAndAmountSelector`, and each descriptor MUST key one `AreaDataSelection` in
  a new collection table, read through `ICollectionDataSelector<AreaDataSelection>`. Descriptors are
  plain names. Every descriptor a row uses MUST have an entry.
- **FR-011**: A length of `30` and a width of `0` MUST keep their meaning and values wherever they
  are now (Clarifications).
- **FR-005**: Every rewritten table MUST hold the same values as before, as its tables test
  asserts. Tables tests MUST build expected entries with `DataHelper.Parse(new XDataSelection{...})`
  in place of `AreaPercentile(...)`'s string assembly.
- **FR-006**: Each new selection type MUST be bound in `SelectorsModule` with `BindDataSelection`,
  and the IoC tests MUST assert that it resolves.
- **FR-007**: The change MUST be one pull request with one commit per model, and work MUST pause
  after each commit for the maintainer's review.
- **FR-008**: The change MUST be released as 6.1.0 (a MINOR: the public constant
  `AreaTypeConstants.EntranceExit` is added; no default or minimum dependency changes), titled
  `6.1.0: <summary>`, and `<PackageReleaseNotes>` MUST cover it. The README MUST be updated if, and
  only if, a public type or member changes.

### Key Entities: the hand-rolled models and their blast radius

Counts are from `DnDGen.DungeonGen.csproj` and the test projects on `main` at `ba5e3ea`.

| # | Model today | Replacement | Tables | Source touched | Tests touched |
|---|---|---|---|---|---|
| 1 | Area string `Type(d/d)[c/c]{LxW}`, scanned by `AreaPercentileSelector` | `AreaDataSelection` (`Type@d\|d@c\|c@L@W`) via `IPercentileDataSelector<T>` | 13 tables, 133 rows | `AreaPercentileSelector`, `IAreaPercentileSelector`, `SelectorsModule`, `DungeonGenerator` and the area generators that call it | `AreaPercentileSelectorTests`, `AreaPercentileTests` and the 13 tables tests, `SelectorModuleTests`, generator unit tests |
| 2 | Trap as an area: challenge rating in `Contents`, DCs as dimensions | `TrapDataSelection` (`Name@d\|d@CR@SearchDC@DisableDeviceDC`) via `IPercentileDataSelector<T>` | `LowLevelTraps`, `MidLevelTraps`, `HighLevelTraps`, 105 rows | `TrapGenerator` | the three traps tables tests, `TrapGeneratorTests` |
| 3 | `/`-joined lists split by `CaveGenerator` and `DomainPoolGenerator` | a plain key from the percentile table, and a collection table of lists read through `ICollectionSelector` | `Lakes`, `Pools` (5 rows each) | `CaveGenerator`, `DomainPoolGenerator` | `LakesTests`, `PoolsTests`, `CaveGeneratorTests`, `DomainPoolGeneratorTests` |

| 4 | Dungeon area rows (`Type{LxW}` with `W` a count) | `TypeAndAmountDataSelection` (`Descriptor@Roll`) and a descriptor table of `AreaDataSelection` | `DungeonAreaFromDoor`, `DungeonAreaFromHall` (15 rows), new descriptor table (14 entries) | `DungeonGenerator` | `DungeonAreaFromDoorTests`, `DungeonAreaFromHallTests`, new descriptor tests, `DungeonGeneratorTests` |
| 5 | Door rows (DCs as length and width; `Special` rows as bonuses) | `DoorDataSelection` | `DoorTypes` (34 rows) | `DoorGenerator` | `DoorTypesTests`, `DoorGeneratorTests` |
| 6 | Stairs rows (levels and chance as length and width; chamber as contents) | `StairsDataSelection` | `Stairs` (9 rows) | `StairsGenerator` | `StairsTests`, `StairsGeneratorTests` |
| 7 | Area contents rows (feature counts as length and width) | `AreaContentsDataSelection` | `Contents` (16 rows) | `DomainContentsGenerator` | `ContentsTests`, `DomainContentsGeneratorTests` |
| 8 | Exit rows (size threshold and count as length and width) | `ExitDataSelection` | `RoomExits`, `ChamberExits` (14 rows) | `RoomExitGenerator`, `ChamberExitGenerator` | the two exits tests, the two generators' tests |
| 9 | Special size rows (size and "roll again" as length and width) | `SpecialAreaSizeDataSelection` | `SpecialAreaSizes` (7 rows) | `SpecialAreaGenerator` | `SpecialAreaSizesTests`, `SpecialAreaGeneratorTests` |
| 10 | Cave rows (second cavern's size as the first two contents) | `CaveDataSelection` | `Caves` (8 rows) | `CaveGenerator` | `CavesTests`, `CaveGeneratorTests` |

Models 1 to 3 are the area, trap, and list models of the first three commits (`AreaDataSelection`
for the tables whose length and width are real: `Halls`, `Rooms`, `Chambers`, `SpecialHall`, and
the descriptor entries).

Not in scope: plain string percentile tables (`MajorFeatures`, `MinorFeatures`, `Turns`,
`SidePassages`, `DoorLocations`, `ExitLocation`, `ExitDirection`, `SpecialAreaShapes`, the stairs
and crossing tables, `Treasure*`, and the `MagicPool*` tables), which stay on `IPercentileSelector`
as CharacterGen kept its plain collections. There are no name-to-roll tables, so
`IPercentileTypeAndAmountSelector` has nothing to read. Also out of scope: the README's coverage of
the full public API and the theme song (#55), which are their own changes (III.3).

## Success Criteria *(mandatory)*

- **SC-001**: No hand-rolled row parsing remains: no delimiter scan of a row, no `/`-split list,
  and no value read from an area's dimensions or contents that means something else (no door DC, stair
  level, feature count, exit count, special size, trap value, or second-cavern size, and no `Width`
  used as a count).
- **SC-002**: Every integration and stress test passes, unchanged apart from the tables tests'
  expected-row construction.
- **SC-003**: Every value the code read before the change is still asserted by a tables test
  afterwards, with no value dropped.
- **SC-004**: Merged line and branch coverage of `DnDGen.DungeonGen.dll` is at least its value
  before the change (II.2.c (DungeonGen)).

## Assumptions

- Infrastructure 8.0.1, already referenced, has everything this change needs
  (`IPercentileDataSelector<T>`, `DataHelper`, `BindDataSelection`).
- The SC-004 baseline is measured with `CodeCoverage.runsettings`, before the first model's commit.
- 6.0.0 is released (2026-12-11), so the next release is 6.1.0 (it was 6.0.1 until the `Entrance/Exit` area type was added, 2026-12-15).
- No package in the pipeline changes: no new dependency and no major version raised.
