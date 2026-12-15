using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class StairsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VI: Stairs (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: The dead end rows (9 and 10) have a 100% dead end chance, and the chute (1 in 6) is rolled when the dead end is made. "Down 1 level" and the other stairs down have the 1 in 20, 2 in 20, and 3 in 20 chance of a door that closes egress as their dead end chance.
        protected override string tableName => TableNameConstants.Stairs;

        [Test]
        public void Stairs_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 25, new string[0], false, 1, 5, 0)]
        [TestCase(26, 30, new string[0], false, 2, 10, 0)]
        [TestCase(31, 35, new string[0], false, 3, 15, 0)]
        [TestCase(36, 40, new string[0], false, -1, 0, 0)]
        [TestCase(41, 45, new string[0], false, -1, 100, 2)]
        [TestCase(46, 50, new string[0], false, 1, 100, 1)]
        [TestCase(51, 55, new[] { DescriptionConstants.Chimney }, false, -1, 0, 0)]
        [TestCase(56, 60, new[] { DescriptionConstants.Chimney }, false, -2, 0, 0)]
        [TestCase(61, 65, new[] { DescriptionConstants.Chimney }, false, 2, 0, 0)]
        [TestCase(66, 80, new[] { DescriptionConstants.TrapDoor }, false, 1, 0, 0)]
        [TestCase(81, 85, new[] { DescriptionConstants.TrapDoor }, false, 2, 0, 0)]
        [TestCase(86, 100, new string[0], true, 1, 0, 0)]
        public void Stairs_Percentile_ReturnsStairs(int lower, int upper, string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels)
        {
            var selection = new StairsDataSelection
            {
                Descriptions = descriptions,
                HasChamber = hasChamber,
                LevelChange = levelChange,
                DeadEndChance = deadEndChance,
                ChuteLevels = chuteLevels,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
