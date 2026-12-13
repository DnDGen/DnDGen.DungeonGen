using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Mappers.Percentiles;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class LakeContentsTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.LakeContents;

        [Test]
        public override void EntriesAreComplete()
        {
            var percentileMapper = GetNewInstanceOf<PercentileMapper>();
            var lakes = percentileMapper.Map(Config.Name, TableNameConstants.Lakes);

            AssertNamesAreComplete(lakes.Values.Distinct());
        }

        [Test]
        public void None() => AssertOrderedCollection("None");

        [Test]
        public void Lake() => AssertOrderedCollection("Lake", ContentsTypeConstants.Lake);

        [Test]
        public void LakeAndEncounter() => AssertOrderedCollection("Lake and encounter", ContentsTypeConstants.Lake, ContentsTypeConstants.Encounter);

        [Test]
        public void EnchantedLake() => AssertOrderedCollection("Enchanted lake", "Enchanted lake leading to different dimension, special temple, or map");

        [Test]
        public void EnchantedLakeAndEncounter() => AssertOrderedCollection("Enchanted lake and encounter", "Enchanted lake leading to different dimension, special temple, or map", ContentsTypeConstants.Encounter);
    }
}
