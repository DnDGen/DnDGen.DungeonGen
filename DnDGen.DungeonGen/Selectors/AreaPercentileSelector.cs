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

            var length = dice.Roll(selection.Length);
            area.Length = length.AsSum();

            var width = dice.Roll(selection.Width);
            area.Width = width.AsSum();

            area.Contents.Miscellaneous = selection.Contents;

            return area;
        }
    }
}
