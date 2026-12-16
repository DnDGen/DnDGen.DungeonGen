using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class MagicPoolTeleportationDestinationsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII.C: Magic Pools, the transporter pool's destination (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.MagicPoolTeleportationDestinations;
            }
        }

        [Test]
        public void MagicPoolTeleportationDestinations_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 35, "Back to the surface or outside")]
        [TestCase(36, 60, "Somewhere on the same level")]
        [TestCase(61, 80, "Somewhere down one level")]
        [TestCase(81, 100, "100 miles away, outdoors")]
        public void MagicPoolTeleportationDestinations_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
