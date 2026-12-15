using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class StairsDataSelectionTests
    {
        private StairsDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new StairsDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.Descriptions, Is.Empty);
            Assert.That(selection.HasChamber, Is.False);
            Assert.That(selection.LevelChange, Is.Zero);
            Assert.That(selection.DeadEndChance, Is.Zero);
            Assert.That(selection.ChuteLevels, Is.Zero);
        }

        [Test]
        public void SectionCount_Default_IsFive()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(5));
        }

        [Test]
        public void Separator_Default_DoesNotCollideWithDelimiter()
        {
            Assert.That(selection.Separator, Is.EqualTo('@').And.Not.EqualTo(StairsDataSelection.Delimiter));
            Assert.That(StairsDataSelection.Delimiter, Is.EqualTo('|').And.Not.EqualTo(selection.Separator));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData(new string[0], false, 1, 5, 0);
                yield return new TestCaseData(new string[0], false, 3, 15, 0);
                yield return new TestCaseData(new string[0], false, 9266, 0, 0);
                yield return new TestCaseData(new string[0], false, 0, 0, 0);
                yield return new TestCaseData(new string[0], false, -1, 0, 0);
                yield return new TestCaseData(new string[0], false, -9266, 0, 0);
                yield return new TestCaseData(new string[0], false, 1, 90210, 0);
                yield return new TestCaseData(new string[0], false, -1, 100, 2);
                yield return new TestCaseData(new string[0], false, 1, 100, 1);
                yield return new TestCaseData(new[] { DescriptionConstants.Chimney }, false, 2, 0, 0);
                yield return new TestCaseData(new string[0], true, 1, 0, 0);
                yield return new TestCaseData(new[] { DescriptionConstants.Chimney }, false, -2, 0, 0);
                yield return new TestCaseData(new[] { DescriptionConstants.TrapDoor }, false, 1, 0, 0);
                yield return new TestCaseData(new[] { "my description", "other description, with 1d6 damage", "10' deep" }, true, 42, 600, 0);
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels)
        {
            var data = BuildData(descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);

            var newSelection = StairsDataSelection.Map(data);
            AssertSelection(newSelection, descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels)
        {
            var newSelection = BuildSelection(descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);

            var data = StairsDataSelection.Map(newSelection);
            var expected = BuildData(descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels)
        {
            var data = BuildData(descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels)
        {
            var newSelection = BuildSelection(descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(descriptions, hasChamber, levelChange, deadEndChance, chuteLevels);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.StairsData.Descriptions] = string.Join(StairsDataSelection.Delimiter, descriptions);
            data[DataIndexConstants.StairsData.HasChamber] = hasChamber.ToString();
            data[DataIndexConstants.StairsData.LevelChange] = levelChange.ToString();
            data[DataIndexConstants.StairsData.DeadEndChance] = deadEndChance.ToString();
            data[DataIndexConstants.StairsData.ChuteLevels] = chuteLevels.ToString();

            return data;
        }

        private static StairsDataSelection BuildSelection(string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels) => new()
        {
            Descriptions = descriptions,
            HasChamber = hasChamber,
            LevelChange = levelChange,
            DeadEndChance = deadEndChance,
            ChuteLevels = chuteLevels,
        };

        private static void AssertSelection(StairsDataSelection actual, string[] descriptions, bool hasChamber, int levelChange, int deadEndChance, int chuteLevels)
        {
            Assert.That(actual.Descriptions, Is.EqualTo(descriptions));
            Assert.That(actual.HasChamber, Is.EqualTo(hasChamber));
            Assert.That(actual.LevelChange, Is.EqualTo(levelChange));
            Assert.That(actual.DeadEndChance, Is.EqualTo(deadEndChance));
            Assert.That(actual.ChuteLevels, Is.EqualTo(chuteLevels));
        }
    }
}
