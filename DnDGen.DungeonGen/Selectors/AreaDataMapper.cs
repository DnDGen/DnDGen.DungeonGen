using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.RollGen;

namespace DnDGen.DungeonGen.Selectors
{
    internal class AreaDataMapper(Dice dice) : IAreaDataMapper
    {
        public Area Map(AreaDataSelection selection)
        {
            var area = new Area
            {
                Type = selection.Type,
                Descriptions = selection.Descriptions,
            };

            area.Length = dice.Roll(selection.Length).AsSum();
            area.Width = dice.Roll(selection.Width).AsSum();
            area.Contents.Miscellaneous = selection.Contents;

            return area;
        }
    }
}
