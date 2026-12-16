DungeonGen
============

Generate random Dungeons & Dragons dungeons

[![Build Status](https://github.com/DnDGen/DnDGen.DungeonGen/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/DnDGen/DnDGen.DungeonGen/actions/workflows/release.yml?query=branch%3Amain)

### Use

To use DungeonGen, get the `IDungeonGenerator` and tell it the dungeon level (1 to 20) and the `EncounterSpecifications` (from EncounterGen) that describe the environment and party level for any encounters. Each call returns the areas generated, with their contents (encounters, treasures, traps, and so on).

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

Each area has a `Type` from `AreaTypeConstants`. Stairs and chimneys that lead up past level 1 reach the surface, and produce an `Entrance/Exit` area (`AreaTypeConstants.EntranceExit`) described "Up to the surface", where a dead end used to be.

### Getting the Generators

Because the generators are very complex and are decorated in various ways, there is not a (recommended) way to build them manually. Load the modules into your Ninject kernel with `DungeonGenModuleLoader`, then ask the kernel for the generator. `DungeonGenModuleLoader.LoadModules(IKernel kernel)` is static. It also loads the modules of DnDGen.Infrastructure, RollGen, TreasureGen, and EncounterGen (and so CharacterGen), so you don't.

```C#
var kernel = new StandardKernel();
DungeonGenModuleLoader.LoadModules(kernel);

var dungeonGenerator = kernel.Get<IDungeonGenerator>();
```

Your particular syntax for how the Ninject injection should work will depend on your project (class library, web site, etc.)

### Where the Rules Come From

The way areas connect is based on the random dungeon generation in Appendix A of the AD&D 1st edition *Dungeon Master's Guide* (1979): the periodic check, doors, side passages, turns, chambers and rooms (shape, size, exits, contents), stairs, traps, and caves with their pools and lakes. Those tables roll a d20, and here they are written as percentile tables so they match the rest of DnDGen. Other tables follow D&D 3.5 edition:

- The door types (simple, good, and strong wooden, stone, and iron, each unlocked, stuck, or locked, with or without a trap), and the special doors that slide or are magically reinforced, are the percentile door table of the 3.5 *Dungeon Master's Guide* random dungeon rules.
- The chamber contents and the minor and major feature tables (100 entries each) are from the same 3.5 random dungeon rules.
- The 105 traps (challenge ratings 1 to 10, with their Search and Disable Device DCs) are the sample traps of the 3.5 System Reference Document. A few are renamed or have adjusted DCs.

For example, the number of exits for a room or chamber (`RoomExits` and `ChamberExits`) is that appendix's "Number of Exits" table: a space over a size limit gets one more exit than a smaller one, and the last row swaps a door for a passage depending on whether it is a room or a chamber.

### Installing DungeonGen

The project is on [NuGet](https://www.nuget.org/packages/DnDGen.DungeonGen).

    dotnet add package DnDGen.DungeonGen

Version 6 and later require .NET 10. Use version 5.x if you are still on .NET 8.
