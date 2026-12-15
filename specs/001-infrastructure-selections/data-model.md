# Data Model: Selections

All three are `internal`, in `DnDGen.DungeonGen/Selectors/Selections`, deriving from
`DataSelection<T>` with `Separator` `@` and list delimiter `|`. Section positions live in
`Tables/DataIndexConstants.cs`. Each has a defaulting constructor, static `Map` overloads in both
directions, and unit tests for defaults, `SectionCount`, and `Map` both ways.

## AreaDataSelection (`SectionCount` 5)

| Index | Field | Type | Notes |
|---|---|---|---|
| 0 | `Type` | string | Empty for contents-only rows (`Contents` table) |
| 1 | `Descriptions` | `IEnumerable<string>` | `\|`-joined; empty is an empty list |
| 2 | `Contents` | `IEnumerable<string>` | `\|`-joined; order and duplicates kept (R6) |
| 3 | `Length` | string | A roll (`1d12*5+250`) or whole number; `0` when absent |
| 4 | `Width` | string | A roll or whole number; `0` when absent |

Mapped to `Area` by `AreaPercentileSelector`: `Type`, `Descriptions`, `Contents.Miscellaneous`, and
`Length` and `Width` rolled with `Dice` once per read. After commits 5 to 11 it is used only where
length and width are real (`Halls`, `Rooms`, `Chambers`, `SpecialHall`, the descriptor entries). A
length of `30` is how long the stretch is; a width of `0` means "the same width as before"; `0`
means "unspecified", never a measurement.

## TrapDataSelection (`SectionCount` 5)

| Index | Field | Type | Notes |
|---|---|---|---|
| 0 | `Name` | string | |
| 1 | `Descriptions` | `IEnumerable<string>` | `\|`-joined |
| 2 | `ChallengeRating` | int | Was the lone `Contents` entry |
| 3 | `SearchDC` | int | Was the area length |
| 4 | `DisableDeviceDC` | int | Was the area width |

Mapped to `Trap` by `TrapGenerator`.

## Lake and pool contents (collection tables, no selection)

A selection with one list section is a collection, so `Lakes` and `Pools` percentile rows are plain
keys (`None`, `Lake`, `Lake and encounter`, `Enchanted lake`, `Enchanted lake and encounter`;
`None`, `Pool`, `Encounter`, `Encounter and treasure`, `Magic pool`), and the collection tables
`LakeContents` and `PoolContents` hold each key's list, in order, read through `ICollectionSelector`
by `CaveGenerator` and `PoolGenerator`. `None` is an empty collection.

## DungeonArea rows (`AreaDataSelection`)

`DungeonAreaFromDoor` and `DungeonAreaFromHall` rows are `AreaDataSelection` rows, like the other area
tables (`Hall@@@30@0`, `Door@@@0@0`, `Hall@Straight ahead@@30@0`). They were `Descriptor@Roll`, with a
descriptor table, to carry a quantity; every quantity became `1` once the generator repeated the door
check (T-DOOR), so the descriptor table (`AreaDescriptors`) and the quantity were removed (R10).

## DoorDataSelection (`SectionCount` 8)

One selection for the door rows and the four `Special` rows, chosen by the maintainer (R11). Every
field has one meaning, and a row sets only the fields its kind uses.

| Field | Type | Was |
|---|---|---|
| `Descriptions` | `IEnumerable<string>` | descriptions |
| `HasTrap` | bool | contents `Trap` |
| `StuckDC` | int | length of a door row |
| `LockedDC` | int | width of a door row |
| `IsSpecial` | bool | type `Special` |
| `DcBonus` | int | length of a slides row: added to a door's DCs |
| `WoodenMagicReinforcementDc` | int | length of the reinforced row: a wooden door's DCs become this |
| `NonWoodenMagicReinforcementDc` | int | width of the reinforced row: any other door's DCs become this |

`0` means none. Booleans are written `True` and `False`, as in EncounterGen.

## StairsDataSelection (`SectionCount` 5)

| Field | Type | Was |
|---|---|---|
| `Descriptions` | `IEnumerable<string>` | descriptions (`Chimney`, `Trap door`) |
| `HasChamber` | bool | contents `Chamber` |
| `LevelChange` | int | length (negative is up) |
| `DeadEndChance` | int | width (a percent) |
| `ChuteLevels` | int | (new) levels the chute from a dead end goes down (0 for none; a 1 in 6 chance, rolled when the dead end is made) |

## AreaContentsDataSelection (`SectionCount` 2)

| Field | Type | Was |
|---|---|---|
| `Contents` | `IEnumerable<string>` | contents |
| `HasFeatures` | bool | (new) the row had `1d6-2` and `1d8-4` feature rolls in length and width |

## FeatureQuantityDataSelection (`SectionCount` 2)

| Field | Type | Was |
|---|---|---|
| `MinorFeatureQuantity` | string (a roll) | (new table, DMG Table 3-18 features: 1-40 `1d4`) |
| `MajorFeatureQuantity` | string (a roll) | (41-80 `1d4`; 81-100 both) |

## ExitDataSelection (`SectionCount` 3)

| Field | Type | Was |
|---|---|---|
| `Type` | string | type (`Door`, `Hall`) |
| `AreaSizeThreshold` | int | length |
| `Quantity` | string (a roll) | width |

## SpecialAreaSizeDataSelection (`SectionCount` 2)

| Field | Type | Was |
|---|---|---|
| `Size` | int | length plus width |
| `RollAgain` | bool | width greater than zero |

## CaveDataSelection (`SectionCount` 6)

| Field | Type | Was |
|---|---|---|
| `Contents` | `IEnumerable<string>` | contents (`Pool`, `Lake`) |
| `Length` | string (a roll) | length |
| `Width` | string (a roll) | width |
| `SecondCavernLength` | string (a roll) | first content of a double cavern |
| `SecondCavernWidth` | string (a roll) | second content of a double cavern |
| `SecondCavernContents` | `IEnumerable<string>` | the rest of a double cavern's contents |
| `HasSecondCavern` (computed, not in the row) | bool | the `Double cavern` description |

`HasSecondCavern` is true when the second cavern's length or width is set to anything but `0`, or it has
contents, so the row cannot disagree with itself. There is no `Descriptions` field: the only description a
cave row had was `Double cavern`. `DescriptionConstants.DoubleCavern` stays (public), unused by the code.

## Tables

| Table | Rows | Selection |
|---|---|---|
| `Chambers`, `Halls`, `Rooms`, `SpecialHall`, `DungeonAreaFromDoor`, `DungeonAreaFromHall` | 30 and 15 | `AreaDataSelection` |
| `DoorTypes` | 34 | `DoorDataSelection` |
| `Stairs` | 9 | `StairsDataSelection` |
| `Contents` | 16 | `AreaContentsDataSelection` |
| `RoomExits`, `ChamberExits` | 14 | `ExitDataSelection` |
| `SpecialAreaSizes` | 7 | `SpecialAreaSizeDataSelection` |
| `Caves` | 8 | `CaveDataSelection` |
| `LowLevelTraps`, `MidLevelTraps`, `HighLevelTraps` | 105 | `TrapDataSelection` |
| `Lakes`, `Pools` | 10 | plain keys, with `LakeContents` and `PoolContents` (collections) |
