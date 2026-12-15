using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class ExitDataSelection : DataSelection<ExitDataSelection>
    {
        public string Type { get; set; }
        public int AreaSizeThreshold { get; set; }
        public string Quantity { get; set; }

        public override Func<string[], ExitDataSelection> MapTo => Map;
        public override Func<ExitDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 3;

        public ExitDataSelection()
        {
            Type = string.Empty;
            Quantity = "0";
        }

        public static ExitDataSelection Map(string[] splitData) => new()
        {
            Type = splitData[DataIndexConstants.ExitData.Type],
            AreaSizeThreshold = Convert.ToInt32(splitData[DataIndexConstants.ExitData.AreaSizeThreshold]),
            Quantity = splitData[DataIndexConstants.ExitData.Quantity],
        };

        public static string[] Map(ExitDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.ExitData.Type] = selection.Type;
            data[DataIndexConstants.ExitData.AreaSizeThreshold] = selection.AreaSizeThreshold.ToString();
            data[DataIndexConstants.ExitData.Quantity] = selection.Quantity;

            return data;
        }
    }
}
