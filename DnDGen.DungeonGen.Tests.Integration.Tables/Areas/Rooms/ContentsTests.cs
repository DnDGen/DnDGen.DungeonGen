using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class ContentsTests : AreaPercentileTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.Contents;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 18, "", new string[0], new[] { ContentsTypeConstants.Encounter }, 0, 0)]
        [TestCase(45, 45, "", new string[0], new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, 0, 0)]
        [TestCase(46, 46, "", new string[0], new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(49, 49, "", new string[0], new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(80, 80, "", new string[0], new[] { ContentsTypeConstants.Treasure }, 0, 0)]
        [TestCase(81, 81, "", new string[0], new[] { ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(82, 82, "", new string[0], new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(83, 100, "", new string[0], new string[0], 0, 0)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }

        [TestCase(19, 44, "", new string[0], new[] { ContentsTypeConstants.Encounter }, "1d6-2", "1d8-4")]
        [TestCase(47, 47, "", new string[0], new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, "1d6-2", "1d8-4")]
        [TestCase(48, 48, "", new string[0], new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        [TestCase(50, 50, "", new string[0], new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        [TestCase(51, 76, "", new string[0], new string[0], "1d6-2", "1d8-4")]
        [TestCase(77, 77, "", new string[0], new[] { ContentsTypeConstants.Treasure }, "1d6-2", "1d8-4")]
        [TestCase(78, 78, "", new string[0], new[] { ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        [TestCase(79, 79, "", new string[0], new[] { ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, string length, string width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }
    }
}
