using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromDoorTests : TypeAndAmountPercentileTests
    {
        protected override string tableName => TableNameConstants.DungeonAreaFromDoor;

        [Test]
        public void DungeonAreaFromDoor_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 20, "Parallel passage", "1")]
        [TestCase(21, 40, "Hall, straight ahead", "1")]
        [TestCase(41, 45, "Hall, 45 degrees left", "1")]
        [TestCase(46, 50, "Hall, 45 degrees right", "1")]
        [TestCase(51, 90, "Room", "1")]
        [TestCase(91, 100, "Chamber", "1")]
        public void DungeonAreaFromDoor_Percentile_ReturnsDescriptorAndQuantity(int lower, int upper, string descriptor, string roll)
            => AssertTypeAndAmountPercentile(lower, upper, descriptor, roll);
    }
}
