using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class SpecialAreaSizesTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.B: Unusual Size (p. 171). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%). The last row is "roll again and add the result to the 2,000 sq. ft. row".
        protected override string tableName => TableNameConstants.SpecialAreaSizes;

        [Test]
        public void SpecialAreaSizes_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 15, "", new string[0], new string[0], 500, 0)]
        [TestCase(16, 30, "", new string[0], new string[0], 900, 0)]
        [TestCase(31, 40, "", new string[0], new string[0], 1300, 0)]
        [TestCase(41, 50, "", new string[0], new string[0], 2000, 0)]
        [TestCase(51, 60, "", new string[0], new string[0], 2700, 0)]
        [TestCase(61, 70, "", new string[0], new string[0], 3400, 0)]
        [TestCase(71, 100, "", new string[0], new string[0], 0, 2000)]
        public void SpecialAreaSizes_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
