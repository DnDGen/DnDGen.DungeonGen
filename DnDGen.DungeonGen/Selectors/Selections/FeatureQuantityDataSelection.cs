using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class FeatureQuantityDataSelection : DataSelection<FeatureQuantityDataSelection>
    {
        public string MinorFeatureQuantity { get; set; }
        public string MajorFeatureQuantity { get; set; }

        public override Func<string[], FeatureQuantityDataSelection> MapTo => Map;
        public override Func<FeatureQuantityDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 2;

        public FeatureQuantityDataSelection()
        {
            MinorFeatureQuantity = "0";
            MajorFeatureQuantity = "0";
        }

        public static FeatureQuantityDataSelection Map(string[] splitData) => new()
        {
            MinorFeatureQuantity = splitData[DataIndexConstants.FeatureQuantityData.MinorFeatureQuantity],
            MajorFeatureQuantity = splitData[DataIndexConstants.FeatureQuantityData.MajorFeatureQuantity],
        };

        public static string[] Map(FeatureQuantityDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.FeatureQuantityData.MinorFeatureQuantity] = selection.MinorFeatureQuantity;
            data[DataIndexConstants.FeatureQuantityData.MajorFeatureQuantity] = selection.MajorFeatureQuantity;

            return data;
        }
    }
}
