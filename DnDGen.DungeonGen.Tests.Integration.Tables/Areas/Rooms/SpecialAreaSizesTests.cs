using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class SpecialAreaSizesTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.B: Unusual Size (p. 171). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%). The last row, 15-20, says "roll again and add result to 9-10 above (if another 15-20 repeat the process, doubling 9-10 above, and so on)". "9-10 above" is the 2,000 sq. ft. row.
        //INFO: SpecialAreaGenerator adds 2,000 for the first roll again, 4,000 for the second, 8,000 for the third, and so on, then the size that ends the rolling. The book's wording can be read other ways, and the 2013 code added 2,000 every time.
        protected override string tableName => TableNameConstants.SpecialAreaSizes;

        [Test]
        public void SpecialAreaSizes_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 15, 500, false)]
        [TestCase(16, 30, 900, false)]
        [TestCase(31, 40, 1300, false)]
        [TestCase(41, 50, 2000, false)]
        [TestCase(51, 60, 2700, false)]
        [TestCase(61, 70, 3400, false)]
        [TestCase(71, 100, 2000, true)]
        public void SpecialAreaSizes_Percentile_ReturnsSize(int lower, int upper, int size, bool rollAgain)
        {
            var selection = new SpecialAreaSizeDataSelection
            {
                Size = size,
                RollAgain = rollAgain,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
