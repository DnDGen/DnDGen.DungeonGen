using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class MagicPoolPowersTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII.C: Magic Pools (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.MagicPoolPowers;
            }
        }

        [Test]
        public void MagicPoolPowers_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 22, "Changes gold to platinum one time")]
        [TestCase(23, 40, "Changes gold to lead one time")]
        [TestCase(41, 75, "Changes a stat (random per character, once per character: 50% raise, 50% lower, random stat (1d6), adjusted 1d3 points)")]
        [TestCase(76, 85, ContentsConstants.LikesAlignment)]
        [TestCase(86, 100, ContentsConstants.TeleportationPool)]
        public void MagicPoolPowers_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
