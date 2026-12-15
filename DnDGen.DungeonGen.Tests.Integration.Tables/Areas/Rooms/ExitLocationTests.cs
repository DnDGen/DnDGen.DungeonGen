using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class ExitLocationTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.D: Exit Location (p. 171). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.ExitLocation;
            }
        }

        [Test]
        public void ExitLocation_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 35, "Opposite wall")]
        [TestCase(36, 60, "Left wall")]
        [TestCase(61, 85, "Right wall")]
        [TestCase(86, 100, "Same wall")]
        public void ExitLocation_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
