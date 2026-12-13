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
        protected override string tableName => TableNameConstants.PoolContents;

        [Test]
        public override void EntriesAreComplete()
        {
            var percentileMapper = GetNewInstanceOf<PercentileMapper>();
            var pools = percentileMapper.Map(Config.Name, TableNameConstants.Pools);

            AssertNamesAreComplete(pools.Values.Distinct());
        }

        [Test]
        public void None() => AssertOrderedCollection("None");

        [Test]
        public void Pool() => AssertOrderedCollection("Pool", "Pool");

        [Test]
        public void Encounter() => AssertOrderedCollection("Encounter", ContentsTypeConstants.Encounter);

        [Test]
        public void EncounterAndTreasure() => AssertOrderedCollection("Encounter and treasure", ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure);

        [Test]
        public void MagicPool() => AssertOrderedCollection("Magic pool", ContentsConstants.MagicPool);
    }
}
