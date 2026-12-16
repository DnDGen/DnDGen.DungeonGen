using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Halls
{
    [TestFixture]
    public class TurnsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table IV: Turns (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.Turns;
            }
        }

        [Test]
        public void Turns_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 40, SidePassageConstants.Left90Degrees)]
        [TestCase(41, 45, SidePassageConstants.Left45DegreesAhead)]
        [TestCase(46, 50, SidePassageConstants.Left45DegreesBehind)]
        [TestCase(51, 90, SidePassageConstants.Right90Degrees)]
        [TestCase(91, 95, SidePassageConstants.Right45DegreesAhead)]
        [TestCase(96, 100, SidePassageConstants.Right45DegreesBehind)]
        public void Turns_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
