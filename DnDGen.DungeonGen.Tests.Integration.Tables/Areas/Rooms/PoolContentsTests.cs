using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Mappers.Percentiles;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class PoolContentsTests : CollectionTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII.A: Pools (p. 172): no pool, pool with no monster, pool with a monster, pool with a monster and treasure, or a magic pool (Table VIII.C).
        protected override string tableName => TableNameConstants.PoolContents;

        [Test]
        public void PoolContents_Names_AreComplete()
        {
            var percentileMapper = GetNewInstanceOf<PercentileMapper>();
            var pools = percentileMapper.Map(Config.Name, TableNameConstants.Pools);

            AssertNamesAreComplete(pools.Values.Distinct());
        }

        [TestCase("None")]
        [TestCase("Pool", "Pool")]
        [TestCase("Encounter", ContentsTypeConstants.Encounter)]
        [TestCase("Encounter and treasure", ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure)]
        [TestCase("Magic pool", ContentsConstants.MagicPool)]
        public void PoolContents_Name_ContainsEntries(string name, params string[] entries) => AssertOrderedCollection(name, entries);
    }
}
