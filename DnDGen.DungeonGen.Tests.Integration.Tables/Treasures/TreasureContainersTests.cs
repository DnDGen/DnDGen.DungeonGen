using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Treasures
{
    [TestFixture]
    public class TreasureContainersTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.H: Treasure Is Contained In (p. 171). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%). "Loose" is no container.
        protected override string tableName
        {
            get
            {
                return TableNameConstants.TreasureContainers;
            }
        }

        [Test]
        public void TreasureContainers_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 10, "Bags")]
        [TestCase(11, 20, "Sacks")]
        [TestCase(21, 30, "Small coffers")]
        [TestCase(31, 40, "Chests")]
        [TestCase(41, 50, "Huge chests")]
        [TestCase(51, 60, "Pottery jars")]
        [TestCase(61, 70, "Metal urns")]
        [TestCase(71, 80, "Stone containers")]
        [TestCase(81, 90, "Iron trunks")]
        [TestCase(91, 100, "")]
        public void TreasureContainers_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
