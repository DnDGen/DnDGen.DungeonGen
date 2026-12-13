using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class TrapDataSelection : DataSelection<TrapDataSelection>
    {
        public string Name { get; set; }
        public IEnumerable<string> Descriptions { get; set; }
        public int ChallengeRating { get; set; }
        public int SearchDC { get; set; }
        public int DisableDeviceDC { get; set; }

        public override Func<string[], TrapDataSelection> MapTo => Map;
        public override Func<TrapDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 5;

        public static char Delimiter => '|';

        public TrapDataSelection()
        {
            Name = string.Empty;
            Descriptions = [];
        }

        public static TrapDataSelection Map(string[] splitData)
        {
            return new TrapDataSelection
            {
                Name = splitData[DataIndexConstants.TrapData.Name],
                Descriptions = Split(splitData[DataIndexConstants.TrapData.Descriptions]),
                ChallengeRating = Convert.ToInt32(splitData[DataIndexConstants.TrapData.ChallengeRating]),
                SearchDC = Convert.ToInt32(splitData[DataIndexConstants.TrapData.SearchDC]),
                DisableDeviceDC = Convert.ToInt32(splitData[DataIndexConstants.TrapData.DisableDeviceDC]),
            };
        }

        private static IEnumerable<string> Split(string data)
        {
            return data
                .Split(Delimiter)
                .Where(d => d != string.Empty);
        }

        public static string[] Map(TrapDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.TrapData.Name] = selection.Name;
            data[DataIndexConstants.TrapData.Descriptions] = string.Join(Delimiter, selection.Descriptions);
            data[DataIndexConstants.TrapData.ChallengeRating] = selection.ChallengeRating.ToString();
            data[DataIndexConstants.TrapData.SearchDC] = selection.SearchDC.ToString();
            data[DataIndexConstants.TrapData.DisableDeviceDC] = selection.DisableDeviceDC.ToString();

            return data;
        }
    }
}
