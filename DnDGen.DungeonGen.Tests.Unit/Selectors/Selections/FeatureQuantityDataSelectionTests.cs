using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class FeatureQuantityDataSelectionTests
    {
        private FeatureQuantityDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new FeatureQuantityDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.MinorFeatureQuantity, Is.EqualTo("0"));
            Assert.That(selection.MajorFeatureQuantity, Is.EqualTo("0"));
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
                yield return new TestCaseData("0", "0");
                yield return new TestCaseData("1d4", "0");
                yield return new TestCaseData("0", "1d4");
                yield return new TestCaseData("1d4", "1d4");
                yield return new TestCaseData("9266", "90210");
                yield return new TestCaseData("1d12*5+250", "1d12*5+350");
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var data = BuildData(minorFeatureQuantity, majorFeatureQuantity);

            var newSelection = FeatureQuantityDataSelection.Map(data);
            AssertSelection(newSelection, minorFeatureQuantity, majorFeatureQuantity);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var newSelection = BuildSelection(minorFeatureQuantity, majorFeatureQuantity);

            var data = FeatureQuantityDataSelection.Map(newSelection);
            var expected = BuildData(minorFeatureQuantity, majorFeatureQuantity);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var data = BuildData(minorFeatureQuantity, majorFeatureQuantity);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, minorFeatureQuantity, majorFeatureQuantity);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var newSelection = BuildSelection(minorFeatureQuantity, majorFeatureQuantity);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(minorFeatureQuantity, majorFeatureQuantity);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string minorFeatureQuantity, string majorFeatureQuantity)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.FeatureQuantityData.MinorFeatureQuantity] = minorFeatureQuantity;
            data[DataIndexConstants.FeatureQuantityData.MajorFeatureQuantity] = majorFeatureQuantity;

            return data;
        }

        private static FeatureQuantityDataSelection BuildSelection(string minorFeatureQuantity, string majorFeatureQuantity) => new()
        {
            MinorFeatureQuantity = minorFeatureQuantity,
            MajorFeatureQuantity = majorFeatureQuantity,
        };

        private static void AssertSelection(FeatureQuantityDataSelection actual, string minorFeatureQuantity, string majorFeatureQuantity)
        {
            Assert.That(actual.MinorFeatureQuantity, Is.EqualTo(minorFeatureQuantity));
            Assert.That(actual.MajorFeatureQuantity, Is.EqualTo(majorFeatureQuantity));
        }
    }
}
