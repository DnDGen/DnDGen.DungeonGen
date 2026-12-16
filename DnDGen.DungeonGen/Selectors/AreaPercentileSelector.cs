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
            return Area.From(selection, dice);
        }
    }
}
