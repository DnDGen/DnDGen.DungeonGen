using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using DnDGen.TreasureGen.Generators;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.ContentGenerators
{
    internal class DomainContentsGenerator(IPercentileDataSelector<AreaContentsDataSelection> contentsSelector, Dice dice, IPercentileSelector percentileSelector, JustInTimeFactory justInTimeFactory) : ContentsGenerator
    {
        public Contents Generate(int partyLevel)
        {
            var selection = contentsSelector.SelectFrom(Config.Name, TableNameConstants.Contents);
            var minorFeatureQuantity = dice.Roll(selection.MinorFeatureQuantity).AsSum<int>();
            var majorFeatureQuantity = dice.Roll(selection.MajorFeatureQuantity).AsSum<int>();

            var miscellaneousContents = new List<string>();
            miscellaneousContents.AddRange(selection.Contents);

            var minorFeatures = GetFeatures(minorFeatureQuantity, TableNameConstants.MinorFeatures);
            miscellaneousContents.AddRange(minorFeatures);

            var majorFeatures = GetFeatures(majorFeatureQuantity, TableNameConstants.MajorFeatures);
            miscellaneousContents.AddRange(majorFeatures);

            var contents = new Contents { Miscellaneous = miscellaneousContents };

            if (selection.Contents.Contains(ContentsTypeConstants.Treasure))
            {
                var dungeonTreasure = new DungeonTreasure
                {
                    Concealment = percentileSelector.SelectFrom(Config.Name, TableNameConstants.TreasureConcealment),
                    Container = percentileSelector.SelectFrom(Config.Name, TableNameConstants.TreasureContainers)
                };

                var treasureGenerator = justInTimeFactory.Build<ITreasureGenerator>();
                dungeonTreasure.Treasure = treasureGenerator.GenerateAtLevel(partyLevel);

                contents.Treasures = [dungeonTreasure];
            }

            return contents;
        }

        private IEnumerable<string> GetFeatures(int quantity, string tableName)
        {
            var features = new List<string>();

            while (quantity-- > 0)
            {
                var feature = percentileSelector.SelectFrom(Config.Name, tableName);
                features.Add(feature);
            }

            return features;
        }
    }
}
