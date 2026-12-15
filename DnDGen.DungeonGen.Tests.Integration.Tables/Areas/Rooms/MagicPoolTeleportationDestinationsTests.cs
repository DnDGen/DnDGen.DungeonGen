using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class MagicPoolTeleportationDestinationsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII.C: Magic Pools, the transporter pool's destination (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: Differs from the book: "elsewhere on the level" and "1 level down" are each split into a same-every-time and a different-every-time result.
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
        [TestCase(36, 50, "Somewhere on the same level (same every time)")]
        [TestCase(51, 60, "Somewhere on the same level (different every time)")]
        [TestCase(61, 75, "Somewhere down one level (same every time)")]
        [TestCase(76, 80, "Somewhere down one level (different every time)")]
        [TestCase(81, 100, "100 miles away, outdoors")]
        public void MagicPoolTeleportationDestinations_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
