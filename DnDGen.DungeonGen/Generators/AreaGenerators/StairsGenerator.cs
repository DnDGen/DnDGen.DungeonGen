using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.AreaGenerators
{
    internal class StairsGenerator(IPercentileDataSelector<StairsDataSelection> stairsSelector, Dice dice, IAreaGeneratorFactory areaGeneratorFactory) : IAreaGenerator
    {
        private const int ChuteDie = 6;

        public string AreaType => AreaTypeConstants.Stairs;

        public IEnumerable<Area> Generate(int dungeonLevel, EncounterSpecifications environment)
        {
            var selection = stairsSelector.SelectFrom(Config.Name, TableNameConstants.Stairs);
            var endLevel = dungeonLevel + selection.LevelChange;
            var passiveStairs = new[] { DescriptionConstants.Chimney, DescriptionConstants.TrapDoor };
            var allStairAreas = new List<Area>();

            if (selection.Descriptions.Intersect(passiveStairs).Any())
            {
                var originalHall = GetOriginalHall();
                allStairAreas.Add(originalHall);
            }

            if (endLevel < 1)
            {
                var surfaceExit = GetSurfaceExit(selection);
                allStairAreas.Add(surfaceExit);

                return allStairAreas;
            }

            var directionDescription = GetDirectionDescription(dungeonLevel, endLevel);
            var stairs = new Area
            {
                Type = AreaTypeConstants.Stairs,
                Descriptions = selection.Descriptions.Union([directionDescription]),
            };

            allStairAreas.Add(stairs);

            if (selection.HasChamber)
            {
                var chamberGenerator = areaGeneratorFactory.Build(AreaTypeConstants.Chamber);
                var chambers = chamberGenerator.Generate(dungeonLevel, environment);

                allStairAreas.AddRange(chambers);
            }
            else
            {
                //HACK: The percentage overload of AsTrueOrFalse is off by one for some chances (https://github.com/DnDGen/DnDGen.RollGen/issues/120),
                //so use the inclusive integer overload. When that is fixed, this can be AsTrueOrFalse(selection.DeadEndChance / 100d).
                var hallContinues = dice.Roll().Percentile().AsTrueOrFalse(selection.DeadEndChance + 1);

                if (!hallContinues)
                {
                    var deadEnd = GetDeadEnd(endLevel, selection.ChuteLevels);
                    allStairAreas.Add(deadEnd);
                }
            }

            return allStairAreas;
        }

        private static Area GetOriginalHall() => new()
        {
            Type = AreaTypeConstants.Hall,
            Length = 30,
        };

        private static Area GetSurfaceExit(StairsDataSelection selection) => new()
        {
            Type = AreaTypeConstants.EntranceExit,
            Descriptions = selection.Descriptions.Union(["Up to the surface"]),
        };

        private Area GetDeadEnd(int endLevel, int chuteLevels)
        {
            var deadEnd = new Area { Type = AreaTypeConstants.DeadEnd };

            if (chuteLevels <= 0)
                return deadEnd;

            var noChute = dice.Roll().d(ChuteDie).AsTrueOrFalse(2);

            if (noChute)
                return deadEnd;

            var chuteLevel = endLevel + chuteLevels;
            deadEnd.Descriptions = [$"Chute down to level {chuteLevel}"];

            return deadEnd;
        }

        private static string GetDirectionDescription(int dungeonLevel, int endLevel)
        {
            if (dungeonLevel > endLevel)
                return $"Up to level {endLevel}";

            return $"Down to level {endLevel}";
        }
    }
}
