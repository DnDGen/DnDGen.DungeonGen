using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class HallsTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III.A: Passage Width (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName => TableNameConstants.Halls;

        [Test]
        public void Halls_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 60, AreaTypeConstants.Hall, new string[0], new string[0], 30, 10)]
        [TestCase(61, 80, AreaTypeConstants.Hall, new string[0], new string[0], 30, 20)]
        [TestCase(81, 85, AreaTypeConstants.Hall, new string[0], new string[0], 30, 30)]
        [TestCase(86, 90, AreaTypeConstants.Hall, new string[0], new string[0], 30, 5)]
        [TestCase(91, 100, AreaTypeConstants.Special, new string[0], new string[0], 0, 0)]
        public void Halls_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
