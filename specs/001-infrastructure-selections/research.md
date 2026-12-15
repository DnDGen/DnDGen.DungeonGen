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
  `@@@0@0`. The `Lakes` and `Pools` "nothing" rows are the key `None`, whose collection is empty.

## R4a: Lists are collections, not selections (review, 2026-12-14)

- **Decision**: `Lakes` and `Pools` rows are plain keys, and the lists live in collection tables
  `LakeContents` and `PoolContents`, read through `ICollectionSelector`.
- **Rationale**: A `ContentsDataSelection` with a single list section was a collection by another name.
  The tables are percentile tables (the probabilities matter), so they cannot simply become
  collections; the percentile row returns the key and the collection holds the list, as the
  descriptor table does in R10. Checked: Infrastructure supports an empty collection (a name with no
  entries), keeps entry order, and `SelectFrom` throws for an unknown key; the tables test checks
  the keys are exactly those the percentile table uses.
- **Alternatives**: Moving the tables to collection tables (loses the probabilities); keeping the
  list-only selection (reviewed and rejected).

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
  `TrapGeneratorTests`, `CaveGeneratorTests`, `PoolGeneratorTests`, and one test file per new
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

## R9: Scope extended to every repurposed field (2026-12-14)

- **Decision**: Fix every table whose length, width, or contents mean something else (spec,
  Clarifications and the table in the introduction), in this pull request, one commit per model.
- **Rationale**: Found by reading the generators after the area commit. `AreaDataSelection` mirrors
  today's values, so it carried the confusion forward under neutral names. The maintainer decided to
  fix it here. Each fix is data-model only: the same values, read under named fields.
- **Alternatives**: One issue and follow-up pull requests, one per model. Rejected by the maintainer;
  it would also leave `AreaDataSelection` documenting fields it should not have.

## R10: Dungeon areas read a descriptor and a quantity

