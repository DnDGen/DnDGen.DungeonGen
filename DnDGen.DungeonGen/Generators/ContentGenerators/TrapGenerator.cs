using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Selectors.Percentiles;

namespace DnDGen.DungeonGen.Generators.ContentGenerators
{
    internal class TrapGenerator(IPercentileDataSelector<TrapDataSelection> trapSelector) : ITrapGenerator
    {
        public Trap Generate(int partyLevel)
        {
            var selectedTrap = SelectTrap(partyLevel);

            return new Trap
            {
                Name = selectedTrap.Name,
                Descriptions = selectedTrap.Descriptions,
                SearchDC = selectedTrap.SearchDC,
                DisableDeviceDC = selectedTrap.DisableDeviceDC,
                ChallengeRating = selectedTrap.ChallengeRating,
            };
        }

        private TrapDataSelection SelectTrap(int partyLevel)
        {
            if (partyLevel <= 6)
                return trapSelector.SelectFrom(Config.Name, TableNameConstants.LowLevelTraps);

            if (partyLevel <= 12)
                return trapSelector.SelectFrom(Config.Name, TableNameConstants.MidLevelTraps);

            return trapSelector.SelectFrom(Config.Name, TableNameConstants.HighLevelTraps);
        }
    }
}
