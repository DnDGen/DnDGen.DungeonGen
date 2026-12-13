using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class ContentsDataSelection : DataSelection<ContentsDataSelection>
    {
        public IEnumerable<string> Contents { get; set; }

        public override Func<string[], ContentsDataSelection> MapTo => Map;
        public override Func<ContentsDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 1;

        public static char Delimiter => '|';

        public ContentsDataSelection()
        {
            Contents = [];
        }

        public static ContentsDataSelection Map(string[] splitData) => new()
        {
            Contents = Split(splitData[DataIndexConstants.ContentsData.Contents]),
        };

        private static IEnumerable<string> Split(string data) => data
            .Split(Delimiter)
            .Where(d => d != string.Empty);

        public static string[] Map(ContentsDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.ContentsData.Contents] = string.Join(Delimiter, selection.Contents);

            return data;
        }
    }
}
