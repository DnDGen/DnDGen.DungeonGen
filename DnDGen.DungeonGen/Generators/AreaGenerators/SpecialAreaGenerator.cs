using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Selectors.Percentiles;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.AreaGenerators
{
    internal class SpecialAreaGenerator : IAreaGenerator
    {
        public string AreaType
        {
            get { return AreaTypeConstants.Special; }
        }

        private readonly IPercentileDataSelector<SpecialAreaSizeDataSelection> sizeSelector;
        private readonly IPercentileSelector percentileSelector;
        private readonly IPoolGenerator poolGenerator;
        private readonly IAreaGeneratorFactory areaGeneratorFactory;

        public SpecialAreaGenerator(
            IPercentileDataSelector<SpecialAreaSizeDataSelection> sizeSelector,
            IPercentileSelector percentileSelector,
            IPoolGenerator poolGenerator,
            IAreaGeneratorFactory areaGeneratorFactory)
        {
            this.sizeSelector = sizeSelector;
            this.percentileSelector = percentileSelector;
            this.poolGenerator = poolGenerator;
            this.areaGeneratorFactory = areaGeneratorFactory;
        }

        public IEnumerable<Area> Generate(int dungeonLevel, EncounterSpecifications environment)
        {
            var shape = percentileSelector.SelectFrom(Config.Name, TableNameConstants.SpecialAreaShapes);

            if (shape == AreaTypeConstants.Cave)
            {
                var caveGenerator = areaGeneratorFactory.Build(AreaTypeConstants.Cave);
                var caves = caveGenerator.Generate(dungeonLevel, environment);
                return caves;
            }

            var area = new Area();
            area.Width = 1;
            area.Descriptions = new[] { shape };

            SpecialAreaSizeDataSelection size;

            do
            {
                size = sizeSelector.SelectFrom(Config.Name, TableNameConstants.SpecialAreaSizes);
                area.Length += size.Size;
            } while (size.RollAgain);

            //INFO: A width of 1 means the length is the area in square feet
            area.CalculateSquareFeet();

            if (area.Descriptions.Contains(DescriptionConstants.Circular))
            {
                area.Contents.Pool = poolGenerator.Generate(environment);
            }

            return [area];
        }
    }
}
