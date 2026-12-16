using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class ExitDirectionTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.E: Exit Direction (p. 171). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.ExitDirection;
            }
        }

        [Test]
        public void ExitDirection_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 80, "Straight ahead")]
        [TestCase(81, 90, "45 degrees left")]
        [TestCase(91, 100, "45 degrees right")]
        public void ExitDirection_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
