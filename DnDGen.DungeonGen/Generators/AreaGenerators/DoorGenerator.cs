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
            var specialDoors = new List<DoorDataSelection>();
            var selectedDoor = doorSelector.SelectFrom(Config.Name, TableNameConstants.DoorTypes);

            while (selectedDoor.IsSpecial)
            {
                specialDoors.Add(selectedDoor);
                selectedDoor = doorSelector.SelectFrom(Config.Name, TableNameConstants.DoorTypes);
            }

            specialDoors = [.. specialDoors.DistinctBy(d => string.Join(DoorDataSelection.Delimiter, d.Descriptions))];

            var descriptions = selectedDoor.Descriptions.Union(specialDoors.SelectMany(d => d.Descriptions));
            var stuckDc = ApplySpecialDoors(specialDoors, selectedDoor, selectedDoor.StuckDC);
            var lockedDc = ApplySpecialDoors(specialDoors, selectedDoor, selectedDoor.LockedDC);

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

        private static int ApplySpecialDoors(IEnumerable<DoorDataSelection> specialDoors, DoorDataSelection door, int dc)
        {
            if (dc <= 0)
                return dc;

            var isWooden = door.Descriptions.Contains(DescriptionConstants.Wooden);
            var magicReinforcementDcs = specialDoors
                .Select(d => isWooden ? d.WoodenMagicReinforcementDc : d.NonWoodenMagicReinforcementDc)
                .Where(reinforcedDc => reinforcedDc > 0);
            var baseDc = magicReinforcementDcs.DefaultIfEmpty(dc).Max();

            return baseDc + specialDoors.Sum(d => d.DcBonus);
        }
    }
}
