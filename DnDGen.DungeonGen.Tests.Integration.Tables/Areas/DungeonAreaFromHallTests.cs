using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromHallTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table I: Periodic Check (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: After a door, the book checks this table again (Table II, footnote *), and a door result adds another door. DungeonGenerator does that check, so a door is one door here.
        //INFO: A hall is 30' long, and the width of the passage it continues at is rolled when it is generated.
        protected override string tableName => TableNameConstants.DungeonAreaFromHall;

        [Test]
        public void DungeonAreaFromHall_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 10, AreaTypeConstants.Hall, new string[0], new string[0], 30, 0)]
        [TestCase(11, 25, AreaTypeConstants.Door, new string[0], new string[0], 0, 0)]
        [TestCase(26, 50, AreaTypeConstants.SidePassage, new string[0], new string[0], 30, 0)]
        [TestCase(51, 65, AreaTypeConstants.Turn, new string[0], new string[0], 30, 0)]
        [TestCase(66, 80, AreaTypeConstants.Chamber, new string[0], new string[0], 0, 0)]
        [TestCase(81, 85, AreaTypeConstants.Stairs, new string[0], new string[0], 0, 0)]
        [TestCase(86, 90, AreaTypeConstants.DeadEnd, new[] { "Check for secret doors along already mapped walls" }, new string[0], 0, 0)]
        [TestCase(91, 95, AreaTypeConstants.General, new string[0], new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(96, 100, AreaTypeConstants.General, new string[0], new[] { ContentsTypeConstants.Encounter }, 0, 0)]
        public void DungeonAreaFromHall_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
