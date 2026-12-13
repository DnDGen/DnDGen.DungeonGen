using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Percentiles;

namespace DnDGen.DungeonGen.Selectors
{
    internal class AreaPercentileSelector(IPercentileDataSelector<AreaDataSelection> innerSelector, IAreaDataMapper mapper) : IAreaPercentileSelector
    {
        public Area SelectFrom(string tableName)
        {
            var selection = innerSelector.SelectFrom(Config.Name, tableName);
            return mapper.Map(selection);
        }
    }
}
