using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;

namespace DnDGen.DungeonGen.Selectors
{
    internal class DungeonAreaSelector(
        IPercentileTypeAndAmountSelector typeAndAmountSelector,
        ICollectionDataSelector<AreaDataSelection> descriptorSelector,
        IAreaDataMapper mapper) : IDungeonAreaSelector
    {
        public AreaQuantity SelectFrom(string tableName)
        {
            var selection = typeAndAmountSelector.SelectFrom(Config.Name, tableName);
            var descriptor = descriptorSelector.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, selection.Type);
            var area = mapper.Map(descriptor);

            return new AreaQuantity(area, selection.Amount);
        }
    }
}
