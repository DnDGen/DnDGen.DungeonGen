using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class SpecialAreaSizeDataSelection : DataSelection<SpecialAreaSizeDataSelection>
    {
        public int Size { get; set; }
        public bool RollAgain { get; set; }

        public override Func<string[], SpecialAreaSizeDataSelection> MapTo => Map;
        public override Func<SpecialAreaSizeDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 2;

        public static SpecialAreaSizeDataSelection Map(string[] splitData) => new()
        {
            Size = Convert.ToInt32(splitData[DataIndexConstants.SpecialAreaSizeData.Size]),
            RollAgain = Convert.ToBoolean(splitData[DataIndexConstants.SpecialAreaSizeData.RollAgain]),
        };

        public static string[] Map(SpecialAreaSizeDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.SpecialAreaSizeData.Size] = selection.Size.ToString();
            data[DataIndexConstants.SpecialAreaSizeData.RollAgain] = selection.RollAgain.ToString();

            return data;
        }
    }
}
