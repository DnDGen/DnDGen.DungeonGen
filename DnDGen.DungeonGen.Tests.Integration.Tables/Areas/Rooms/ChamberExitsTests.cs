using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class ChamberExitsTests : AreaPercentileTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.ChamberExits;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 15, AreaTypeConstants.Hall, new string[0], new string[0], 600, 1)]
        [TestCase(16, 30, AreaTypeConstants.Hall, new string[0], new string[0], 600, 2)]
        [TestCase(31, 45, AreaTypeConstants.Hall, new string[0], new string[0], 600, 3)]
        [TestCase(46, 60, AreaTypeConstants.Hall, new string[0], new string[0], 1200, 0)]
        [TestCase(61, 75, AreaTypeConstants.Hall, new string[0], new string[0], 1600, 0)]
        [TestCase(91, 100, AreaTypeConstants.Door, new string[0], new string[0], 0, 1)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }

        [TestCase(76, 90, AreaTypeConstants.Hall, new string[0], new string[0], 0, "1d4")]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, string width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }
    }
}
