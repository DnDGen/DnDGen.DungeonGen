using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class SpecialAreaShapesTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.A: Unusual Shape (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.SpecialAreaShapes;
            }
        }

        [Test]
        public void SpecialAreaShapes_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 25, DescriptionConstants.Circular)]
        [TestCase(26, 40, "Triangular")]
        [TestCase(41, 55, "Trapezoidal")]
        [TestCase(56, 65, "Odd shape (DM's choice)")]
        [TestCase(66, 75, "Ovular")]
        [TestCase(76, 85, "Hexagonal")]
        [TestCase(86, 95, "Octagonal")]
        [TestCase(96, 100, AreaTypeConstants.Cave)]
        public void SpecialAreaShapes_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
