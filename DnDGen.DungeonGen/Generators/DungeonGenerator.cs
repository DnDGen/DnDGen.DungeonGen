using DnDGen.DungeonGen.Generators.ContentGenerators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.Infrastructure.Models;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators
{
    internal class DungeonGenerator : IDungeonGenerator
    {
        private readonly IPercentileTypeAndAmountSelector typeAndAmountSelector;
        private readonly ICollectionDataSelector<AreaDataSelection> areaDescriptorSelector;
        private readonly Dice dice;
        private readonly IAreaGeneratorFactory areaGeneratorFactory;
        private readonly ITrapGenerator trapGenerator;
        private readonly IPercentileSelector percentileSelector;
        private readonly IEnumerable<string> waterContents;
        private readonly IEncounterGenerator encounterGenerator;

        public DungeonGenerator(IPercentileTypeAndAmountSelector typeAndAmountSelector,
            ICollectionDataSelector<AreaDataSelection> areaDescriptorSelector,
            Dice dice,
            IAreaGeneratorFactory areaGeneratorFactory,
            ITrapGenerator trapGenerator,
            IPercentileSelector percentileSelector,
            IEncounterGenerator encounterGenerator)
        {
            this.areaGeneratorFactory = areaGeneratorFactory;
            this.typeAndAmountSelector = typeAndAmountSelector;
            this.areaDescriptorSelector = areaDescriptorSelector;
            this.dice = dice;
            this.trapGenerator = trapGenerator;
            this.percentileSelector = percentileSelector;
            this.encounterGenerator = encounterGenerator;

            waterContents =
            [
                ContentsConstants.MagicPool,
                ContentsConstants.River,
                ContentsConstants.Stream,
                ContentsConstants.TeleportationPool,
                ContentsTypeConstants.Lake,
                ContentsTypeConstants.Pool,
            ];
        }

        public IEnumerable<Area> GenerateFromDoor(int dungeonLevel, EncounterSpecifications environment)
        {
            return Generate(dungeonLevel, environment, TableNameConstants.DungeonAreaFromDoor);
        }

        public IEnumerable<Area> GenerateFromHall(int dungeonLevel, EncounterSpecifications environment)
        {
            return Generate(dungeonLevel, environment, TableNameConstants.DungeonAreaFromHall);
        }

        private IEnumerable<Area> Generate(int dungeonLevel, EncounterSpecifications environment, string tableName)
        {
            var areas = new List<Area>();
            var newAreas = GenerateAreas(dungeonLevel, environment, tableName);
            areas.AddRange(newAreas);

            while (areas.Last().Type == AreaTypeConstants.General)
            {
                newAreas = GenerateAreas(dungeonLevel, environment, tableName);
                areas.AddRange(newAreas);
            }

            var specificAreas = areas.Where(a => a.Type != AreaTypeConstants.General);
            var doorsAreFromHall = specificAreas.All(a => a.Type == AreaTypeConstants.Door);

            if (specificAreas.Count() == 1)
            {
                var area = specificAreas.Single();
                if (area.Type == AreaTypeConstants.Hall && tableName == TableNameConstants.DungeonAreaFromHall)
                {
                    area.Width = 0;
                }
            }

            foreach (var area in areas)
            {
                if (doorsAreFromHall && area.Type == AreaTypeConstants.Door)
                    AddDoorLocation(area);

                GenerateContents(area, environment);
            }

            if (doorsAreFromHall && tableName == TableNameConstants.DungeonAreaFromHall)
            {
                var lastDoor = areas.Last(a => a.Type == AreaTypeConstants.Door);
                var repeatedDoors = GenerateRepeatedDoors(lastDoor, dungeonLevel, environment, tableName);
                areas.AddRange(repeatedDoors);
            }

            if (doorsAreFromHall && areas.Any(a => a.Descriptions.Contains(DescriptionConstants.StraightAhead)) == false)
            {
                var continuingHall = new Area();
                continuingHall.Length = 30;
                continuingHall.Type = AreaTypeConstants.Hall;

                areas.Add(continuingHall);
            }

            return areas;
        }

        private IEnumerable<Area> GenerateRepeatedDoors(Area lastDoor, int dungeonLevel, EncounterSpecifications environment, string tableName)
        {
            var repeatedDoors = new List<Area>();

            while (!lastDoor.Descriptions.Contains(DescriptionConstants.StraightAhead))
            {
                var typeAndAmount = typeAndAmountSelector.SelectFrom(Config.Name, tableName);
                var isDoor = IsDoor(typeAndAmount);

                if (!isDoor)
                    break;

                var doors = GenerateAreas(typeAndAmount, dungeonLevel, environment, tableName).ToList();

                foreach (var door in doors)
                {
                    AddDoorLocation(door);
                    GenerateContents(door, environment);
                }

                repeatedDoors.AddRange(doors);
                lastDoor = doors.Last();
            }

            return repeatedDoors;
        }

        private bool IsDoor(TypeAndAmountDataSelection typeAndAmount)
        {
            var selection = areaDescriptorSelector.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, typeAndAmount.Type);
            return selection.Type == AreaTypeConstants.Door;
        }

        private void AddDoorLocation(Area door)
        {
            var doorLocation = percentileSelector.SelectFrom(Config.Name, TableNameConstants.DoorLocations);
            door.Descriptions = door.Descriptions.Union([doorLocation]);
        }

        private void GenerateContents(Area area, EncounterSpecifications environment)
        {
            area.Contents.Encounters = GenerateEncounters(area, environment);
            area.Contents.Traps = GenerateTraps(area, environment.Level);
        }

        private IEnumerable<Area> GenerateAreas(int dungeonLevel, EncounterSpecifications environment, string tableName)
        {
            var typeAndAmount = typeAndAmountSelector.SelectFrom(Config.Name, tableName);
            return GenerateAreas(typeAndAmount, dungeonLevel, environment, tableName);
        }

        private IEnumerable<Area> GenerateAreas(TypeAndAmountDataSelection typeAndAmount, int dungeonLevel, EncounterSpecifications environment, string tableName)
        {
            var areas = new List<Area>();

            for (var i = 0; i < typeAndAmount.Amount; i++)
            {
                var selection = areaDescriptorSelector.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, typeAndAmount.Type);
                var area = Area.From(selection, dice);
                var newAreas = GenerateArea(area, dungeonLevel, environment, tableName);

                areas.AddRange(newAreas);
            }

            return areas;
        }

        private IEnumerable<Area> GenerateArea(Area area, int dungeonLevel, EncounterSpecifications environment, string tableName)
        {
            if (NeedToGenerateNewHall(area, tableName))
            {
                var hallGenerator = areaGeneratorFactory.Build(AreaTypeConstants.Hall);
                var newHall = hallGenerator.Generate(dungeonLevel, environment).Single();
                newHall.Descriptions = newHall.Descriptions.Union(area.Descriptions);

                return [newHall];
            }

            if (areaGeneratorFactory.HasSpecificGenerator(area.Type) == false)
                return [area];

            var areaGenerator = areaGeneratorFactory.Build(area.Type);
            return areaGenerator.Generate(dungeonLevel, environment);
        }

        private bool NeedToGenerateNewHall(Area area, string tablename)
        {
            return area.Type == AreaTypeConstants.Hall && tablename == TableNameConstants.DungeonAreaFromDoor;
        }

        private IEnumerable<Encounter> GenerateEncounters(Area area, EncounterSpecifications environment)
        {
            var encounters = new List<Encounter>();
            var encounterContents = area.Contents.Miscellaneous.Where(m => m == ContentsTypeConstants.Encounter);

            if (!encounterContents.Any())
                return encounters;

            foreach (var encounterContent in encounterContents)
            {
                var specifications = environment.Clone();
                specifications.AllowAquatic = area.Contents.Miscellaneous.Intersect(waterContents).Any();

                var encounter = encounterGenerator.Generate(specifications);
                encounters.Add(encounter);
            }

            return encounters;
        }

        private IEnumerable<Trap> GenerateTraps(Area area, int partyLevel)
        {
            var traps = new List<Trap>();
            var trapContents = area.Contents.Miscellaneous.Where(m => m == ContentsTypeConstants.Trap);

            foreach (var trapContent in trapContents)
            {
                var trap = trapGenerator.Generate(partyLevel);
                traps.Add(trap);
            }

            return traps;
        }
    }
}
