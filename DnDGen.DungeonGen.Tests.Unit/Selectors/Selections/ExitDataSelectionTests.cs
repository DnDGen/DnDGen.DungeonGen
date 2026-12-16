using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class ExitDataSelectionTests
    {
        private ExitDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new ExitDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.Type, Is.Empty);
            Assert.That(selection.AreaSizeThreshold, Is.Zero);
            Assert.That(selection.Quantity, Is.EqualTo("0"));
        }

        [Test]
        public void SectionCount_Default_IsThree()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(3));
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
                yield return new TestCaseData(AreaTypeConstants.Door, 600, "1");
                yield return new TestCaseData(AreaTypeConstants.Door, 600, "2");
                yield return new TestCaseData(AreaTypeConstants.Door, 600, "3");
                yield return new TestCaseData(AreaTypeConstants.Door, 1200, "0");
                yield return new TestCaseData(AreaTypeConstants.Door, 1600, "0");
                yield return new TestCaseData(AreaTypeConstants.Door, 0, "1d4");
                yield return new TestCaseData(AreaTypeConstants.Hall, 0, "1");
                yield return new TestCaseData(AreaTypeConstants.Hall, 600, "1");
                yield return new TestCaseData(AreaTypeConstants.Hall, 90210, "9266");
                yield return new TestCaseData(AreaTypeConstants.Hall, 0, "1d4+1");
                yield return new TestCaseData("my exit", 42, "1d12*5+250");
                yield return new TestCaseData("", 0, "0");
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string type, int areaSizeThreshold, string quantity)
        {
            var data = BuildData(type, areaSizeThreshold, quantity);

            var newSelection = ExitDataSelection.Map(data);
            AssertSelection(newSelection, type, areaSizeThreshold, quantity);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string type, int areaSizeThreshold, string quantity)
        {
            var newSelection = BuildSelection(type, areaSizeThreshold, quantity);

            var data = ExitDataSelection.Map(newSelection);
            var expected = BuildData(type, areaSizeThreshold, quantity);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string type, int areaSizeThreshold, string quantity)
        {
            var data = BuildData(type, areaSizeThreshold, quantity);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, type, areaSizeThreshold, quantity);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string type, int areaSizeThreshold, string quantity)
        {
            var newSelection = BuildSelection(type, areaSizeThreshold, quantity);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(type, areaSizeThreshold, quantity);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string type, int areaSizeThreshold, string quantity)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.ExitData.Type] = type;
            data[DataIndexConstants.ExitData.AreaSizeThreshold] = areaSizeThreshold.ToString();
            data[DataIndexConstants.ExitData.Quantity] = quantity;

            return data;
        }

        private static ExitDataSelection BuildSelection(string type, int areaSizeThreshold, string quantity) => new()
        {
            Type = type,
            AreaSizeThreshold = areaSizeThreshold,
            Quantity = quantity,
        };

        private static void AssertSelection(ExitDataSelection actual, string type, int areaSizeThreshold, string quantity)
        {
            Assert.That(actual.Type, Is.EqualTo(type));
            Assert.That(actual.AreaSizeThreshold, Is.EqualTo(areaSizeThreshold));
            Assert.That(actual.Quantity, Is.EqualTo(quantity));
        }
    }
}
