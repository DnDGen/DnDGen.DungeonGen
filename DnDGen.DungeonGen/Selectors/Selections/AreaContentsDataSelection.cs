using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class AreaContentsDataSelection : DataSelection<AreaContentsDataSelection>
    {
        public IEnumerable<string> Contents { get; set; }
        public string MinorFeatureQuantity { get; set; }
        public string MajorFeatureQuantity { get; set; }

        public override Func<string[], AreaContentsDataSelection> MapTo => Map;
        public override Func<AreaContentsDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 3;

        public static char Delimiter => '|';

        public AreaContentsDataSelection()
        {
            Contents = [];
            MinorFeatureQuantity = "0";
            MajorFeatureQuantity = "0";
        }

        public static AreaContentsDataSelection Map(string[] splitData) => new()
        {
            Contents = Split(splitData[DataIndexConstants.AreaContentsData.Contents]),
            MinorFeatureQuantity = splitData[DataIndexConstants.AreaContentsData.MinorFeatureQuantity],
            MajorFeatureQuantity = splitData[DataIndexConstants.AreaContentsData.MajorFeatureQuantity],
        };

        private static IEnumerable<string> Split(string data) => data
            .Split(Delimiter)
            .Where(d => d != string.Empty);

        public static string[] Map(AreaContentsDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.AreaContentsData.Contents] = string.Join(Delimiter, selection.Contents);
            data[DataIndexConstants.AreaContentsData.MinorFeatureQuantity] = selection.MinorFeatureQuantity;
            data[DataIndexConstants.AreaContentsData.MajorFeatureQuantity] = selection.MajorFeatureQuantity;

            return data;
        }
    }
}
