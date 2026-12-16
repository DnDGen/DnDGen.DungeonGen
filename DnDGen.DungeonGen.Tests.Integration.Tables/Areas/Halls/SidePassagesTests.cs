using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class SidePassagesTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table III: Side Passages (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: The book's left and right "curve 45 degrees ahead" rows (9-10) are counted with the "45 degrees ahead" rows, so there are no curves, because curves are awkward on a grid map. The rows are in a different order, and the odds of each result are the same.
        protected override string tableName
        {
            get
            {
                return TableNameConstants.SidePassages;
            }
        }

        [Test]
        public void SidePassages_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 10, SidePassageConstants.Left90Degrees)]
        [TestCase(11, 20, SidePassageConstants.Right90Degrees)]
        [TestCase(21, 30, SidePassageConstants.Left45DegreesAhead)]
        [TestCase(31, 40, SidePassageConstants.Right45DegreesAhead)]
        [TestCase(41, 45, SidePassageConstants.Left45DegreesBehind)]
        [TestCase(46, 50, SidePassageConstants.Right45DegreesBehind)]
        [TestCase(51, 65, SidePassageConstants.TIntersection)]
        [TestCase(66, 75, SidePassageConstants.YIntersection)]
        [TestCase(76, 95, SidePassageConstants.CrossIntersection)]
        [TestCase(96, 100, SidePassageConstants.XIntersection)]
        public void SidePassages_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
