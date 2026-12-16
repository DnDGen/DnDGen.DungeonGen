using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class RoomsTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V: Chambers and Rooms Shape and Size, room column (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName => TableNameConstants.Rooms;

        [Test]
        public void Rooms_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 10, AreaTypeConstants.Room, new string[0], new string[0], 10, 10)]
        [TestCase(11, 20, AreaTypeConstants.Room, new string[0], new string[0], 20, 20)]
        [TestCase(21, 30, AreaTypeConstants.Room, new string[0], new string[0], 30, 30)]
        [TestCase(31, 40, AreaTypeConstants.Room, new string[0], new string[0], 40, 40)]
        [TestCase(41, 50, AreaTypeConstants.Room, new string[0], new string[0], 10, 20)]
        [TestCase(51, 65, AreaTypeConstants.Room, new string[0], new string[0], 20, 30)]
        [TestCase(66, 75, AreaTypeConstants.Room, new string[0], new string[0], 20, 40)]
        [TestCase(76, 85, AreaTypeConstants.Room, new string[0], new string[0], 30, 40)]
        [TestCase(86, 100, AreaTypeConstants.Special, new string[0], new string[0], 0, 0)]
        public void Rooms_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
