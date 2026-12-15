using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class RiverCrossingTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III.B: Special Passage, footnote *** (p. 170): a river is bridged 50%, has a boat 25%, and is an obstacle 25%.
        protected override string tableName
        {
            get
            {
                return TableNameConstants.RiverCrossing;
            }
        }

        [Test]
        public void RiverCrossing_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 25, "Boat")]
        [TestCase(26, 75, "Bridge")]
        [TestCase(76, 100, "")]
        public void RiverCrossing_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
