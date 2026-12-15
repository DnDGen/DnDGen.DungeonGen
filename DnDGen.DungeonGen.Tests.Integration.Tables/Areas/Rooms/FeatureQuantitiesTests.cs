using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class FeatureQuantitiesTests : PercentileTests
    {
        //INFO: Source: DMG 3.5, Table 3-18: Random Room Contents, the "Features" note (p. 78): 1d4 minor features (01-40), 1d4 major features (41-80), or both (81-100).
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
