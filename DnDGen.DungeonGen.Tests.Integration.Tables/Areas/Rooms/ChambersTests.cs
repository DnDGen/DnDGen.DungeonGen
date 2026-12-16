using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    public class ChambersTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V: Chambers and Rooms Shape and Size, chamber column (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName => TableNameConstants.Chambers;

        [Test]
        public void Chambers_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 20, AreaTypeConstants.Chamber, new string[0], new string[0], 20, 20)]
        [TestCase(21, 30, AreaTypeConstants.Chamber, new string[0], new string[0], 30, 30)]
        [TestCase(31, 40, AreaTypeConstants.Chamber, new string[0], new string[0], 40, 40)]
        [TestCase(41, 65, AreaTypeConstants.Chamber, new string[0], new string[0], 20, 30)]
        [TestCase(66, 75, AreaTypeConstants.Chamber, new string[0], new string[0], 30, 50)]
        [TestCase(76, 85, AreaTypeConstants.Chamber, new string[0], new string[0], 40, 60)]
        [TestCase(86, 100, AreaTypeConstants.Special, new string[0], new string[0], 0, 0)]
        public void Chambers_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
