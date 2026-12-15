using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromDoorTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table II: Doors, "Space Beyond Door Is" (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: The book words its "45 degrees ahead/behind" rows from the point of view of someone facing forward in the hallway. They are "Hall, 45 degrees left" and "Hall, 45 degrees right" here, from the point of view of someone facing the door.
        protected override string tableName => TableNameConstants.DungeonAreaFromDoor;

        [Test]
        public void DungeonAreaFromDoor_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 20, "Parallel passage")]
        [TestCase(21, 40, "Hall, straight ahead")]
        [TestCase(41, 45, "Hall, 45 degrees left")]
        [TestCase(46, 50, "Hall, 45 degrees right")]
        [TestCase(51, 90, "Room")]
        [TestCase(91, 100, "Chamber")]
        public void DungeonAreaFromDoor_Percentile_ReturnsDescriptor(int lower, int upper, string descriptor)
            => AssertPercentile(lower, upper, descriptor);
    }
}
