using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromDoorTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table II: Doors, "Space Beyond Door Is" (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: The book words its "45 degrees ahead/behind" rows from the point of view of someone facing forward in the hallway. They are "Hall, 45 degrees left" and "Hall, 45 degrees right" here, from the point of view of someone facing the door.
        protected override string tableName => TableNameConstants.DungeonAreaFromDoor;

        [Test]
        public void DungeonAreaFromDoor_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 20, SidePassageConstants.ParallelPassage, new string[0], new string[0], 30, 0)]
        [TestCase(21, 40, AreaTypeConstants.Hall, new[] { DescriptionConstants.StraightAhead }, new string[0], 30, 0)]
        [TestCase(41, 45, AreaTypeConstants.Hall, new[] { "45 degrees left" }, new string[0], 30, 0)]
        [TestCase(46, 50, AreaTypeConstants.Hall, new[] { "45 degrees right" }, new string[0], 30, 0)]
        [TestCase(51, 90, AreaTypeConstants.Room, new string[0], new string[0], 0, 0)]
        [TestCase(91, 100, AreaTypeConstants.Chamber, new string[0], new string[0], 0, 0)]
        public void DungeonAreaFromDoor_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
