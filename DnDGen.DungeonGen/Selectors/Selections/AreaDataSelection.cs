using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class AreaDataSelection : DataSelection<AreaDataSelection>
    {
        public string Type { get; set; }
        public IEnumerable<string> Descriptions { get; set; }
        public IEnumerable<string> Contents { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }

        public override Func<string[], AreaDataSelection> MapTo => Map;
        public override Func<AreaDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 5;

        public static char Delimiter => '|';

        public AreaDataSelection()
        {
            Type = string.Empty;
            Descriptions = [];
            Contents = [];
            Length = "0";
            Width = "0";
        }

        public static AreaDataSelection Map(string[] splitData) => new()
        {
            Type = splitData[DataIndexConstants.AreaData.Type],
            Descriptions = Split(splitData[DataIndexConstants.AreaData.Descriptions]),
            Contents = Split(splitData[DataIndexConstants.AreaData.Contents]),
            Length = splitData[DataIndexConstants.AreaData.Length],
            Width = splitData[DataIndexConstants.AreaData.Width],
        };

        private static IEnumerable<string> Split(string data) => data
            .Split(Delimiter)
            .Where(d => d != string.Empty);

        public static string[] Map(AreaDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.AreaData.Type] = selection.Type;
            data[DataIndexConstants.AreaData.Descriptions] = string.Join(Delimiter, selection.Descriptions);
            data[DataIndexConstants.AreaData.Contents] = string.Join(Delimiter, selection.Contents);
            data[DataIndexConstants.AreaData.Length] = selection.Length;
            data[DataIndexConstants.AreaData.Width] = selection.Width;

            return data;
        }
    }
}
