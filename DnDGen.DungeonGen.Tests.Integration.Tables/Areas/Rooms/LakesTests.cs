using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class LakesTests : PercentileTests
    {
        protected override string tableName => TableNameConstants.Lakes;

        [Test]
        public void Lakes_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 50, "None")]
        [TestCase(51, 75, "Lake")]
        [TestCase(76, 90, "Lake and encounter")]
        [TestCase(91, 99, "Enchanted lake and encounter")]
        [TestCase(100, 100, "Enchanted lake")]
        public void Lakes_Percentile_ReturnsLakeContentsName(int lower, int upper, string key) => AssertPercentile(lower, upper, key);
    }
}
