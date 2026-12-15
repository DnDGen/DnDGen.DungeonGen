using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class SpecialHallTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III.B: Special Passage (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%). A hall's length here is the width of the river, stream, or chasm plus 20.
        protected override string tableName
        {
            get
            {
                return string.Format(TableNameConstants.SpecialAREA, AreaTypeConstants.Hall);
            }
        }

        [Test]
        public void SpecialHall_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 20, AreaTypeConstants.Hall, new string[0], new[] { "Columns down center" }, 30, 40)]
        [TestCase(21, 35, AreaTypeConstants.Hall, new string[0], new[] { "Double row of columns" }, 30, 40)]
        [TestCase(36, 50, AreaTypeConstants.Hall, new string[0], new[] { "Double row of columns" }, 30, 50)]
        [TestCase(51, 60, AreaTypeConstants.Hall, new string[0], new[] { ContentsConstants.Gallery }, 30, 50)]
        [TestCase(61, 75, AreaTypeConstants.Hall, new string[0], new[] { ContentsConstants.Stream }, 30, 10)]
        [TestCase(76, 85, AreaTypeConstants.Hall, new string[0], new[] { ContentsConstants.River }, 40, 10)]
        [TestCase(86, 90, AreaTypeConstants.Hall, new string[0], new[] { ContentsConstants.River }, 60, 10)]
        [TestCase(91, 95, AreaTypeConstants.Hall, new string[0], new[] { ContentsConstants.River }, 80, 10)]
        [TestCase(96, 100, AreaTypeConstants.Hall, new string[0], new[] { ContentsConstants.Chasm }, 40, 10)]
        public void SpecialHall_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
