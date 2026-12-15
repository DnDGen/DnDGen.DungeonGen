using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromHallTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table I: Periodic Check (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: After a door, the book checks this table again (Table II, footnote *), and a door result adds another door. DungeonGenerator does that check, so a door is one door here.
        protected override string tableName => TableNameConstants.DungeonAreaFromHall;

        [Test]
        public void DungeonAreaFromHall_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 10, "Hall")]
        [TestCase(11, 25, "Door")]
        [TestCase(26, 50, "Side passage")]
        [TestCase(51, 65, "Turn")]
        [TestCase(66, 80, "Chamber")]
        [TestCase(81, 85, "Stairs")]
        [TestCase(86, 90, "Dead end")]
        [TestCase(91, 95, "General, trap")]
        [TestCase(96, 100, "General, encounter")]
        public void DungeonAreaFromHall_Percentile_ReturnsDescriptor(int lower, int upper, string descriptor)
            => AssertPercentile(lower, upper, descriptor);
    }
}
