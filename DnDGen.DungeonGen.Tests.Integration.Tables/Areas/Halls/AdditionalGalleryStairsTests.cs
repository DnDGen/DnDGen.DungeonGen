using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class AdditionalGalleryStairsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III.B: Special Passage, footnote * (p. 170): end stairs are replaced (1-10) or supplemented (11-20).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.AdditionalGalleryStairs;
            }
        }

        [Test]
        public void AdditionalGalleryStairs_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 50, "")]
        [TestCase(51, 100, ContentsConstants.GalleryStairs_End)]
        public void AdditionalGalleryStairs_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
