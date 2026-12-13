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

## List rows (`Lakes`, `Pools`)

`Contents` (one section)

| Old | New |
|---|---|
| `Lake/Encounter` | `Lake\|Encounter` |
| `Enchanted lake leading to different dimension, special temple, or map/Encounter` | `Enchanted lake leading to different dimension, special temple, or map\|Encounter` |
| (empty) | (empty) |

A row with the wrong section count makes `DataHelper` throw `Need N sections, got M`, so a table
with a malformed row fails every read, and its tables test.
