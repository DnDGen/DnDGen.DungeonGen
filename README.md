# DungeonGen

Generate random Dungeons & Dragons dungeons

[![Build Status](https://github.com/DnDGen/DnDGen.DungeonGen/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/DnDGen/DnDGen.DungeonGen/actions/workflows/release.yml?query=branch%3Amain) [![Theme Song](https://img.shields.io/badge/theme_song-Suno-ff69b4)](https://suno.com/s/JrG7d42RD7JMz4N1)

A dungeon is built one step at a time, the way the Dungeon Master's Guide builds one: you stand at a door or in a hall, and DungeonGen rolls what comes next. It gives you the areas (halls, turns, side passages, rooms, chambers, caves, stairs, and dead ends) with their sizes and descriptions, and with whatever is in them: encounters, treasure, traps, pools, and other features.

## Installing

The project is on [NuGet](https://www.nuget.org/packages/DnDGen.DungeonGen).

```
dotnet add package DnDGen.DungeonGen
```

Version 6 and later require .NET 10. Use version 5.x if you are still on .NET 8.

DungeonGen builds on [DnDGen.RollGen](https://github.com/DnDGen/DnDGen.RollGen), [DnDGen.TreasureGen](https://github.com/DnDGen/DnDGen.TreasureGen), [DnDGen.CharacterGen](https://github.com/DnDGen/DnDGen.CharacterGen), [DnDGen.EncounterGen](https://github.com/DnDGen/DnDGen.EncounterGen), and [DnDGen.Infrastructure](https://github.com/DnDGen/DnDGen.Infrastructure), and on Ninject. They all come with the package and load into the same kernel.

## Getting the Generator

Because the generators are very complex and are decorated in various ways, there is not a (recommended) way to build them manually. Load the modules into your Ninject kernel with `DungeonGenModuleLoader`, then ask the kernel for the generator:

```C#
var kernel = new StandardKernel();
DungeonGenModuleLoader.LoadModules(kernel);

var dungeonGenerator = kernel.Get<IDungeonGenerator>();
```

`DungeonGenModuleLoader.LoadModules(IKernel kernel)` is static. It also loads the modules of DnDGen.Infrastructure, RollGen, TreasureGen, and EncounterGen (and so CharacterGen), so you don't. How the kernel is injected into the rest of your code depends on your project (class library, web site, and so on).

## Use

Tell `IDungeonGenerator` the physical level of the dungeon you are on and the `EncounterSpecifications` (from [EncounterGen](https://github.com/DnDGen/DnDGen.EncounterGen)) that describe the environment and party level for any encounters. Each call returns the areas generated, with their contents:

```C#
var specifications = new EncounterSpecifications
{
    Environment = EnvironmentConstants.Underground,
    Temperature = EnvironmentConstants.Temperatures.Temperate,
    TimeOfDay = EnvironmentConstants.TimesOfDay.Night,
    Level = 15,
};

var fromDoor = dungeonGenerator.GenerateFromDoor(15, specifications);
var fromHall = dungeonGenerator.GenerateFromHall(7, specifications);
```

Stairs and chimneys that lead up past level 1 reach the surface, and produce an `Entrance/Exit` area (`AreaTypeConstants.EntranceExit`) described "Up to the surface", where a dead end used to be.

### Generating

#### IDungeonGenerator

Both methods return the areas in the order you meet them. The same specifications are used for every encounter, trap, and treasure along the way.

| Method | Returns |
| --- | --- |
| `GenerateFromHall(int dungeonLevel, EncounterSpecifications environment)` | What comes next while walking down a hall: a door, a turn, a side passage, a room, stairs, and so on, along with anything the periodic check finds on the way. If it is doors, you get every door along the hall, and the hall continues 30 feet if none of them is straight ahead |
| `GenerateFromDoor(int dungeonLevel, EncounterSpecifications environment)` | What is behind a door. A hall behind the door is generated as a hall, with its size and any special features |

How the parameters are used:

- `dungeonLevel` is the physical level of the dungeon (1 is the top), not the level of the party. It only matters for stairs, which go up or down from it: "Down to level 8", or a surface exit when the stairs lead up past level 1.
- `environment` is the [EncounterGen](https://github.com/DnDGen/DnDGen.EncounterGen) `EncounterSpecifications` for any encounters. Its `Level` is the party level for treasure, traps, and encounters. DungeonGen sets `AllowAquatic` itself for each area's encounters: true for an area with water (a pool, lake, stream, or river), false for any other, whatever you set. Encounters in a cave's pool are always allowed to be aquatic.
- A trap's challenge rating follows the party level: 1 to 6 gets the low-level traps, 7 to 12 the mid-level traps, and 13 and above the high-level traps.

#### DungeonGenModuleLoader

Loads DungeonGen, and its dependencies, into a Ninject kernel. Its only method is static, so there is nothing to construct.

| Method | Returns |
| --- | --- |
| `LoadModules(IKernel kernel)` | Nothing; the generator can then be taken from the kernel. Static |

### The Areas

#### Area

One part of the dungeon, such as a hall, a door, or a room.

| Constructor |
| --- |
| `Area()` |

| Property | Type | Description |
| --- | --- | --- |
| `Type` | `string` | The kind of area, from `AreaTypeConstants`. Empty by default |
| `Length` | `int` | The length in feet. 0 by default, and for areas with none, such as a door or a dead end. For oddly shaped areas, it is 0 and the size is in `SquareFeet` |
| `Width` | `int` | The width in feet. 0 by default, which means the same width as the passage it continues from, such as a hall that goes on or a turn. For oddly shaped areas, it is also 0 and the size is in `SquareFeet` |
| `SquareFeet` | `int` | The size of the area in square feet. 0 by default, which means unknown, such as for a door or a hall that continues the width of the passage before it |
| `Descriptions` | `IEnumerable<string>` | What is notable about the area, such as a door's material, whether it slides, is stuck or locked, and where it is, or which way the stairs go. Empty by default. Some are from `DescriptionConstants` or `SidePassageConstants` |
| `Contents` | `Contents` | What is in the area. Empty by default, not null |

#### Contents

What is in an area. The collections are empty, not null, when the area has none of that.

| Constructor |
| --- |
| `Contents()` |

| Property | Type | Description |
| --- | --- | --- |
| `Encounters` | `IEnumerable<Encounter>` | An [EncounterGen](https://github.com/DnDGen/DnDGen.EncounterGen) `Encounter` for each encounter in the area |
| `Treasures` | `IEnumerable<DungeonTreasure>` | The treasure, and how it is kept |
| `Miscellaneous` | `IEnumerable<string>` | The rest of what is in the area, as text: the features of a room or chamber, and the water crossing a hall. It also has a marker (`Encounter`, `Trap`, `Treasure`, or `Pool`) for each of those the area holds, which repeats the entry in the other collection. Some are from `ContentsConstants` or `ContentsTypeConstants` |
| `Traps` | `IEnumerable<Trap>` | The traps |
| `Pool` | `Pool` | The pool in the area. Null by default |
| `IsEmpty` | `bool` | True if there are no encounters, treasures, miscellaneous contents, or traps, and no pool. Read only |

#### DungeonTreasure

Treasure in a dungeon is kept in a container and concealed.

| Constructor |
| --- |
| `DungeonTreasure()` |

| Property | Type | Description |
| --- | --- | --- |
| `Container` | `string` | What the treasure is in, such as chests, sacks, or pottery jars. Empty by default |
| `Treasure` | `Treasure` | The [TreasureGen](https://github.com/DnDGen/DnDGen.TreasureGen) `Treasure`, generated for the party level. A new, empty one by default |
| `Concealment` | `string` | How the treasure is concealed. Empty by default |

#### Pool

The pool of a cave. A pool can hold a creature, treasure, a magic power, or none of them.

| Constructor |
| --- |
| `Pool()` |

| Property | Type | Description |
| --- | --- | --- |
| `Encounter` | `Encounter` | The [EncounterGen](https://github.com/DnDGen/DnDGen.EncounterGen) `Encounter` in the pool, which can be aquatic. Null by default |
| `Treasure` | `DungeonTreasure` | The treasure at the bottom of the pool. Null by default |
| `MagicPower` | `string` | What a magic pool does, such as a pool that teleports the one who wades in, with the alignment or destination already chosen. Empty by default |

#### Trap

| Constructor |
| --- |
| `Trap()` |

| Property | Type | Description |
| --- | --- | --- |
| `Name` | `string` | The trap, from the 3.5 System Reference Document's sample traps. Empty by default |
| `Descriptions` | `IEnumerable<string>` | How the trap works: its type, trigger, reset, and effect. Empty by default |
| `ChallengeRating` | `int` | The trap's challenge rating. 0 by default |
| `SearchDC` | `int` | The DC to find the trap with the Search skill. 0 by default |
| `DisableDeviceDC` | `int` | The DC to disarm the trap with the Disable Device skill. 0 by default |

### Constants

| Constants | What it names |
| --- | --- |
| `AreaTypeConstants` | The kinds of area for `Area.Type`: `Cave`, `Chamber`, `Dead end`, `Door`, `Entrance/Exit`, `General`, `Hall`, `Room`, `Side passage`, `Special`, `Stairs`, and `Turn`. A `General` area is a trap or a wandering encounter the periodic check found in the passage, and holds only that. The generator keeps going past it to the next area |
| `ContentsConstants` | Specific entries of `Contents.Miscellaneous`: a chasm, river, or stream across a hall, the gallery of a hall and its stairs, and the pools. Some have a placeholder in capitals, such as `ALIGNMENT` or `DESTINATION`, that gets filled with a random value during generation |
| `ContentsTypeConstants` | The markers in `Contents.Miscellaneous` for what an area holds: `Encounter`, `Lake`, `Pool`, `Trap`, and `Treasure` |
| `DescriptionConstants` | Entries of `Area.Descriptions`: the way a door or the stairs is built or opens (`Wooden`, `Stone`, `Iron`, `Magically reinforced`, `Slides up`, `Trap door`, `Chimney`, and so on), the shape of a room (`Circular`), `Double cavern`, and where a door is (`On the left`, `On the right`, and `Straight ahead`) |
| `SidePassageConstants` | The kinds of side passage, in `Area.Descriptions`: the 90 and 45 degree turns left and right, the T, Y, cross, and X intersections, and the parallel passage |

## Where the Rules Come From

The way areas connect is based on the random dungeon generation in Appendix A of the AD&D 1st edition *Dungeon Master's Guide* (1979): the periodic check, doors, side passages, turns, chambers and rooms (shape, size, exits, contents), stairs, traps, and caves with their pools and lakes. Those tables roll a d20, and here they are written as percentile tables so they match the rest of DnDGen. Other tables follow D&D 3.5 edition:

- The door types (simple, good, and strong wooden, stone, and iron, each unlocked, stuck, or locked, with or without a trap), and the special doors that slide or are magically reinforced, are the percentile door table of the 3.5 *Dungeon Master's Guide* random dungeon rules.
- The chamber contents and the minor and major feature tables (100 entries each) are from the same 3.5 random dungeon rules.
- The 105 traps (challenge ratings 1 to 10, with their Search and Disable Device DCs) are the sample traps of the 3.5 System Reference Document. A few are renamed or have adjusted DCs.

For example, the number of exits for a room or chamber is that appendix's "Number of Exits" table: a space over a size limit gets one more exit than a smaller one, and the last row swaps a door for a passage depending on whether it is a room or a chamber.

## Theme Song

DnDGen.DungeonGen has its own theme song: [Ongen Gunde -DnDGen.DungeonGen Theme-](https://suno.com/s/JrG7d42RD7JMz4N1), a slow dungeon synth piece for the dungeon crawl, almost all keyboards.
It follows this README, so a change here may need the song updated too.
See the song's [lyrics, notes, and update procedure](https://github.com/DnDGen/DnDGen.DungeonGen/blob/main/docs/theme-song/README.md).
