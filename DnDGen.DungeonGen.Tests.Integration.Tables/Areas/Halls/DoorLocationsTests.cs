using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class DoorLocationsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table II: Doors, "Location of Door" (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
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
