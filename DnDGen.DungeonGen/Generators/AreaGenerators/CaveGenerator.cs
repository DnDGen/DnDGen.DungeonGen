using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.AreaGenerators
{
    internal class CaveGenerator(IPercentileDataSelector<CaveDataSelection> caveSelector, Dice dice, JustInTimeFactory justInTimeFactory, IPercentileSelector percentileSelector, ICollectionSelector collectionSelector) : IAreaGenerator
    {
        public string AreaType => AreaTypeConstants.Cave;

        public IEnumerable<Area> Generate(int dungeonLevel, EncounterSpecifications environment)
        {
            var selection = caveSelector.SelectFrom(Config.Name, TableNameConstants.Caves);

            var firstCave = BuildCave(selection.Length, selection.Width, selection.Contents);
            var caves = new List<Area> { firstCave };

            if (selection.HasSecondCavern)
            {
                var secondCave = BuildCave(selection.SecondCavernLength, selection.SecondCavernWidth, selection.SecondCavernContents);
                caves.Add(secondCave);
            }

            foreach (var cave in caves)
            {
                if (cave.Contents.Miscellaneous.Contains(ContentsTypeConstants.Pool))
                {
                    var poolGenerator = justInTimeFactory.Build<IPoolGenerator>();
                    cave.Contents.Pool = poolGenerator.Generate(environment);
                }

                if (cave.Contents.Miscellaneous.Contains(ContentsTypeConstants.Lake))
                {
                    var lakeKey = percentileSelector.SelectFrom(Config.Name, TableNameConstants.Lakes);
                    var lake = collectionSelector.SelectFrom(Config.Name, TableNameConstants.LakeContents, lakeKey);

                    foreach (var section in lake)
                    {
                        cave.Contents.Miscellaneous = cave.Contents.Miscellaneous.Union([section]);

                        if (section == ContentsTypeConstants.Encounter)
                        {
                            var specifications = environment.Clone();
                            //INFO: Because this is for a lake
                            specifications.AllowAquatic = true;

                            var encounterGenerator = justInTimeFactory.Build<IEncounterGenerator>();
                            var encounter = encounterGenerator.Generate(specifications);
                            cave.Contents.Encounters = cave.Contents.Encounters.Union([encounter]);
                        }
                    }

                    cave.Contents.Miscellaneous = cave.Contents.Miscellaneous.Except([ContentsTypeConstants.Lake]);
                }
            }

            return caves;
        }

        private Area BuildCave(string lengthRoll, string widthRoll, IEnumerable<string> contents)
        {
            var cave = new Area
            {
                Type = AreaTypeConstants.Cave,
                Length = dice.Roll(lengthRoll).AsSum<int>(),
                Width = dice.Roll(widthRoll).AsSum<int>(),
            };
            cave.Contents.Miscellaneous = contents;

            return cave;
        }
    }
}
