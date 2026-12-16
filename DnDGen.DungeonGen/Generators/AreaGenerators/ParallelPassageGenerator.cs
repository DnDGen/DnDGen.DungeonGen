using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Generators;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.AreaGenerators
{
    internal class ParallelPassageGenerator : IAreaGenerator
    {
        public string AreaType
        {
            get { return AreaTypeConstants.Hall; }
        }

        private readonly IAreaGeneratorFactory areaGeneratorFactory;

        public ParallelPassageGenerator(IAreaGeneratorFactory areaGeneratorFactory)
        {
            this.areaGeneratorFactory = areaGeneratorFactory;
        }

        public IEnumerable<Area> Generate(int dungeonLevel, EncounterSpecifications environment)
        {
            var hallGenerator = areaGeneratorFactory.Build(AreaTypeConstants.Hall);

            var leftPassage = hallGenerator.Generate(dungeonLevel, environment).Single();
            leftPassage.Descriptions = leftPassage.Descriptions.Union([SidePassageConstants.Left90Degrees]);

            var rightPassage = hallGenerator.Generate(dungeonLevel, environment).Single();
            rightPassage.Descriptions = rightPassage.Descriptions.Union([SidePassageConstants.Right90Degrees]);

            var maxWidth = Math.Max(leftPassage.Width, rightPassage.Width);

            leftPassage.Width = maxWidth;
            rightPassage.Width = maxWidth;

            leftPassage.CalculateSquareFeet();
            rightPassage.CalculateSquareFeet();

            return [leftPassage, rightPassage];
        }
    }
}
