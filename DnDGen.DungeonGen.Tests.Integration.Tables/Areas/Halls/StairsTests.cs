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
        protected override string tableName => TableNameConstants.Stairs;

        [Test]
        public void Stairs_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 30, new string[0], false, 1, 5)]
        [TestCase(31, 35, new string[0], false, 2, 10)]
        [TestCase(36, 40, new string[0], false, 3, 15)]
        [TestCase(41, 50, new string[0], false, -1, 0)]
        [TestCase(51, 55, new[] { DescriptionConstants.Chimney }, false, -1, 0)]
        [TestCase(56, 60, new[] { DescriptionConstants.Chimney }, false, -2, 0)]
        [TestCase(61, 80, new[] { DescriptionConstants.TrapDoor }, false, 1, 0)]
        [TestCase(81, 85, new[] { DescriptionConstants.TrapDoor }, false, 2, 0)]
        [TestCase(86, 100, new string[0], true, 1, 0)]
        public void Stairs_Percentile_ReturnsStairs(int lower, int upper, string[] descriptions, bool hasChamber, int levelChange, int deadEndChance)
        {
            var selection = new StairsDataSelection
            {
                Descriptions = descriptions,
                HasChamber = hasChamber,
                LevelChange = levelChange,
                DeadEndChance = deadEndChance,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
