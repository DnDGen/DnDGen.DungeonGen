using DnDGen.DungeonGen.Tables;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class MagicPoolAlignmentsTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII.C: Magic Pools, the talking pool's alignment (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        protected override string tableName
        {
            get
            {
                return TableNameConstants.MagicPoolAlignments;
            }
        }

        [Test]
        public void MagicPoolAlignments_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 30, "Lawful Good")]
        [TestCase(31, 45, "Lawful Evil")]
        [TestCase(46, 60, "Chaotic Good")]
        [TestCase(61, 85, "Chaotic Evil")]
        [TestCase(86, 100, "Any neutral alignment")]
        public void MagicPoolAlignments_Percentile_ReturnsContent(int lower, int upper, string content) => AssertPercentile(lower, upper, content);
    }
}
