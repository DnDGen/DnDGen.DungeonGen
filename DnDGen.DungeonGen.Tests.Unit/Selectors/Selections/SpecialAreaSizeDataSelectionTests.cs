using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class SpecialAreaSizeDataSelectionTests
    {
        private SpecialAreaSizeDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new SpecialAreaSizeDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.Size, Is.Zero);
            Assert.That(selection.RollAgain, Is.False);
        }

        [Test]
        public void SectionCount_Default_IsTwo()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(2));
        }

        [Test]
        public void Separator_Default_IsAtSign()
        {
            Assert.That(selection.Separator, Is.EqualTo('@'));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData(500, false);
                yield return new TestCaseData(900, false);
                yield return new TestCaseData(3400, false);
                yield return new TestCaseData(2000, true);
                yield return new TestCaseData(0, false);
                yield return new TestCaseData(0, true);
                yield return new TestCaseData(9266, true);
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(int size, bool rollAgain)
        {
            var data = BuildData(size, rollAgain);

            var newSelection = SpecialAreaSizeDataSelection.Map(data);
            AssertSelection(newSelection, size, rollAgain);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(int size, bool rollAgain)
        {
            var newSelection = BuildSelection(size, rollAgain);

            var data = SpecialAreaSizeDataSelection.Map(newSelection);
            var expected = BuildData(size, rollAgain);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(int size, bool rollAgain)
        {
            var data = BuildData(size, rollAgain);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, size, rollAgain);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(int size, bool rollAgain)
        {
            var newSelection = BuildSelection(size, rollAgain);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(size, rollAgain);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(int size, bool rollAgain)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.SpecialAreaSizeData.Size] = size.ToString();
            data[DataIndexConstants.SpecialAreaSizeData.RollAgain] = rollAgain.ToString();

            return data;
        }

        private static SpecialAreaSizeDataSelection BuildSelection(int size, bool rollAgain) => new()
        {
            Size = size,
            RollAgain = rollAgain,
        };

        private static void AssertSelection(SpecialAreaSizeDataSelection actual, int size, bool rollAgain)
        {
            Assert.That(actual.Size, Is.EqualTo(size));
            Assert.That(actual.RollAgain, Is.EqualTo(rollAgain));
        }
    }
}
