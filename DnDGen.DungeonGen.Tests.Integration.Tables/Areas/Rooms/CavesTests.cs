using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class CavesTests : AreaPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII: Caves and Caverns (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: Differs from the book: the 15-16 cavern is 120' x 150' in the book and 125' x 150' here, and the mammoth cavern is 250'-300' by 350'-400' in the book and 1d12*5+250 by 1d12*5+350 (255-310 by 355-410) here.
        protected override string tableName => TableNameConstants.Caves;

        [Test]
        public void Caves_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 25, AreaTypeConstants.Cave, new string[0], new string[0], 40, 60)]
        [TestCase(26, 35, AreaTypeConstants.Cave, new string[0], new string[0], 50, 75)]
        [TestCase(36, 45, AreaTypeConstants.Cave, new[] { DescriptionConstants.DoubleCavern }, new[] { "60", "60" }, 20, 30)]
        [TestCase(46, 55, AreaTypeConstants.Cave, new[] { DescriptionConstants.DoubleCavern }, new[] { "80", "90", ContentsTypeConstants.Pool }, 35, 50)]
        [TestCase(56, 70, AreaTypeConstants.Cave, new string[0], new[] { ContentsTypeConstants.Pool }, 95, 125)]
        [TestCase(71, 80, AreaTypeConstants.Cave, new string[0], new string[0], 125, 150)]
        [TestCase(81, 90, AreaTypeConstants.Cave, new string[0], new string[0], 150, 200)]
        public void Caves_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);

        [TestCase(91, 100, AreaTypeConstants.Cave, new string[0], new[] { ContentsTypeConstants.Lake }, "1d12*5+250", "1d12*5+350")]
        public void Caves_Percentile_ReturnsArea(int lower, int upper, string areaType, string[] descriptions, string[] contents, string length, string width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
    }
}
