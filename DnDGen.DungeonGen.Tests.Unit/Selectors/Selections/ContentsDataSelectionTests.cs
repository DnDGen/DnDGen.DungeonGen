using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class ContentsDataSelectionTests
    {
        private ContentsDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new ContentsDataSelection();
        }

        [Test]
        public void ContentsDataSelectionIsInitialized()
        {
            Assert.That(selection.Contents, Is.Empty);
        }

        [Test]
        public void SectionCountIs1()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(1));
        }

        [Test]
        public void SeparatorsDoNotCollide()
        {
            Assert.That(selection.Separator, Is.EqualTo('@').And.Not.EqualTo(ContentsDataSelection.Delimiter));
            Assert.That(ContentsDataSelection.Delimiter, Is.EqualTo('|').And.Not.EqualTo(selection.Separator));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData((object)new string[0]);
                yield return new TestCaseData((object)new[] { "my contents" });
                yield return new TestCaseData((object)new[] { "my contents", "other contents, with a comma" });
                yield return new TestCaseData((object)new[] { "my contents", "other contents", "even more contents" });
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string[] contents)
        {
            var data = BuildData(contents);

            var newSelection = ContentsDataSelection.Map(data);
            Assert.That(newSelection.Contents, Is.EqualTo(contents));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string[] contents)
        {
            var newSelection = new ContentsDataSelection { Contents = contents };

            var data = ContentsDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(BuildData(contents)));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_ReturnsSelection(string[] contents)
        {
            var data = BuildData(contents);

            var newSelection = selection.MapTo(data);
            Assert.That(newSelection.Contents, Is.EqualTo(contents));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_ReturnsString(string[] contents)
        {
            var newSelection = new ContentsDataSelection { Contents = contents };

            var data = selection.MapFrom(newSelection);
            Assert.That(data, Is.EqualTo(BuildData(contents)));
        }

        private string[] BuildData(string[] contents)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.ContentsData.Contents] = string.Join(ContentsDataSelection.Delimiter, contents);

            return data;
        }
    }
}
