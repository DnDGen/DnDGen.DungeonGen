using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class PoolsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII.A: Pools (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName => TableNameConstants.Pools;

        [Test]
        public void Pools_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 40, "None")]
        [TestCase(41, 50, "Pool")]
        [TestCase(51, 60, "Encounter")]
        [TestCase(61, 90, "Encounter and treasure")]
        [TestCase(91, 100, "Magic pool")]
        public void Pools_Percentile_ReturnsPoolContentsName(int lower, int upper, string key) => AssertPercentile(lower, upper, key);
    }
}
