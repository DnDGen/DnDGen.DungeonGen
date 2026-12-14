using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class RiverCrossingTests : PercentileTests
    {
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
        [TestCase(26, 100, "Bridge")]
        public void RiverCrossing_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
