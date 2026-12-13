using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class DoorTypesTests : AreaPercentileTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.DoorTypes;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 8, AreaTypeConstants.Door, new[] { "Simple", "Wooden" }, new string[0], 0, 0)]
        [TestCase(9, 9, AreaTypeConstants.Door, new[] { "Simple", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(10, 23, AreaTypeConstants.Door, new[] { "Simple", "Wooden" }, new string[0], 13, 0)]
        [TestCase(24, 24, AreaTypeConstants.Door, new[] { "Simple", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 13, 0)]
        [TestCase(25, 29, AreaTypeConstants.Door, new[] { "Simple", "Wooden" }, new string[0], 0, 15)]
        [TestCase(30, 30, AreaTypeConstants.Door, new[] { "Simple", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 0, 15)]
        [TestCase(31, 35, AreaTypeConstants.Door, new[] { "Good", "Wooden" }, new string[0], 0, 0)]
        [TestCase(36, 36, AreaTypeConstants.Door, new[] { "Good", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(37, 44, AreaTypeConstants.Door, new[] { "Good", "Wooden" }, new string[0], 18, 0)]
        [TestCase(45, 45, AreaTypeConstants.Door, new[] { "Good", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 18, 0)]
        [TestCase(46, 49, AreaTypeConstants.Door, new[] { "Good", "Wooden" }, new string[0], 0, 18)]
        [TestCase(50, 50, AreaTypeConstants.Door, new[] { "Good", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 0, 18)]
        [TestCase(51, 55, AreaTypeConstants.Door, new[] { "Strong", "Wooden" }, new string[0], 0, 0)]
        [TestCase(56, 56, AreaTypeConstants.Door, new[] { "Strong", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(57, 64, AreaTypeConstants.Door, new[] { "Strong", "Wooden" }, new string[0], 23, 0)]
        [TestCase(65, 65, AreaTypeConstants.Door, new[] { "Strong", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 23, 0)]
        [TestCase(66, 69, AreaTypeConstants.Door, new[] { "Strong", "Wooden" }, new string[0], 0, 25)]
        [TestCase(70, 70, AreaTypeConstants.Door, new[] { "Strong", "Wooden" }, new[] { ContentsTypeConstants.Trap }, 0, 25)]
        [TestCase(71, 71, AreaTypeConstants.Door, new[] { DescriptionConstants.Stone }, new string[0], 0, 0)]
        [TestCase(72, 72, AreaTypeConstants.Door, new[] { DescriptionConstants.Stone }, new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(73, 75, AreaTypeConstants.Door, new[] { DescriptionConstants.Stone }, new string[0], 28, 0)]
        [TestCase(76, 76, AreaTypeConstants.Door, new[] { DescriptionConstants.Stone }, new[] { ContentsTypeConstants.Trap }, 28, 0)]
        [TestCase(77, 79, AreaTypeConstants.Door, new[] { DescriptionConstants.Stone }, new string[0], 0, 28)]
        [TestCase(80, 80, AreaTypeConstants.Door, new[] { DescriptionConstants.Stone }, new[] { ContentsTypeConstants.Trap }, 0, 28)]
        [TestCase(81, 81, AreaTypeConstants.Door, new[] { DescriptionConstants.Iron }, new string[0], 0, 0)]
        [TestCase(82, 82, AreaTypeConstants.Door, new[] { DescriptionConstants.Iron }, new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(83, 85, AreaTypeConstants.Door, new[] { DescriptionConstants.Iron }, new string[0], 28, 0)]
        [TestCase(86, 86, AreaTypeConstants.Door, new[] { DescriptionConstants.Iron }, new[] { ContentsTypeConstants.Trap }, 28, 0)]
        [TestCase(87, 89, AreaTypeConstants.Door, new[] { DescriptionConstants.Iron }, new string[0], 0, 28)]
        [TestCase(90, 90, AreaTypeConstants.Door, new[] { DescriptionConstants.Iron }, new[] { ContentsTypeConstants.Trap }, 0, 28)]
        [TestCase(91, 93, AreaTypeConstants.Special, new[] { DescriptionConstants.SlidesToSide }, new string[0], 1, 0)]
        [TestCase(94, 96, AreaTypeConstants.Special, new[] { DescriptionConstants.SlidesDown }, new string[0], 1, 0)]
        [TestCase(97, 99, AreaTypeConstants.Special, new[] { DescriptionConstants.SlidesUp }, new string[0], 2, 0)]
        [TestCase(100, 100, AreaTypeConstants.Special, new[] { DescriptionConstants.MagicallyReinforced }, new string[0], 30, 40)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }
    }
}
