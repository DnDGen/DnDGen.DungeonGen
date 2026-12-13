using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class TrapDataSelectionTests
    {
        private TrapDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new TrapDataSelection();
        }

        [Test]
        public void TrapDataSelectionIsInitialized()
        {
            Assert.That(selection.Name, Is.Empty);
            Assert.That(selection.Descriptions, Is.Empty);
            Assert.That(selection.ChallengeRating, Is.Zero);
            Assert.That(selection.SearchDC, Is.Zero);
            Assert.That(selection.DisableDeviceDC, Is.Zero);
        }

        [Test]
        public void SectionCountIs5()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(5));
        }

        [Test]
        public void SeparatorsDoNotCollide()
        {
            Assert.That(selection.Separator, Is.EqualTo('@').And.Not.EqualTo(TrapDataSelection.Delimiter));
            Assert.That(TrapDataSelection.Delimiter, Is.EqualTo('|').And.Not.EqualTo(selection.Separator));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData("my trap", new string[0], 1, 20, 20);
                yield return new TestCaseData("my trap", new[] { "my description" }, 1, 20, 20);
                yield return new TestCaseData("my trap", new[] { "my description", "other description, with 1d6 damage", "10' deep" }, 1, 20, 20);
                yield return new TestCaseData("my trap", new[] { "my description" }, 0, 20, 20);
                yield return new TestCaseData("my trap", new[] { "my description" }, 9266, 20, 20);
                yield return new TestCaseData("my trap", new[] { "my description" }, 1, 0, 20);
                yield return new TestCaseData("my trap", new[] { "my description" }, 1, 90210, 20);
                yield return new TestCaseData("my trap", new[] { "my description" }, 1, 20, 0);
                yield return new TestCaseData("my trap", new[] { "my description" }, 1, 20, 42);
                yield return new TestCaseData("Melf's acid arrow trap", new[] { "Magic device", "spell effect: melf's acid arrow" }, 3, 27, 27);
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            var data = BuildData(name, descriptions, challengeRating, searchDC, disableDeviceDC);

            var newSelection = TrapDataSelection.Map(data);
            AssertSelection(newSelection, name, descriptions, challengeRating, searchDC, disableDeviceDC);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            var newSelection = BuildSelection(name, descriptions, challengeRating, searchDC, disableDeviceDC);

            var data = TrapDataSelection.Map(newSelection);
            var expected = BuildData(name, descriptions, challengeRating, searchDC, disableDeviceDC);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_ReturnsSelection(string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            var data = BuildData(name, descriptions, challengeRating, searchDC, disableDeviceDC);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, name, descriptions, challengeRating, searchDC, disableDeviceDC);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_ReturnsString(string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            var newSelection = BuildSelection(name, descriptions, challengeRating, searchDC, disableDeviceDC);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(name, descriptions, challengeRating, searchDC, disableDeviceDC);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.TrapData.Name] = name;
            data[DataIndexConstants.TrapData.Descriptions] = string.Join(TrapDataSelection.Delimiter, descriptions);
            data[DataIndexConstants.TrapData.ChallengeRating] = challengeRating.ToString();
            data[DataIndexConstants.TrapData.SearchDC] = searchDC.ToString();
            data[DataIndexConstants.TrapData.DisableDeviceDC] = disableDeviceDC.ToString();

            return data;
        }

        private static TrapDataSelection BuildSelection(string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            return new TrapDataSelection
            {
                Name = name,
                Descriptions = descriptions,
                ChallengeRating = challengeRating,
                SearchDC = searchDC,
                DisableDeviceDC = disableDeviceDC,
            };
        }

        private static void AssertSelection(TrapDataSelection actual, string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            Assert.That(actual.Name, Is.EqualTo(name));
            Assert.That(actual.Descriptions, Is.EqualTo(descriptions));
            Assert.That(actual.ChallengeRating, Is.EqualTo(challengeRating));
            Assert.That(actual.SearchDC, Is.EqualTo(searchDC));
            Assert.That(actual.DisableDeviceDC, Is.EqualTo(disableDeviceDC));
        }
    }
}
