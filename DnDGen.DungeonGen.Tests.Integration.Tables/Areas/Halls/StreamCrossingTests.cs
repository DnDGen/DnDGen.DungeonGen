using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class StreamCrossingTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III.B: Special Passage, footnote ** (p. 170): a stream is bridged 75% of the time and is an obstacle 25%.
        protected override string tableName
        {
            get
            {
                return TableNameConstants.StreamCrossing;
            }
        }

        [Test]
        public void StreamCrossing_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 25, "")]
        [TestCase(26, 100, "Bridge")]
        public void StreamCrossing_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
