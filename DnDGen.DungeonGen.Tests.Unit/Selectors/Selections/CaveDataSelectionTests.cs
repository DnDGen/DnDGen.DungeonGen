using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class CaveDataSelectionTests
    {
        private CaveDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new CaveDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.Contents, Is.Empty);
            Assert.That(selection.Length, Is.EqualTo("0"));
            Assert.That(selection.Width, Is.EqualTo("0"));
            Assert.That(selection.HasSecondCavern, Is.False);
            Assert.That(selection.SecondCavernLength, Is.EqualTo("0"));
            Assert.That(selection.SecondCavernWidth, Is.EqualTo("0"));
            Assert.That(selection.SecondCavernContents, Is.Empty);
        }

        [Test]
        public void SectionCount_Default_IsSix()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(6));
        }

        [Test]
        public void Separator_Default_DoesNotCollideWithDelimiter()
        {
            Assert.That(selection.Separator, Is.EqualTo('@').And.Not.EqualTo(CaveDataSelection.Delimiter));
            Assert.That(CaveDataSelection.Delimiter, Is.EqualTo('|').And.Not.EqualTo(selection.Separator));
        }

        [Test]
        public void HasSecondCavern_SecondCavernLengthIsSet_IsTrue()
        {
            selection.SecondCavernLength = "60";

            Assert.That(selection.HasSecondCavern, Is.True);
        }

        [Test]
        public void HasSecondCavern_SecondCavernWidthIsSet_IsTrue()
        {
            selection.SecondCavernWidth = "1d4+1";

            Assert.That(selection.HasSecondCavern, Is.True);
        }

        [Test]
        public void HasSecondCavern_SecondCavernHasContents_IsTrue()
        {
            selection.SecondCavernContents = [ContentsTypeConstants.Pool];

            Assert.That(selection.HasSecondCavern, Is.True);
        }

        [TestCase("0", "0")]
        [TestCase("", "")]
        [TestCase(null, null)]
        public void HasSecondCavern_SecondCavernDimensionsAreZeroOrEmpty_IsFalse(string length, string width)
        {
            selection.SecondCavernLength = length;
            selection.SecondCavernWidth = width;

            Assert.That(selection.HasSecondCavern, Is.False);
        }

        [Test]
        public void HasSecondCavern_OnlyTheFirstCavernIsSet_IsFalse()
        {
            selection.Contents = [ContentsTypeConstants.Pool];
            selection.Length = "95";
            selection.Width = "125";

            Assert.That(selection.HasSecondCavern, Is.False);
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData(new string[0], "40", "60", "0", "0", new string[0]);
                yield return new TestCaseData(new[] { ContentsTypeConstants.Pool }, "95", "125", "0", "0", new string[0]);
                yield return new TestCaseData(new[] { ContentsTypeConstants.Lake }, "1d6*10+240", "1d6*10+340", "0", "0", new string[0]);
                yield return new TestCaseData(new string[0], "20", "30", "60", "60", new string[0]);
                yield return new TestCaseData(new string[0], "35", "50", "80", "90", new[] { ContentsTypeConstants.Pool });
                yield return new TestCaseData(new[] { "my contents", "more contents" }, "9266", "90210", "1d4+1", "2d6", new[] { ContentsTypeConstants.Pool, ContentsTypeConstants.Lake });
                yield return new TestCaseData(new string[0], "0", "0", "0", "0", new string[0]);
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string[] contents, string length, string width, string secondLength, string secondWidth, string[] secondContents)
        {
            var data = BuildData(contents, length, width, secondLength, secondWidth, secondContents);

            var newSelection = CaveDataSelection.Map(data);
            AssertSelection(newSelection, contents, length, width, secondLength, secondWidth, secondContents);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string[] contents, string length, string width, string secondLength, string secondWidth, string[] secondContents)
        {
            var newSelection = BuildSelection(contents, length, width, secondLength, secondWidth, secondContents);

            var data = CaveDataSelection.Map(newSelection);
            var expected = BuildData(contents, length, width, secondLength, secondWidth, secondContents);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string[] contents, string length, string width, string secondLength, string secondWidth, string[] secondContents)
        {
            var data = BuildData(contents, length, width, secondLength, secondWidth, secondContents);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, contents, length, width, secondLength, secondWidth, secondContents);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string[] contents, string length, string width, string secondLength, string secondWidth, string[] secondContents)
        {
            var newSelection = BuildSelection(contents, length, width, secondLength, secondWidth, secondContents);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(contents, length, width, secondLength, secondWidth, secondContents);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string[] contents, string length, string width, string secondLength, string secondWidth, string[] secondContents)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.CaveData.Contents] = string.Join(CaveDataSelection.Delimiter, contents);
            data[DataIndexConstants.CaveData.Length] = length;
            data[DataIndexConstants.CaveData.Width] = width;
            data[DataIndexConstants.CaveData.SecondCavernLength] = secondLength;
            data[DataIndexConstants.CaveData.SecondCavernWidth] = secondWidth;
            data[DataIndexConstants.CaveData.SecondCavernContents] = string.Join(CaveDataSelection.Delimiter, secondContents);

            return data;
        }

        private static CaveDataSelection BuildSelection(string[] contents, string length, string width, string secondLength, string secondWidth, string[] secondContents) => new()
        {
            Contents = contents,
            Length = length,
            Width = width,
            SecondCavernLength = secondLength,
            SecondCavernWidth = secondWidth,
            SecondCavernContents = secondContents,
        };

        private static void AssertSelection(CaveDataSelection actual, string[] contents, string length, string width, string secondLength, string secondWidth, string[] secondContents)
        {
            Assert.That(actual.Contents, Is.EqualTo(contents));
            Assert.That(actual.Length, Is.EqualTo(length));
            Assert.That(actual.Width, Is.EqualTo(width));
            Assert.That(actual.SecondCavernLength, Is.EqualTo(secondLength));
            Assert.That(actual.SecondCavernWidth, Is.EqualTo(secondWidth));
            Assert.That(actual.SecondCavernContents, Is.EqualTo(secondContents));
        }
    }
}
