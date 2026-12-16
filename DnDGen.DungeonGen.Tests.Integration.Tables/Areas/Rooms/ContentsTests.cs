using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class ContentsTests : PercentileTests
    {
        //INFO: Source: DMG 3.5, Table 3-18: Random Room Contents (p. 78).
        //INFO: The book's "hidden treasure" results are "Treasure" here, because treasure has a concealment property.
        protected override string tableName => TableNameConstants.Contents;

        [Test]
        public void Contents_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 18, new[] { ContentsTypeConstants.Encounter }, false)]
        [TestCase(19, 44, new[] { ContentsTypeConstants.Encounter }, true)]
        [TestCase(45, 45, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, false)]
        [TestCase(46, 46, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Trap }, false)]
        [TestCase(47, 47, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, true)]
        [TestCase(48, 48, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Trap }, true)]
        [TestCase(49, 49, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, false)]
        [TestCase(50, 50, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, true)]
        [TestCase(51, 76, new string[0], true)]
        [TestCase(77, 77, new[] { ContentsTypeConstants.Treasure }, true)]
        [TestCase(78, 78, new[] { ContentsTypeConstants.Trap }, true)]
        [TestCase(79, 79, new[] { ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, true)]
        [TestCase(80, 80, new[] { ContentsTypeConstants.Treasure }, false)]
        [TestCase(81, 81, new[] { ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, false)]
        [TestCase(82, 82, new[] { ContentsTypeConstants.Trap }, false)]
        [TestCase(83, 100, new string[0], false)]
        public void Contents_Percentile_ReturnsContents(int lower, int upper, string[] contents, bool hasFeatures)
        {
            var selection = new AreaContentsDataSelection
            {
                Contents = contents,
                HasFeatures = hasFeatures,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
