# Table Formats

Embedded XML percentile tables. `<content>` is one row. `@` separates sections, `|` separates list
items. Neither appears anywhere in the data.

## Area rows (13 tables)

`Type@Descriptions@Contents@Length@Width`

| Old | New |
|---|---|
| `Room{10x10}` | `Room@@@10@10` |
| `Door(Simple/Wooden)[Trap]{13x0}` | `Door@Simple\|Wooden@Trap@13@0` |
| `Cave(Double cavern)[80/90/Pool]{35x50}` | `Cave@Double cavern@80\|90\|Pool@35@50` |
| `Cave[Lake]{1d12*5+250x1d12*5+350}` | `Cave@@Lake@1d12*5+250@1d12*5+350` |
| `[Encounter]{1d6-2x1d8-4}` | `@@Encounter@1d6-2@1d8-4` |
| `Pool` | `Pool@@@0@0` |
| (the empty `Contents` row) | `@@@0@0` |

## Trap rows (3 tables)

`Name@Descriptions@ChallengeRating@SearchDC@DisableDeviceDC`

| Old | New |
|---|---|
| `Basic arrow trap(Mechanical/proximity trigger/manual reset/BA +10 ranged, 1d6 arrow damage, crit x3)[1]{20x20}` | `Basic arrow trap@Mechanical\|proximity trigger\|manual reset\|BA +10 ranged, 1d6 arrow damage, crit x3@1@20@20` |

## List tables (`Lakes`, `Pools`)

The percentile row is a plain key; the collection table (`LakeContents`, `PoolContents`) holds the
list under that key.

| Old row | New row | Collection entries |
|---|---|---|
| `Lake/Encounter` | `Lake and encounter` | `Lake`, `Encounter` |
| `Enchanted lake leading to different dimension, special temple, or map/Encounter` | `Enchanted lake and encounter` | the enchanted-lake text, `Encounter` |
| (empty) | `None` | none (an empty collection) |

A row with the wrong section count makes `DataHelper` throw `Need N sections, got M`, so a table
with a malformed row fails every read, and its tables test.

## Dungeon-area rows (`DungeonAreaFromDoor`, `DungeonAreaFromHall`) and the descriptor table

Rows are `Descriptor@Roll`; the descriptor table's entries are area rows (`Type@Descriptions@Contents@Length@Width`).

| Old row | New row | Descriptor entry |
|---|---|---|
| `Door@@@0@1d3` | `Door@1d3` | `Door@@@0@0` |
| `Hall@Straight ahead@@30@0` | `Hall, straight ahead@1` | `Hall@Straight ahead@@30@0` |
| `Side passage@@@30@1` | `Side passage@1` | `Side passage@@@30@0` |
| `Dead end@Check for secret doors along already mapped walls@@0@0` | `Dead end@1` | `Dead end@Check for secret doors along already mapped walls@@0@0` |
| `General@@Trap@0@0` | `General, trap@1` | `General@@Trap@0@0` |

## Door rows (`DoorTypes`)

`Descriptions@HasTrap@StuckDC@LockedDC@IsSpecial@DcBonus@WoodenMagicReinforcementDc@NonWoodenMagicReinforcementDc`:

| Old | New |
|---|---|
| `Door@Simple\|Wooden@@13@0` | `Simple\|Wooden@False@13@0@False@0@0@0` |
| `Door@Good\|Wooden@Trap@0@18` | `Good\|Wooden@True@0@18@False@0@0@0` |
| `Special@Slides up@@2@0` | `Slides up@False@0@0@True@2@0@0` |
| `Special@Magically reinforced@@30@40` | `Magically reinforced@False@0@0@True@0@30@40` |

## Stairs rows

`Descriptions@HasChamber@LevelChange@DeadEndChance@ChuteLevels`: `Stairs@@@1@5` becomes `@False@1@5`;
`Stairs@@Chamber@1@0` becomes `@True@1@0`; `Stairs@Chimney@@-1@0` becomes `Chimney@False@-1@0`.

## Area contents rows (`Contents`)

`Contents@HasFeatures`: `Encounter|Treasure@True` (a row with features), `@False` (nothing, 83-100).
Feature quantities are in their own table, `FeatureQuantities`, `MinorFeatureQuantity@MajorFeatureQuantity`:
`1d4@0` (1-40), `0@1d4` (41-80), `1d4@1d4` (81-100).

## Exit rows (`RoomExits`, `ChamberExits`)

`Type@AreaSizeThreshold@Quantity`: `Door@@@600@1` becomes `Door@600@1`; `Hall@@@0@1d4` becomes
`Hall@0@1d4`.

## Special area sizes

`Size@RollAgain`: `@@@500@0` becomes `500@false`; `@@@0@2000` becomes `2000@true`.

## Caves

`Contents@Length@Width@HasSecondCavern@SecondCavernLength@SecondCavernWidth@SecondCavernContents`:
`Cave@@@40@60` becomes `@40@60@False@0@0@`; `Cave@Double cavern@80|90|Pool@35@50` becomes
`@35@50@True@80@90@Pool`; `Cave@@Lake@1d6*10+240@1d6*10+340` becomes
`Lake@1d6*10+240@1d6*10+340@False@0@0@`.
