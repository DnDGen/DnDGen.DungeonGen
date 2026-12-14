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
        protected override string tableName => TableNameConstants.Contents;

        [Test]
        public void Contents_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 18, new[] { ContentsTypeConstants.Encounter }, "0", "0")]
        [TestCase(19, 44, new[] { ContentsTypeConstants.Encounter }, "1d6-2", "1d8-4")]
        [TestCase(45, 45, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, "0", "0")]
        [TestCase(46, 46, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Trap }, "0", "0")]
        [TestCase(47, 47, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, "1d6-2", "1d8-4")]
        [TestCase(48, 48, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        [TestCase(49, 49, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, "0", "0")]
        [TestCase(50, 50, new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        [TestCase(51, 76, new string[0], "1d6-2", "1d8-4")]
        [TestCase(77, 77, new[] { ContentsTypeConstants.Treasure }, "1d6-2", "1d8-4")]
        [TestCase(78, 78, new[] { ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        [TestCase(79, 79, new[] { ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, "1d6-2", "1d8-4")]
        [TestCase(80, 80, new[] { ContentsTypeConstants.Treasure }, "0", "0")]
        [TestCase(81, 81, new[] { ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, "0", "0")]
        [TestCase(82, 82, new[] { ContentsTypeConstants.Trap }, "0", "0")]
        [TestCase(83, 100, new string[0], "0", "0")]
        public void Contents_Percentile_ReturnsContents(int lower, int upper, string[] contents, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var selection = new AreaContentsDataSelection
            {
                Contents = contents,
                MinorFeatureQuantity = minorFeatureQuantity,
                MajorFeatureQuantity = majorFeatureQuantity,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
