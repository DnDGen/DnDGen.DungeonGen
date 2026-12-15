using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Treasures
{
    [TestFixture]
    public class TreasureConcealmentTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.J: Treasure Is Hidden By/In (p. 171). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: Differs from the book: its 16-20 result (25%), "in a secret room nearby", is 10% here, and the other 15% is not hidden.
        protected override string tableName
        {
            get
            {
                return TableNameConstants.TreasureConcealment;
            }
        }

        [Test]
        public void TreasureConcealment_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 15, "Invisibility spell")]
        [TestCase(16, 25, "Illusion")]
        [TestCase(26, 30, "In a secret place under the container")]
        [TestCase(31, 40, "In a secret compartment in the container")]
        [TestCase(41, 45, "Inside an ordinary item in plain view")]
        [TestCase(46, 50, "Disguised to appear as something else")]
        [TestCase(51, 55, "Under a heap of trash/dung")]
        [TestCase(56, 65, "Under a loose stone in the floor")]
        [TestCase(66, 75, "Behind a loose stone in the wall")]
        [TestCase(76, 85, "In a secret room nearby")]
        [TestCase(86, 100, "")]
        public void TreasureConcealment_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
