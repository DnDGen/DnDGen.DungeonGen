using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class StairsDataSelection : DataSelection<StairsDataSelection>
    {
        public IEnumerable<string> Descriptions { get; set; }
        public bool HasChamber { get; set; }
        public int LevelChange { get; set; }
        public int DeadEndChance { get; set; }

        public override Func<string[], StairsDataSelection> MapTo => Map;
        public override Func<StairsDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 4;

        public static char Delimiter => '|';

        public StairsDataSelection()
        {
            Descriptions = [];
        }

        public static StairsDataSelection Map(string[] splitData) => new()
        {
            Descriptions = Split(splitData[DataIndexConstants.StairsData.Descriptions]),
            HasChamber = Convert.ToBoolean(splitData[DataIndexConstants.StairsData.HasChamber]),
            LevelChange = Convert.ToInt32(splitData[DataIndexConstants.StairsData.LevelChange]),
            DeadEndChance = Convert.ToInt32(splitData[DataIndexConstants.StairsData.DeadEndChance]),
        };

        private static IEnumerable<string> Split(string data) => data
            .Split(Delimiter)
            .Where(d => d != string.Empty);

        public static string[] Map(StairsDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.StairsData.Descriptions] = string.Join(Delimiter, selection.Descriptions);
            data[DataIndexConstants.StairsData.HasChamber] = selection.HasChamber.ToString();
            data[DataIndexConstants.StairsData.LevelChange] = selection.LevelChange.ToString();
            data[DataIndexConstants.StairsData.DeadEndChance] = selection.DeadEndChance.ToString();

            return data;
        }
    }
}
