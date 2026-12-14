using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class AreaContentsDataSelectionTests
    {
        private AreaContentsDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new AreaContentsDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.Contents, Is.Empty);
            Assert.That(selection.MinorFeatureQuantity, Is.EqualTo("0"));
            Assert.That(selection.MajorFeatureQuantity, Is.EqualTo("0"));
        }

        [Test]
        public void SectionCount_Default_IsThree()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(3));
        }

        [Test]
        public void Separator_Default_DoesNotCollideWithDelimiter()
        {
            Assert.That(selection.Separator, Is.EqualTo('@').And.Not.EqualTo(AreaContentsDataSelection.Delimiter));
            Assert.That(AreaContentsDataSelection.Delimiter, Is.EqualTo('|').And.Not.EqualTo(selection.Separator));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData(new string[0], "0", "0");
                yield return new TestCaseData(new[] { ContentsTypeConstants.Encounter }, "0", "0");
                yield return new TestCaseData(new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, "0", "0");
                yield return new TestCaseData(new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, "0", "0");
                yield return new TestCaseData(new[] { "my contents", "more contents" }, "0", "0");
                yield return new TestCaseData(new string[0], "1d6-2", "0");
                yield return new TestCaseData(new string[0], "0", "1d8-4");
                yield return new TestCaseData(new string[0], "9266", "90210");
                yield return new TestCaseData(new string[0], "1d12*5+250", "1d12*5+350");
                yield return new TestCaseData(new[] { ContentsTypeConstants.Treasure }, "1d6-2", "1d8-4");
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string[] contents, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var data = BuildData(contents, minorFeatureQuantity, majorFeatureQuantity);

            var newSelection = AreaContentsDataSelection.Map(data);
            AssertSelection(newSelection, contents, minorFeatureQuantity, majorFeatureQuantity);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string[] contents, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var newSelection = BuildSelection(contents, minorFeatureQuantity, majorFeatureQuantity);

            var data = AreaContentsDataSelection.Map(newSelection);
            var expected = BuildData(contents, minorFeatureQuantity, majorFeatureQuantity);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string[] contents, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var data = BuildData(contents, minorFeatureQuantity, majorFeatureQuantity);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, contents, minorFeatureQuantity, majorFeatureQuantity);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string[] contents, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var newSelection = BuildSelection(contents, minorFeatureQuantity, majorFeatureQuantity);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(contents, minorFeatureQuantity, majorFeatureQuantity);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string[] contents, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.AreaContentsData.Contents] = string.Join(AreaContentsDataSelection.Delimiter, contents);
            data[DataIndexConstants.AreaContentsData.MinorFeatureQuantity] = minorFeatureQuantity;
            data[DataIndexConstants.AreaContentsData.MajorFeatureQuantity] = majorFeatureQuantity;

            return data;
        }

        private static AreaContentsDataSelection BuildSelection(string[] contents, string minorFeatureQuantity, string majorFeatureQuantity) => new()
        {
            Contents = contents,
            MinorFeatureQuantity = minorFeatureQuantity,
            MajorFeatureQuantity = majorFeatureQuantity,
        };

        private static void AssertSelection(AreaContentsDataSelection actual, string[] contents, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            Assert.That(actual.Contents, Is.EqualTo(contents));
            Assert.That(actual.MinorFeatureQuantity, Is.EqualTo(minorFeatureQuantity));
            Assert.That(actual.MajorFeatureQuantity, Is.EqualTo(majorFeatureQuantity));
        }
    }
}
