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
    internal class StairsGenerator(IPercentileDataSelector<StairsDataSelection> stairsSelector, Dice dice, AreaGeneratorFactory areaGeneratorFactory) : AreaGenerator
    {
        public string AreaType => AreaTypeConstants.Stairs;

        public IEnumerable<Area> Generate(int dungeonLevel, EncounterSpecifications environment)
        {
            var selection = stairsSelector.SelectFrom(Config.Name, TableNameConstants.Stairs);
            var endLevel = dungeonLevel + selection.LevelChange;
            var passiveStairs = new[] { DescriptionConstants.Chimney, DescriptionConstants.TrapDoor };
            var allStairAreas = new List<Area>();

            if (selection.Descriptions.Intersect(passiveStairs).Any())
            {
                allStairAreas.Add(GetOriginalHall());

                if (endLevel < 1)
                    return allStairAreas;
            }
            else if (endLevel < 1)
            {
                return [GetDeadEnd()];
            }

            var stairs = new Area
            {
                Type = AreaTypeConstants.Stairs,
                Descriptions = selection.Descriptions.Union([GetDirectionDescription(dungeonLevel, endLevel)]),
            };

            allStairAreas.Add(stairs);

            if (selection.HasChamber)
            {
                var chamberGenerator = areaGeneratorFactory.Build(AreaTypeConstants.Chamber);
                var chambers = chamberGenerator.Generate(dungeonLevel, environment);

                allStairAreas.AddRange(chambers);
            }
            else if (dice.Roll().Percentile().AsSum() <= selection.DeadEndChance)
            {
                allStairAreas.Add(GetDeadEnd());
            }

            return allStairAreas;
        }

        private static Area GetOriginalHall() => new()
        {
            Type = AreaTypeConstants.Hall,
            Length = 30,
        };

        private static Area GetDeadEnd() => new() { Type = AreaTypeConstants.DeadEnd };

        private static string GetDirectionDescription(int dungeonLevel, int endLevel)
        {
            if (dungeonLevel > endLevel)
                return $"Up to level {endLevel}";

            return $"Down to level {endLevel}";
        }
    }
}
