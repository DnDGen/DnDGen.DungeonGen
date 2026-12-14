using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Selectors.Percentiles;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Generators.AreaGenerators
{
    internal class DoorGenerator(IPercentileDataSelector<DoorDataSelection> doorSelector) : AreaGenerator
    {
        public string AreaType => AreaTypeConstants.Door;

        public IEnumerable<Area> Generate(int dungeonLevel, EncounterSpecifications environment)
        {
            var selectedDoor = doorSelector.SelectFrom(Config.Name, TableNameConstants.DoorTypes);
            var specialDoor = selectedDoor;

            if (selectedDoor.IsSpecial)
                selectedDoor = SelectNonSpecialDoor();

            var descriptions = selectedDoor.Descriptions;
            var stuckDc = selectedDoor.StuckDC;
            var lockedDc = selectedDoor.LockedDC;

            if (specialDoor.IsSpecial)
            {
                descriptions = descriptions.Union(specialDoor.Descriptions);
                stuckDc = ApplySpecialDoor(specialDoor, selectedDoor, stuckDc);
                lockedDc = ApplySpecialDoor(specialDoor, selectedDoor, lockedDc);
            }

            if (stuckDc > 0)
                descriptions = descriptions.Union([$"Stuck (Break DC {stuckDc})"]);

            if (lockedDc > 0)
                descriptions = descriptions.Union([$"Locked (Break DC {lockedDc})"]);

            var door = new Area
            {
                Type = AreaTypeConstants.Door,
                Descriptions = descriptions,
            };

            if (selectedDoor.HasTrap)
                door.Contents.Miscellaneous = [ContentsTypeConstants.Trap];

            return [door];
        }

        private DoorDataSelection SelectNonSpecialDoor()
        {
            var door = doorSelector.SelectFrom(Config.Name, TableNameConstants.DoorTypes);

            while (door.IsSpecial)
                door = doorSelector.SelectFrom(Config.Name, TableNameConstants.DoorTypes);

            return door;
        }

        private static int ApplySpecialDoor(DoorDataSelection specialDoor, DoorDataSelection door, int dc)
        {
            if (dc <= 0)
                return dc;

            var isWooden = door.Descriptions.Contains(DescriptionConstants.Wooden);
            var dcOverride = isWooden ? specialDoor.WoodenDcOverride : specialDoor.NonWoodenDcOverride;

            if (dcOverride > 0)
                return dcOverride;

            return dc + specialDoor.DcBonus;
        }
    }
}
