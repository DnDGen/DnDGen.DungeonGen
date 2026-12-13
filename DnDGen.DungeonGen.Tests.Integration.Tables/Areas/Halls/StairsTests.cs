using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class StairsTests : AreaPercentileTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.Stairs;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 30, AreaTypeConstants.Stairs, new string[0], new string[0], 1, 5)]
        [TestCase(31, 35, AreaTypeConstants.Stairs, new string[0], new string[0], 2, 10)]
        [TestCase(36, 40, AreaTypeConstants.Stairs, new string[0], new string[0], 3, 15)]
        [TestCase(41, 50, AreaTypeConstants.Stairs, new string[0], new string[0], -1, 0)]
        [TestCase(51, 55, AreaTypeConstants.Stairs, new[] { DescriptionConstants.Chimney }, new string[0], -1, 0)]
        [TestCase(56, 60, AreaTypeConstants.Stairs, new[] { DescriptionConstants.Chimney }, new string[0], -2, 0)]
        [TestCase(61, 80, AreaTypeConstants.Stairs, new[] { DescriptionConstants.TrapDoor }, new string[0], 1, 0)]
        [TestCase(81, 85, AreaTypeConstants.Stairs, new[] { DescriptionConstants.TrapDoor }, new string[0], 2, 0)]
        [TestCase(86, 100, AreaTypeConstants.Stairs, new string[0], new[] { AreaTypeConstants.Chamber }, 1, 0)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }
    }
}
