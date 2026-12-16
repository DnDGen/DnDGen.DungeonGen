using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class AreaDataSelectionTests
    {
        private AreaDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new AreaDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.Type, Is.Empty);
            Assert.That(selection.Descriptions, Is.Empty);
            Assert.That(selection.Contents, Is.Empty);
            Assert.That(selection.Length, Is.EqualTo("0"));
            Assert.That(selection.Width, Is.EqualTo("0"));
        }

        [Test]
        public void SectionCount_Default_IsFive()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(5));
        }

        [Test]
        public void Separator_Default_DoesNotCollideWithDelimiter()
        {
            Assert.That(selection.Separator, Is.EqualTo('@').And.Not.EqualTo(AreaDataSelection.Delimiter));
            Assert.That(AreaDataSelection.Delimiter, Is.EqualTo('|').And.Not.EqualTo(selection.Separator));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData("my area", new string[0], new string[0], "0", "0");
                yield return new TestCaseData("", new string[0], new[] { "my contents" }, "1d6-2", "1d8-4");
                yield return new TestCaseData("my area", new[] { "my description" }, new string[0], "0", "0");
                yield return new TestCaseData("my area", new[] { "my description", "other description of 3d4 things" }, new string[0], "0", "0");
                yield return new TestCaseData("my area", new string[0], new[] { "my contents" }, "0", "0");
                yield return new TestCaseData("my area", new string[0], new[] { "my contents", "more contents", "even more contents" }, "0", "0");
                yield return new TestCaseData("my area", new string[0], new[] { "60", "60" }, "0", "0");
                yield return new TestCaseData("my area", new string[0], new[] { "80", "90", "Pool" }, "35", "50");
                yield return new TestCaseData("my area", new string[0], new string[0], "9266", "0");
                yield return new TestCaseData("my area", new string[0], new string[0], "0", "90210");
                yield return new TestCaseData("my area", new string[0], new string[0], "1d12*5+250", "1d12*5+350");
                yield return new TestCaseData("my area", new[] { "my description", "other description" }, new[] { "my contents", "more contents" }, "9266", "90210");
                yield return new TestCaseData("", new string[0], new string[0], "0", "0");
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string type, string[] descriptions, string[] contents, string length, string width)
        {
            var data = BuildData(type, descriptions, contents, length, width);

            var newSelection = AreaDataSelection.Map(data);
            AssertSelection(newSelection, type, descriptions, contents, length, width);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string type, string[] descriptions, string[] contents, string length, string width)
        {
            var newSelection = BuildSelection(type, descriptions, contents, length, width);

            var data = AreaDataSelection.Map(newSelection);
            var expected = BuildData(type, descriptions, contents, length, width);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string type, string[] descriptions, string[] contents, string length, string width)
        {
            var data = BuildData(type, descriptions, contents, length, width);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, type, descriptions, contents, length, width);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string type, string[] descriptions, string[] contents, string length, string width)
        {
            var newSelection = BuildSelection(type, descriptions, contents, length, width);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(type, descriptions, contents, length, width);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string type, string[] descriptions, string[] contents, string length, string width)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.AreaData.Type] = type;
            data[DataIndexConstants.AreaData.Descriptions] = string.Join(AreaDataSelection.Delimiter, descriptions);
            data[DataIndexConstants.AreaData.Contents] = string.Join(AreaDataSelection.Delimiter, contents);
            data[DataIndexConstants.AreaData.Length] = length;
            data[DataIndexConstants.AreaData.Width] = width;

            return data;
        }

        private static AreaDataSelection BuildSelection(string type, string[] descriptions, string[] contents, string length, string width)
        {
            return new AreaDataSelection
            {
                Type = type,
                Descriptions = descriptions,
                Contents = contents,
                Length = length,
                Width = width,
            };
        }

        private static void AssertSelection(AreaDataSelection actual, string type, string[] descriptions, string[] contents, string length, string width)
        {
            Assert.That(actual.Type, Is.EqualTo(type));
            Assert.That(actual.Descriptions, Is.EqualTo(descriptions));
            Assert.That(actual.Contents, Is.EqualTo(contents));
            Assert.That(actual.Length, Is.EqualTo(length));
            Assert.That(actual.Width, Is.EqualTo(width));
        }
    }
}