- **Superseded (2026-12-16)**: the quantity was only ever `1` once the door count moved into the
  generator (the book's repeated check), so the rows no longer need a quantity, and without it a
  descriptor is only a name for an area. The two tables now hold `AreaDataSelection` rows directly (as
  the other area tables do), the `AreaDescriptors` table is gone, and `DungeonGenerator` reads an `Area`
  from `IAreaPercentileSelector` (no descriptor selector, no `Dice`). The rest of this section describes
  the first design.
- **Decision**: `DungeonAreaFromDoor` and `DungeonAreaFromHall` rows are `Descriptor@Roll`, read
  through `IPercentileTypeAndAmountSelector`. The descriptor keys an `AreaDataSelection` in a new
  collection table, read through `ICollectionDataSelector<AreaDataSelection>.SelectOneFrom`.
  Descriptors are plain names. The quantity of a type with no specific generator is `1`
  (`DungeonGenerator` ignores it for them, so nothing a consumer sees changes).
- **Rationale**: The quantity is a roll (`1d3` doors), and the whole row is a type and an amount, so
  Infrastructure rolls it (`PercentileTypeAndAmountSelector`). It is EncounterGen's pattern: a name
  keys the data. A flat selection of its own was the alternative; it needed a new type and a name
  that is hard to tell from `AreaDataSelection`. A nested type-and-amount plus area selection was
  rejected: it duplicates the type, carries a dead width, and nothing rolls a nested amount.
- **Mapping (decided in review)**: no mapper or dungeon-area selector class. `Area` has an internal
  static factory, `Area.From(AreaDataSelection selection, Dice dice)`, which builds a new `Area` and
  rolls the dimensions. It is the pattern CreatureGen and TreasureGen already use (`Attack.From`,
  `Feat.From`, `Damage.From`), so I.1 settles factory-on-the-model over a method on the selection. A
  `*Mapper` class would also share a name with Infrastructure's mappers. `AreaPercentileSelector` is
  built with a `Dice` and calls the factory. `DungeonGenerator` reads the type and amount from
  `IPercentileTypeAndAmountSelector`, and then for each of the quantity it selects the
  `AreaDataSelection` again from the descriptor table (`ICollectionDataSelector<AreaDataSelection>`)
  and builds the `Area` with `Area.From(selection, dice)`, so any rolled value in the selection is
  rolled independently for each. Each area then goes to its specific generator, the new-hall rule, or
  is returned as it is.
- **Quantity for every type**: the quantity now applies to types with no specific generator too
  (before, `DungeonGenerator` returned one area whatever the width said). No row needs it today,
  because those rows are `1`.
- **Can the selection hold rolls?**: Yes. `Length` and `Width` are rolls, and today `Caves`
  (`1d12*5+250`), `Contents` (`1d6-2`), and the exits (`1d4`) use them. `Halls`, `Rooms`, `Chambers`,
  `SpecialHall`, and the descriptors do not, so per-quantity rolling changes no output today.
- **Descriptors (14)**: `Parallel passage`, `Hall, straight ahead`, `Hall, 45 degrees left`,
  `Hall, 45 degrees right`, `Room`, `Chamber` (in both tables), `Hall`, `Door`, `Side passage`,
  `Turn`, `Stairs`, `Dead end`, `General, trap`, `General, encounter`.
- **Meaning kept**: a length of `30` is how long the stretch is, and a width of `0` means "the same
  width as before" (spec, Clarifications). Both stay as they are in the entries.

## R11: Doors

- **Decision (maintainer, 2026-12-15)**: one `DoorDataSelection` and one table. `DoorTypes` keeps its 34
  rows and percentile ranges. The selection has eight named fields: `Descriptions`, `HasTrap` (was
  contents `Trap`), `StuckDC` (was length), `LockedDC` (was width), `IsSpecial` (was type `Special`),
  `DcBonus` (the slides rows' length), `WoodenMagicReinforcementDc` and `NonWoodenMagicReinforcementDc` (the reinforced
  row's length and width).
- **Rationale**: Each field has a single meaning, which is what the repurposing fix is about. The
  alternatives were two selections in two tables (cleaner rows, a table split) and descriptor keys
  (no reuse among 30 mostly unique doors). The maintainer clarified that the problem with
  `AreaDataSelection` was fields reused for other meanings, not fields a row leaves empty.
- **Behaviour**: a special door means keep rolling until a non-special door, then modify that
  door, and only a DC the door has (above 0) is changed. **Special doors stack** (changed from
  "ignore every special door after the first", at the maintainer's request): every special door
  rolled is applied, and each one counts every time it is rolled (a repeat lists its description
  again and adds its bonus again), leaving the DM to interpret the descriptions. A magic
  reinforcement is a set DC, not a bonus: if any special door has one for the door's material
  (wooden if the door's own descriptions contain `Wooden`), the DC is the highest of them and no
  bonuses are added, since stacked bonuses are very unlikely to exceed it. Otherwise every
  `DcBonus` is added, in any order.
  "Reinforced" is no longer found by comparing a description string: it is the row with the
  `WoodenMagicReinforcementDc`/`NonWoodenMagicReinforcementDc` values.
- **Found on the way**: `DoorGeneratorTests` had two tests without a `[Test]` attribute
  (`GetMagicallyReinforcedSpecialWoodenDoor`, `...NonWoodenDoor`), so they never ran. They are real
  tests now, and a mutation check found that the old tests could not tell a re-roll loop from a
  single re-roll, so a test with several consecutive special doors was added.

## R12: Stairs

- **Decision**: `StairsDataSelection` with `Descriptions` (`Chimney`, `Trap door`), `HasChamber` (was
  contents `Chamber`), `LevelChange` (was length; negative is up), and `DeadEndChance` (was width,
  a percent).
- **Behaviour kept**: chimneys and trap doors also let the hall continue; stairs that would end above
  level 1 stay as they were until the amendment below; a chamber suppresses the dead-end roll.
- **Restored (2026-12-15)**: the conversion to percentiles had lost the book's "up dead end", "down dead end"
  (each with a 1 in 6 chance of a chute) and "chimney down 2 levels" rows (the 2013 code had them), and
  gave "down 1 level", "up 1 level", and "trap door down 1 level" 5% too much each. The 3.5 DMG has no
  stairs table (only descriptive text), so the 1979 table is the source. The table is the book's again, with
  `ChuteLevels` added to the selection. The generator builds a new `Area` for the stairs instead of reusing the selected
  one and zeroing its length and width.
- **Amended (2026-12-15, maintainer)**: stairs that would end at level 0 or above are no longer a dead
  end: they are an `Entrance/Exit` area (new public `AreaTypeConstants.EntranceExit`) described `Up to
  the surface`, and a chimney does the same after its continuing hall (a trap door goes down, so it
  never does). The chamber is dropped there, as before. This is a behaviour change, so the release
  is 6.1.0. The dead-end chance now rolls `AsTrueOrFalse(DeadEndChance + 1)` (true means the hall
  continues): the integer overload is exact, while the `double` overload with `chance / 100d` is off
  by one for 29, 57 and 58.

## R13: Area contents

- **Decision**: `AreaContentsDataSelection` with `Contents` (a list of `Encounter`, `Treasure`,
  `Trap`), `MinorFeatureQuantity` and `MajorFeatureQuantity` (rolls, was length and width).
- **Decided (Phase 8)**: `ContentsGenerator` rolls them. It takes `Dice`, reads the selection,
  rolls `MinorFeatureQuantity` then `MajorFeatureQuantity` once each per `Generate` call (each call
  is a fresh read, so a repeat call re-rolls), and builds a new `Contents` instead of editing the
  selected `Area`. A roll of 0 or less adds no features. Treasure is generated when the row's own
  contents include `Treasure`, not when a feature happens to be named `Treasure` (no feature row
  is, so the real behaviour is the same).
- **Amended (2026-12-15, source of truth is the maintainer's 3.5 DMG PDF)**: Table 3-18 says
  "Features: roll 1d4 minor features (01-40), 1d4 major features (41-80), or both (81-100)", which the
  2013 code rolled as a d10 (1-4, 5-8, 9-10). The 2016 table instead put `1d6-2` and `1d8-4` on each
  row (commit 262e8de, "So close"), which is "1d4, two thirds of the time" minor and "1d4, half the
  time" major, independently, so a third of the "features" rows had none and the odds were 67% and
  50% rather than 60% and 60%. That was a defect, not a choice. Features are now a flag on the
  contents row (`HasFeatures`), and a three-row `FeatureQuantities` table
  (`FeatureQuantityDataSelection`) gives the DMG's 40/40/20 split. `AreaContentsDataSelection` has two
  fields, `Contents` and `HasFeatures`.
- **Found on the way**: the stairs commit left the integration tier's `AreaAsserter` unaware of
  `Entrance/Exit`, which failed a random run (stairs up from level 1); fixed in its own commit.

## R14: Exits

- **Decision**: `ExitDataSelection` with `Type` (`Door` or `Hall`), `AreaSizeThreshold` (was length:
  an area bigger than this gets one more exit; `0` means never) and `Quantity` (a roll, was width).
  `RoomExits` and `ChamberExits` have the same shape.
- **Built (Phase 9)**: both generators take `Dice`, roll `Quantity` once per `Generate` call, and add
  the extra exit for a big area as a local `quantity++` (no field is changed). The two generators
  stay separate classes that differ only in their table (two copies, below the rule of three). The
  boundary was untested before: an area exactly equal to the threshold gets no extra exit.

## R15: Special area sizes and caves

- **Built (Phase 11)**: `CaveDataSelection` has `HasSecondCavern` (a bool, like `HasChamber`) in place of the
  `Double cavern` description, so no row needs a marker description that the generator strips, and no
  `Descriptions` field. `CaveGenerator` rolls each cavern's length and width itself (it takes `Dice`) and reads
  the second cavern from named fields, with no `Contents.Miscellaneous.First()` or `Skip(1)`.

- **Built (Phase 10)**: `SpecialAreaSizeDataSelection` (`Size`, `RollAgain`) is bound and read by
  `SpecialAreaGenerator` through `IPercentileDataSelector`; the last row is `2000@True`. **Repeating**:
  Table V.B says "roll again and add result to 9-10 above (if another 15-20 repeat the process, doubling
  9-10 above, and so on)". The maintainer reads "repeat the process" as doing the stated step again, which
  only adds, so every 15-20 adds the 2,000 and the size that ends the rolling is added last; "doubling"
  describes two 2,000s, not a multiplier. The 2013 code did the same. A first attempt multiplied the base
  (2,000, 4,000, 8,000), which the wording does not clearly ask for; it was replaced the same day.
- **Decision**: `SpecialAreaSizeDataSelection` with `Size` (was length) and `RollAgain` (was
  "width greater than zero"; that row's `2000` is added to the size, so it becomes `Size` 2000 and
  `RollAgain` true). `CaveDataSelection` with `Descriptions`, `Contents`, `Length`, `Width`, and for
  a double cavern the second cavern's `Length`, `Width`, and `Contents` (was the first two items and
  the rest of the contents), so `DescriptionConstants.DoubleCavern` as a description stays what it
  is today and the generator reads named fields.

## R17: Tables checked against the 3.5 DMG (maintainer's PDF is the source of truth)

- **Rule (maintainer, 2026-12-15)**: a table cites its book, table, and page in its table test. Anything
  uncited is assumed to be invented by the maintainers. A note (`//INFO:`) is only needed where a
  cited table was deliberately changed.
- **Matches the book**: `DoorTypes` (Table 3-17), `Contents` (Table 3-18), all 200 `MinorFeatures` and
  `MajorFeatures` entries (Tables 3-12 and 3-11, reworded to read naturally), and all 105 trap ranges and
  challenge ratings (Tables 3-19 to 3-21). The Poisoned Arrow Trap is a sample trap but is not in
  Table 3-19, so it is correctly absent.
- **Fixed**: the CR 1 camouflaged pit trap's DCs; the feature quantities (see R13); the Deeper Pit Trap
  (Reflex DC 15, hidden switch bypass Search DC 25); the Scything Blade and Wall Blade traps (reset
  automatically); the Ceiling Pendulum (timed trigger, 1d12+8 damage); trap names restored to the
  book's ("Poison dart trap", "Poison needle trap", "Spiked pit trap (80 ft.)", "Glyph of warding
  (blast)", "Wide-mouth..."); and spell names capitalized as proper nouns (Melf's, Evard's).
- **Intentional** (noted in the trap table tests): "Razor-wire across area" ("hallway" in the book,
  because the trap may be in a room); and "Touchable surface smeared with contact poison / covered in
  dragon bile" for the book's doorknob, drawer handle, and lock, because the trap might be on
  something else, such as a sack (commits d941ce8, "Bug #2", 2016-03-30, and 292a164, 2016-09-23).
- **Open**: bypass information (hidden switch or lock, with its DCs) is carried as a description string
  on nine traps in the book; structuring it would add fields to the public `Trap`.
