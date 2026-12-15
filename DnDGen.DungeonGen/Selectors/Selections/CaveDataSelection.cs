using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class CaveDataSelection : DataSelection<CaveDataSelection>
    {
        public IEnumerable<string> Contents { get; set; }
        public string Length { get; set; }
        public string Width { get; set; }
        public bool HasSecondCavern { get; set; }
        public string SecondCavernLength { get; set; }
        public string SecondCavernWidth { get; set; }
        public IEnumerable<string> SecondCavernContents { get; set; }

        public override Func<string[], CaveDataSelection> MapTo => Map;
        public override Func<CaveDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 7;

        public static char Delimiter => '|';

        public CaveDataSelection()
        {
            Contents = [];
            Length = "0";
            Width = "0";
            SecondCavernLength = "0";
            SecondCavernWidth = "0";
            SecondCavernContents = [];
        }

        public static CaveDataSelection Map(string[] splitData) => new()
        {
            Contents = Split(splitData[DataIndexConstants.CaveData.Contents]),
            Length = splitData[DataIndexConstants.CaveData.Length],
            Width = splitData[DataIndexConstants.CaveData.Width],
            HasSecondCavern = Convert.ToBoolean(splitData[DataIndexConstants.CaveData.HasSecondCavern]),
            SecondCavernLength = splitData[DataIndexConstants.CaveData.SecondCavernLength],
            SecondCavernWidth = splitData[DataIndexConstants.CaveData.SecondCavernWidth],
            SecondCavernContents = Split(splitData[DataIndexConstants.CaveData.SecondCavernContents]),
        };

        private static IEnumerable<string> Split(string data) => data
            .Split(Delimiter)
            .Where(d => d != string.Empty);

        public static string[] Map(CaveDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CaveData.Contents] = string.Join(Delimiter, selection.Contents);
            data[DataIndexConstants.CaveData.Length] = selection.Length;
            data[DataIndexConstants.CaveData.Width] = selection.Width;
            data[DataIndexConstants.CaveData.HasSecondCavern] = selection.HasSecondCavern.ToString();
            data[DataIndexConstants.CaveData.SecondCavernLength] = selection.SecondCavernLength;
            data[DataIndexConstants.CaveData.SecondCavernWidth] = selection.SecondCavernWidth;
            data[DataIndexConstants.CaveData.SecondCavernContents] = string.Join(Delimiter, selection.SecondCavernContents);

            return data;
        }
    }
}
