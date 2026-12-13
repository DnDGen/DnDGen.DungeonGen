# Research: Infrastructure Data Selections for Areas, Traps, and Lists

No `NEEDS CLARIFICATION` remained after the spec's clarifications. These are the plan-level
decisions, with what was checked on 2026-12-14.

## R1: `IPercentileDataSelector<T>` is available and bound by `BindDataSelection`

- **Decision**: Read every new selection through `IPercentileDataSelector<T>`, bound by
  `Kernel.BindDataSelection<T>()` in `SelectorsModule`.
- **Rationale**: `BindDataSelection` binds both `ICollectionDataSelector<T>` and
  `IPercentileDataSelector<T>`. The latter calls `IPercentileSelector.SelectFrom` and
  `DataHelper.Parse<T>`, which throws unless the row has exactly `SectionCount` sections. No other
  DnDGen library reads a percentile table through it yet (TreasureGen uses
  `IPercentileTypeAndAmountSelector`); DungeonGen's tables are all percentile tables, so it is the
  only fit.
- **Alternatives**: `ICollectionDataSelector<T>` needs collection tables, so it would mean
  rewriting the tables as collections and dropping the percentile ranges. Rejected.

## R2: Keep `IAreaPercentileSelector`, change what is behind it

- **Decision**: `AreaPercentileSelector` takes `IPercentileDataSelector<AreaDataSelection>` and
  `Dice`, maps the selection to `Area`, and rolls the length and width once per read.
- **Rationale**: 13 generator call sites and their unit tests mock `IAreaPercentileSelector`. Keeping
  it leaves them untouched (III.2: small changes), and the rolling stays where it is today.
- **Alternatives**: Delete the interface and have each generator read the selection and roll. 13
  call sites and tests change for no consumer benefit. Rejected.

## R3: Row grammars

- **Decision**: Separator `@`, list separator `|`. Area: `Type@d|d@c|c@LengthRoll@WidthRoll` (5
  sections). Trap: `Name@d|d@CR@SearchDC@DisableDeviceDC` (5). Contents: `c|c` (1). See
  [contracts/table-formats.md](contracts/table-formats.md).
- **Rationale**: Matches CharacterGen's and EncounterGen's grammar (spec Clarifications). No table
  contains `@` or `|` as data (checked over every embedded XML table), so no escaping is needed.
- **Dimensions**: Always present as rolls. A missing dimension is `0` (`{13x0}` becomes `13` and
  `0`; no dimensions becomes `0` and `0`), which `dice.Roll("0")` already handles as 0, matching
  today's early return of 0.

## R4: Converting the XML

- **Decision**: A one-off script (not committed) rewrites the XML from the old grammar to the new,
  asserting that every row parses and that old and new rows describe the same values. The tables
  tests, rewritten first, are the proof.
- **Rationale**: 248 rows by hand invites typos. The script's assertion plus the whole-row tables
  tests (II.2.a) catch any.
- **Empty rows**: The `Contents` table has one empty row (`<content></content>`), which becomes
  `@@@0@0`. `Lakes` and `Pools` have empty rows too, which stay empty and read as an empty list
  (`"".Split('@')` is one empty section, matching `ContentsDataSelection`'s `SectionCount` of 1).

## R5: Trap values

- **Decision**: `TrapDataSelection` holds `Name`, `Descriptions`, `ChallengeRating`, `SearchDC`,
  `DisableDeviceDC` as `int`s. `TrapGenerator` maps it to `Trap` with no rolling.
- **Rationale**: All 105 rows have whole-number DCs (checked), so nothing needs `Dice`. Today's
  `Convert.ToInt32(Contents.Miscellaneous.Single())` becomes a plain `Convert.ToInt32` of a
  section.
- **Alternatives**: Keep rolls in the selection for future use. YAGNI; every row is a whole number.

## R6: Double-cavern contents are preserved, not fixed

- **Decision**: `[60/60]` and `[80/90/Pool]` read as lists with order and duplicates kept
  (`60|60`, `80|90|Pool`).
- **Rationale**: `CaveGenerator` treats them as the contents of the double cavern's two halves.
  Whether those numeric strings are the right data model is behaviour, so out of scope (III.3).
  Noted for a later issue.

## R7: Which tests change

- **Unit**: `AreaPercentileSelectorTests` (mocks `IPercentileDataSelector<AreaDataSelection>`),
  `TrapGeneratorTests`, `CaveGeneratorTests`, `DomainPoolGeneratorTests`, and one test file per new
  selection. The other generator tests are untouched.
- **Tables**: `AreaPercentileTests` (the shared helper) builds its expected row with
  `DataHelper.Parse(new AreaDataSelection{...})`, so the 13 area tables tests need no edit. The 3
  trap tests get a `TrapPercentile` helper. `LakesTests` and `PoolsTests` change their expected
  strings.
- **IoC**: `SelectorModuleTests` asserts each `IPercentileDataSelector<T>` resolves.
- **Integration and stress**: unchanged.

## R8: Baseline and release

- **Decision**: Measure coverage and stress time on `main` first (commit 1, in `tasks.md`), as in
  EncounterGen. Release as 6.0.1.
- **Rationale**: 6.0.0 is released (2026-12-11). The constitution makes internal changes a PATCH.
  Coverage is measured with `CodeCoverage.runsettings` per project and merged with
  `dotnet-coverage merge -f cobertura`.
