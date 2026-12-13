using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class CavesTests : AreaPercentileTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.Caves;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 25, AreaTypeConstants.Cave, new string[0], new string[0], 40, 60)]
        [TestCase(26, 35, AreaTypeConstants.Cave, new string[0], new string[0], 50, 75)]
        [TestCase(36, 45, AreaTypeConstants.Cave, new[] { DescriptionConstants.DoubleCavern }, new[] { "60", "60" }, 20, 30)]
        [TestCase(46, 55, AreaTypeConstants.Cave, new[] { DescriptionConstants.DoubleCavern }, new[] { "80", "90", ContentsTypeConstants.Pool }, 35, 50)]
        [TestCase(56, 70, AreaTypeConstants.Cave, new string[0], new[] { ContentsTypeConstants.Pool }, 95, 125)]
        [TestCase(71, 80, AreaTypeConstants.Cave, new string[0], new string[0], 125, 150)]
        [TestCase(81, 90, AreaTypeConstants.Cave, new string[0], new string[0], 150, 200)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }

        [TestCase(91, 100, AreaTypeConstants.Cave, new string[0], new[] { ContentsTypeConstants.Lake }, "1d12*5+250", "1d12*5+350")]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, string length, string width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }
    }
}
