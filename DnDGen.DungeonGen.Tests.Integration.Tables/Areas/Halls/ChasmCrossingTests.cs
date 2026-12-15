using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class ChasmCrossingTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III.B: Special Passage, footnote **** (p. 170): a chasm is bridged 50%, has a jumping place 5'-10' wide 25%, and is an obstacle 25%.
        //INFO: Differs from the book: there is no obstacle row, so the bridge row has 75% (the book's bridge 50% and obstacle 25%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.ChasmCrossing;
            }
        }

        [Test]
        public void ChasmCrossing_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 25, "Jumping place 1d6+4 feet across")]
        [TestCase(26, 100, "Bridge")]
        public void ChasmCrossing_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
