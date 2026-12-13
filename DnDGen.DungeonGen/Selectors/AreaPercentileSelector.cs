using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;

namespace DnDGen.DungeonGen.Selectors
{
    internal class AreaPercentileSelector(IPercentileDataSelector<AreaDataSelection> innerSelector, Dice dice) : IAreaPercentileSelector
    {
        public Area SelectFrom(string tableName)
        {
            var selection = innerSelector.SelectFrom(Config.Name, tableName);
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
