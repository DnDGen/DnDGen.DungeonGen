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

### Getting the Generators

Because the generators are very complex and are decorated in various ways, there is not a (recommended) way to build them manually. Load the modules into your Ninject kernel with `DungeonGenModuleLoader`, then ask the kernel for the generator. `DungeonGenModuleLoader.LoadModules(IKernel kernel)` is static. It also loads the modules of DnDGen.Infrastructure, RollGen, TreasureGen, and EncounterGen (and so CharacterGen), so you don't.

```C#
var kernel = new StandardKernel();
DungeonGenModuleLoader.LoadModules(kernel);

var dungeonGenerator = kernel.Get<IDungeonGenerator>();
```

Your particular syntax for how the Ninject injection should work will depend on your project (class library, web site, etc.)

### Installing DungeonGen

The project is on [NuGet](https://www.nuget.org/packages/DnDGen.DungeonGen).

    dotnet add package DnDGen.DungeonGen

Version 6 and later require .NET 10. Use version 5.x if you are still on .NET 8.
