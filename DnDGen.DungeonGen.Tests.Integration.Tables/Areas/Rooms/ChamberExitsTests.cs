using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class ChamberExitsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table V.C: Number of Exits (p. 171). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%). The last row is a passage for a room and a door for a chamber.
        protected override string tableName => TableNameConstants.ChamberExits;

        [Test]
        public void ChamberExits_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 15, AreaTypeConstants.Hall, 600, "1")]
        [TestCase(16, 30, AreaTypeConstants.Hall, 600, "2")]
        [TestCase(31, 45, AreaTypeConstants.Hall, 600, "3")]
        [TestCase(46, 60, AreaTypeConstants.Hall, 1200, "0")]
        [TestCase(61, 75, AreaTypeConstants.Hall, 1600, "0")]
        [TestCase(76, 90, AreaTypeConstants.Hall, 0, "1d4")]
        [TestCase(91, 100, AreaTypeConstants.Door, 0, "1")]
        public void ChamberExits_Percentile_ReturnsExit(int lower, int upper, string type, int areaSizeThreshold, string quantity)
        {
            var selection = new ExitDataSelection
            {
                Type = type,
                AreaSizeThreshold = areaSizeThreshold,
                Quantity = quantity,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
