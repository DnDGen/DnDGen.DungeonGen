using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.TreasureGen.Generators;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.ContentGenerators
{
    internal class DomainPoolGenerator(IPercentileSelector percentileSelector, IPercentileDataSelector<ContentsDataSelection> poolSelector, JustInTimeFactory justInTimeFactory) : PoolGenerator
    {
        public Pool Generate(EncounterSpecifications environment)
        {
            var selectedPool = poolSelector.SelectFrom(Config.Name, TableNameConstants.Pools);

            if (selectedPool.Contents.Any() == false)
                return null;

            var pool = new Pool();

            foreach (var section in selectedPool.Contents)
            {
                if (section == ContentsTypeConstants.Encounter)
                {
                    var specifications = environment.Clone();
                    specifications.AllowAquatic = true;

                    var encounterGenerator = justInTimeFactory.Build<IEncounterGenerator>();
                    pool.Encounter = encounterGenerator.Generate(specifications);
                }

                if (section == ContentsTypeConstants.Treasure)
                {
                    pool.Treasure = new DungeonTreasure
                    {
                        Container = percentileSelector.SelectFrom(Config.Name, TableNameConstants.TreasureContainers)
                    };

                    var treasureGenerator = justInTimeFactory.Build<ITreasureGenerator>();
                    pool.Treasure.Treasure = treasureGenerator.GenerateAtLevel(environment.Level);
                }

                if (section == ContentsConstants.MagicPool)
                {
                    pool.MagicPower = percentileSelector.SelectFrom(Config.Name, TableNameConstants.MagicPoolPowers);
                }
            }

            if (pool.MagicPower.Contains("ALIGNMENT"))
            {
                var alignment = percentileSelector.SelectFrom(Config.Name, TableNameConstants.MagicPoolAlignments);
                pool.MagicPower = pool.MagicPower.Replace("ALIGNMENT", alignment);
            }

            if (pool.MagicPower.Contains("DESTINATION"))
            {
                var destination = percentileSelector.SelectFrom(Config.Name, TableNameConstants.MagicPoolTeleportationDestinations);
                pool.MagicPower = pool.MagicPower.Replace("DESTINATION", destination);
            }

            return pool;
        }
    }
}
