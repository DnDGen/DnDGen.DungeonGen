using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class CavesTests : PercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII: Caves and Caverns (p. 172). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: The book's pool on a double cave (the "*" after 80' x 90') is on the second cavern. The mammoth cavern is 250'-300' by 350'-400' in the book, rolled here in 10' steps, and has a lake ("**").
        protected override string tableName => TableNameConstants.Caves;

        [Test]
        public void Caves_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 25, new string[0], "40", "60", false, "0", "0", new string[0])]
        [TestCase(26, 35, new string[0], "50", "75", false, "0", "0", new string[0])]
        [TestCase(36, 45, new string[0], "20", "30", true, "60", "60", new string[0])]
        [TestCase(46, 55, new string[0], "35", "50", true, "80", "90", new[] { ContentsTypeConstants.Pool })]
        [TestCase(56, 70, new[] { ContentsTypeConstants.Pool }, "95", "125", false, "0", "0", new string[0])]
        [TestCase(71, 80, new string[0], "120", "150", false, "0", "0", new string[0])]
        [TestCase(81, 90, new string[0], "150", "200", false, "0", "0", new string[0])]
        [TestCase(91, 100, new[] { ContentsTypeConstants.Lake }, "1d6*10+240", "1d6*10+340", false, "0", "0", new string[0])]
        public void Caves_Percentile_ReturnsCave(int lower, int upper, string[] contents, string length, string width, bool hasSecondCavern, string secondCavernLength, string secondCavernWidth, string[] secondCavernContents)
        {
            var selection = new CaveDataSelection
            {
                Contents = contents,
                Length = length,
                Width = width,
                HasSecondCavern = hasSecondCavern,
                SecondCavernLength = secondCavernLength,
                SecondCavernWidth = secondCavernWidth,
                SecondCavernContents = secondCavernContents,
            };

            var content = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, content);
        }
    }
}
