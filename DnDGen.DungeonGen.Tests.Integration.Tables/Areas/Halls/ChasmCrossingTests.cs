using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class ChasmCrossingTests : PercentileTests
    {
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
