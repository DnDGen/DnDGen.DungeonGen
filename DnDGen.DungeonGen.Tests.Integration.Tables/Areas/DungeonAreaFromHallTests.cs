using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromHallTests : TypeAndAmountPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table I: Periodic Check (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: Differs from the book: after a door, the book checks this table again, and each check has a 3 in 20 chance of another door. Here a door result gives 1d3 doors.
        protected override string tableName => TableNameConstants.DungeonAreaFromHall;

        [Test]
        public void DungeonAreaFromHall_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 10, "Hall", "1")]
        [TestCase(11, 25, "Door", "1d3")]
        [TestCase(26, 50, "Side passage", "1")]
        [TestCase(51, 65, "Turn", "1")]
        [TestCase(66, 80, "Chamber", "1")]
        [TestCase(81, 85, "Stairs", "1")]
        [TestCase(86, 90, "Dead end", "1")]
        [TestCase(91, 95, "General, trap", "1")]
        [TestCase(96, 100, "General, encounter", "1")]
        public void DungeonAreaFromHall_Percentile_ReturnsDescriptorAndQuantity(int lower, int upper, string descriptor, string roll)
            => AssertTypeAndAmountPercentile(lower, upper, descriptor, roll);
    }
}
