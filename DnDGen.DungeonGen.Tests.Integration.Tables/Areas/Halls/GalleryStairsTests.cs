using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class GalleryStairsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III.B: Special Passage, footnote * (p. 170): stairs up to the gallery are at the end of the passage (1-15) or the beginning (16-20).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.GalleryStairs;
            }
        }

        [Test]
        public void GalleryStairs_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 75, ContentsConstants.GalleryStairs_End)]
        [TestCase(76, 100, ContentsConstants.GalleryStairs_Beginning)]
        public void GalleryStairs_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
