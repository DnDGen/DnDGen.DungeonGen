using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class HallsTests : AreaPercentileTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.Halls;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 60, AreaTypeConstants.Hall, new string[0], new string[0], 30, 10)]
        [TestCase(61, 80, AreaTypeConstants.Hall, new string[0], new string[0], 30, 20)]
        [TestCase(81, 85, AreaTypeConstants.Hall, new string[0], new string[0], 30, 30)]
        [TestCase(86, 90, AreaTypeConstants.Hall, new string[0], new string[0], 30, 5)]
        [TestCase(91, 100, AreaTypeConstants.Special, new string[0], new string[0], 0, 0)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }
    }
}
