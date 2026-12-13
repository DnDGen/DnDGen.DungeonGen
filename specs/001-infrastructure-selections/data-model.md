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
`Length` and `Width` rolled with `Dice` once per read.

## TrapDataSelection (`SectionCount` 5)

| Index | Field | Type | Notes |
|---|---|---|---|
| 0 | `Name` | string | |
| 1 | `Descriptions` | `IEnumerable<string>` | `\|`-joined |
| 2 | `ChallengeRating` | int | Was the lone `Contents` entry |
| 3 | `SearchDC` | int | Was the area length |
| 4 | `DisableDeviceDC` | int | Was the area width |

Mapped to `Trap` by `TrapGenerator`.

## ContentsDataSelection (`SectionCount` 1)

| Index | Field | Type | Notes |
|---|---|---|---|
| 0 | `Contents` | `IEnumerable<string>` | `\|`-joined; an empty row is an empty list |

Read for `Lakes` and `Pools` by `CaveGenerator` and `DomainPoolGenerator`, replacing their
`Split('/')`.

## Tables

| Table | Rows | Selection |
|---|---|---|
| `Caves`, `Chambers`, `DoorTypes`, `Halls`, `Rooms`, `SpecialHall`, `Stairs`, `Contents`, `SpecialAreaSizes`, `DungeonAreaFromDoor`, `DungeonAreaFromHall`, `ChamberExits`, `RoomExits` | 133 | `AreaDataSelection` |
| `LowLevelTraps`, `MidLevelTraps`, `HighLevelTraps` | 105 | `TrapDataSelection` |
| `Lakes`, `Pools` | 10 | `ContentsDataSelection` |
