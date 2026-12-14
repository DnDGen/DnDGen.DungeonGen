using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class DoorTypesTests : PercentileTests
    {
        private const string Simple = "Simple";
        private const string Good = "Good";
        private const string Strong = "Strong";

        protected override string tableName => TableNameConstants.DoorTypes;

        [Test]
        public void DoorTypes_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 8, new[] { Simple, DescriptionConstants.Wooden }, false, 0, 0)]
        [TestCase(9, 9, new[] { Simple, DescriptionConstants.Wooden }, true, 0, 0)]
        [TestCase(10, 23, new[] { Simple, DescriptionConstants.Wooden }, false, 13, 0)]
        [TestCase(24, 24, new[] { Simple, DescriptionConstants.Wooden }, true, 13, 0)]
        [TestCase(25, 29, new[] { Simple, DescriptionConstants.Wooden }, false, 0, 15)]
        [TestCase(30, 30, new[] { Simple, DescriptionConstants.Wooden }, true, 0, 15)]
        [TestCase(31, 35, new[] { Good, DescriptionConstants.Wooden }, false, 0, 0)]
        [TestCase(36, 36, new[] { Good, DescriptionConstants.Wooden }, true, 0, 0)]
        [TestCase(37, 44, new[] { Good, DescriptionConstants.Wooden }, false, 18, 0)]
        [TestCase(45, 45, new[] { Good, DescriptionConstants.Wooden }, true, 18, 0)]
        [TestCase(46, 49, new[] { Good, DescriptionConstants.Wooden }, false, 0, 18)]
        [TestCase(50, 50, new[] { Good, DescriptionConstants.Wooden }, true, 0, 18)]
        [TestCase(51, 55, new[] { Strong, DescriptionConstants.Wooden }, false, 0, 0)]
        [TestCase(56, 56, new[] { Strong, DescriptionConstants.Wooden }, true, 0, 0)]
        [TestCase(57, 64, new[] { Strong, DescriptionConstants.Wooden }, false, 23, 0)]
        [TestCase(65, 65, new[] { Strong, DescriptionConstants.Wooden }, true, 23, 0)]
        [TestCase(66, 69, new[] { Strong, DescriptionConstants.Wooden }, false, 0, 25)]
        [TestCase(70, 70, new[] { Strong, DescriptionConstants.Wooden }, true, 0, 25)]
        [TestCase(71, 71, new[] { DescriptionConstants.Stone }, false, 0, 0)]
        [TestCase(72, 72, new[] { DescriptionConstants.Stone }, true, 0, 0)]
        [TestCase(73, 75, new[] { DescriptionConstants.Stone }, false, 28, 0)]
        [TestCase(76, 76, new[] { DescriptionConstants.Stone }, true, 28, 0)]
        [TestCase(77, 79, new[] { DescriptionConstants.Stone }, false, 0, 28)]
        [TestCase(80, 80, new[] { DescriptionConstants.Stone }, true, 0, 28)]
        [TestCase(81, 81, new[] { DescriptionConstants.Iron }, false, 0, 0)]
        [TestCase(82, 82, new[] { DescriptionConstants.Iron }, true, 0, 0)]
        [TestCase(83, 85, new[] { DescriptionConstants.Iron }, false, 28, 0)]
        [TestCase(86, 86, new[] { DescriptionConstants.Iron }, true, 28, 0)]
        [TestCase(87, 89, new[] { DescriptionConstants.Iron }, false, 0, 28)]
        [TestCase(90, 90, new[] { DescriptionConstants.Iron }, true, 0, 28)]
        public void DoorTypes_Percentile_ReturnsDoor(int lower, int upper, string[] descriptions, bool hasTrap, int stuckDc, int lockedDc)
        {
            var selection = new DoorDataSelection
            {
                Descriptions = descriptions,
                HasTrap = hasTrap,
                StuckDC = stuckDc,
                LockedDC = lockedDc,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }

        [TestCase(91, 93, new[] { DescriptionConstants.SlidesToSide }, 1, 0, 0)]
        [TestCase(94, 96, new[] { DescriptionConstants.SlidesDown }, 1, 0, 0)]
        [TestCase(97, 99, new[] { DescriptionConstants.SlidesUp }, 2, 0, 0)]
        [TestCase(100, 100, new[] { DescriptionConstants.MagicallyReinforced }, 0, 30, 40)]
        public void DoorTypes_Percentile_ReturnsSpecialDoor(int lower, int upper, string[] descriptions, int dcBonus, int woodenMagicReinforcementDc, int nonWoodenMagicReinforcementDc)
        {
            var selection = new DoorDataSelection
            {
                IsSpecial = true,
                Descriptions = descriptions,
                DcBonus = dcBonus,
                WoodenMagicReinforcementDc = woodenMagicReinforcementDc,
                NonWoodenMagicReinforcementDc = nonWoodenMagicReinforcementDc,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
