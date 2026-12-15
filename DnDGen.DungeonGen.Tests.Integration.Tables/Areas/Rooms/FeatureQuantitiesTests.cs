using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class FeatureQuantitiesTests : PercentileTests
    {
        protected override string tableName => TableNameConstants.FeatureQuantities;

        [Test]
        public void FeatureQuantities_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 40, "1d4", "0")]
        [TestCase(41, 80, "0", "1d4")]
        [TestCase(81, 100, "1d4", "1d4")]
        public void FeatureQuantities_Percentile_ReturnsQuantities(int lower, int upper, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var selection = new FeatureQuantityDataSelection
            {
                MinorFeatureQuantity = minorFeatureQuantity,
                MajorFeatureQuantity = majorFeatureQuantity,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
