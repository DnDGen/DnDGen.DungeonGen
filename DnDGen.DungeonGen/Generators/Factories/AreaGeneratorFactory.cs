using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Models;
using DnDGen.Infrastructure.Factories;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.Factories
{
    internal class AreaGeneratorFactory(JustInTimeFactory innerFactory) : IAreaGeneratorFactory
    {
        private readonly IEnumerable<string> specificGenerators =
        [
            AreaTypeConstants.Chamber,
            AreaTypeConstants.Door,
            AreaTypeConstants.Room,
            AreaTypeConstants.SidePassage,
            AreaTypeConstants.Stairs,
            AreaTypeConstants.Turn,
            SidePassageConstants.ParallelPassage,
        ];

        public IAreaGenerator Build(string areaType)
        {
            var generator = innerFactory.Build<IAreaGenerator>(areaType);
            return generator;
        }

        public bool HasSpecificGenerator(string areaType)
        {
            return specificGenerators.Contains(areaType);
        }
    }
}
