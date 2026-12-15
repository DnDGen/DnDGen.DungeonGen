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
            Assert.That(selection.HasFeatures, Is.False);
        }

        [Test]
        public void SectionCount_Default_IsTwo()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(2));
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
                yield return new TestCaseData(new string[0], false);
                yield return new TestCaseData(new string[0], true);
                yield return new TestCaseData(new[] { ContentsTypeConstants.Encounter }, false);
                yield return new TestCaseData(new[] { ContentsTypeConstants.Encounter }, true);
                yield return new TestCaseData(new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure }, false);
                yield return new TestCaseData(new[] { ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure, ContentsTypeConstants.Trap }, true);
                yield return new TestCaseData(new[] { "my contents", "more contents" }, true);
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string[] contents, bool hasFeatures)
        {
            var data = BuildData(contents, hasFeatures);

            var newSelection = AreaContentsDataSelection.Map(data);
            AssertSelection(newSelection, contents, hasFeatures);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string[] contents, bool hasFeatures)
        {
            var newSelection = BuildSelection(contents, hasFeatures);

            var data = AreaContentsDataSelection.Map(newSelection);
            var expected = BuildData(contents, hasFeatures);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string[] contents, bool hasFeatures)
        {
            var data = BuildData(contents, hasFeatures);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, contents, hasFeatures);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string[] contents, bool hasFeatures)
        {
            var newSelection = BuildSelection(contents, hasFeatures);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(contents, hasFeatures);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string[] contents, bool hasFeatures)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.AreaContentsData.Contents] = string.Join(AreaContentsDataSelection.Delimiter, contents);
            data[DataIndexConstants.AreaContentsData.HasFeatures] = hasFeatures.ToString();

            return data;
        }

        private static AreaContentsDataSelection BuildSelection(string[] contents, bool hasFeatures) => new()
        {
            Contents = contents,
            HasFeatures = hasFeatures,
        };

        private static void AssertSelection(AreaContentsDataSelection actual, string[] contents, bool hasFeatures)
        {
            Assert.That(actual.Contents, Is.EqualTo(contents));
            Assert.That(actual.HasFeatures, Is.EqualTo(hasFeatures));
        }
    }
}
