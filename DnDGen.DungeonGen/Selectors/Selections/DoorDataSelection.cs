using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Selectors.Selections
{
    internal class DoorDataSelection : DataSelection<DoorDataSelection>
    {
        public IEnumerable<string> Descriptions { get; set; }
        public bool HasTrap { get; set; }
        public int StuckDC { get; set; }
        public int LockedDC { get; set; }
        public bool IsSpecial { get; set; }
        public int DcBonus { get; set; }
        public int WoodenMagicReinforcementDc { get; set; }
        public int NonWoodenMagicReinforcementDc { get; set; }

        public override Func<string[], DoorDataSelection> MapTo => Map;
        public override Func<DoorDataSelection, string[]> MapFrom => Map;
        public override int SectionCount => 8;

        public static char Delimiter => '|';

        public DoorDataSelection()
        {
            Descriptions = [];
        }

        public static DoorDataSelection Map(string[] splitData) => new()
        {
            Descriptions = Split(splitData[DataIndexConstants.DoorData.Descriptions]),
            HasTrap = Convert.ToBoolean(splitData[DataIndexConstants.DoorData.HasTrap]),
            StuckDC = Convert.ToInt32(splitData[DataIndexConstants.DoorData.StuckDC]),
            LockedDC = Convert.ToInt32(splitData[DataIndexConstants.DoorData.LockedDC]),
            IsSpecial = Convert.ToBoolean(splitData[DataIndexConstants.DoorData.IsSpecial]),
            DcBonus = Convert.ToInt32(splitData[DataIndexConstants.DoorData.DcBonus]),
            WoodenMagicReinforcementDc = Convert.ToInt32(splitData[DataIndexConstants.DoorData.WoodenMagicReinforcementDc]),
            NonWoodenMagicReinforcementDc = Convert.ToInt32(splitData[DataIndexConstants.DoorData.NonWoodenMagicReinforcementDc]),
        };

        private static IEnumerable<string> Split(string data) => data
            .Split(Delimiter)
            .Where(d => d != string.Empty);

        public static string[] Map(DoorDataSelection selection)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.DoorData.Descriptions] = string.Join(Delimiter, selection.Descriptions);
            data[DataIndexConstants.DoorData.HasTrap] = selection.HasTrap.ToString();
            data[DataIndexConstants.DoorData.StuckDC] = selection.StuckDC.ToString();
            data[DataIndexConstants.DoorData.LockedDC] = selection.LockedDC.ToString();
            data[DataIndexConstants.DoorData.IsSpecial] = selection.IsSpecial.ToString();
            data[DataIndexConstants.DoorData.DcBonus] = selection.DcBonus.ToString();
            data[DataIndexConstants.DoorData.WoodenMagicReinforcementDc] = selection.WoodenMagicReinforcementDc.ToString();
            data[DataIndexConstants.DoorData.NonWoodenMagicReinforcementDc] = selection.NonWoodenMagicReinforcementDc.ToString();

            return data;
        }
    }
}
