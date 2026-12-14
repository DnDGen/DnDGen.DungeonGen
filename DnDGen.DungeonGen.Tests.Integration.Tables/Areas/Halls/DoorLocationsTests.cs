using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class DoorLocationsTests : PercentileTests
    {
        protected override string tableName
        {
            get
            {
                return TableNameConstants.DoorLocations;
            }
        }

        [Test]
        public void DoorLocations_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 30, DescriptionConstants.OnTheLeft)]
        [TestCase(31, 60, DescriptionConstants.OnTheRight)]
        [TestCase(61, 100, DescriptionConstants.StraightAhead)]
        public void DoorLocations_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
