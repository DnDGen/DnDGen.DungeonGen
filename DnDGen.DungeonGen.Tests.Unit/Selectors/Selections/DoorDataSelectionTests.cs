using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class DoorDataSelectionTests
    {
        private DoorDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new DoorDataSelection();
        }

        [Test]
        public void Constructor_Default_InitializesEmptySelection()
        {
            Assert.That(selection.Descriptions, Is.Empty);
            Assert.That(selection.HasTrap, Is.False);
            Assert.That(selection.StuckDC, Is.Zero);
            Assert.That(selection.LockedDC, Is.Zero);
            Assert.That(selection.IsSpecial, Is.False);
            Assert.That(selection.DcBonus, Is.Zero);
            Assert.That(selection.WoodenDcOverride, Is.Zero);
            Assert.That(selection.NonWoodenDcOverride, Is.Zero);
        }

        [Test]
        public void SectionCount_Default_IsEight()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(8));
        }

        [Test]
        public void Separator_Default_DoesNotCollideWithDelimiter()
        {
            Assert.That(selection.Separator, Is.EqualTo('@').And.Not.EqualTo(DoorDataSelection.Delimiter));
            Assert.That(DoorDataSelection.Delimiter, Is.EqualTo('|').And.Not.EqualTo(selection.Separator));
        }

        private static IEnumerable<TestCaseData> AllSelections
        {
            get
            {
                yield return new TestCaseData(new string[0], false, 0, 0, false, 0, 0, 0);
                yield return new TestCaseData(new[] { "my description" }, false, 0, 0, false, 0, 0, 0);
                yield return new TestCaseData(new[] { "my description", "other description" }, false, 0, 0, false, 0, 0, 0);
                yield return new TestCaseData(new[] { "my description" }, true, 0, 0, false, 0, 0, 0);
                yield return new TestCaseData(new[] { "my description" }, false, 13, 0, false, 0, 0, 0);
                yield return new TestCaseData(new[] { "my description" }, false, 0, 15, false, 0, 0, 0);
                yield return new TestCaseData(new[] { "my description" }, true, 9266, 90210, false, 0, 0, 0);
                yield return new TestCaseData(new[] { "my special description" }, false, 0, 0, true, 2, 0, 0);
                yield return new TestCaseData(new[] { "my special description" }, false, 0, 0, true, 0, 30, 40);
                yield return new TestCaseData(new[] { "my special description" }, false, 0, 0, true, 0, 0, 40);
            }
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromString_ReturnsSelection(string[] descriptions, bool hasTrap, int stuckDc, int lockedDc, bool isSpecial, int dcBonus, int woodenOverride, int nonWoodenOverride)
        {
            var data = BuildData(descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);

            var newSelection = DoorDataSelection.Map(data);
            AssertSelection(newSelection, descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void Map_FromSelection_ReturnsString(string[] descriptions, bool hasTrap, int stuckDc, int lockedDc, bool isSpecial, int dcBonus, int woodenOverride, int nonWoodenOverride)
        {
            var newSelection = BuildSelection(descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);

            var data = DoorDataSelection.Map(newSelection);
            var expected = BuildData(descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);
            Assert.That(data, Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapTo_SplitData_ReturnsSelection(string[] descriptions, bool hasTrap, int stuckDc, int lockedDc, bool isSpecial, int dcBonus, int woodenOverride, int nonWoodenOverride)
        {
            var data = BuildData(descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);

            var newSelection = selection.MapTo(data);
            AssertSelection(newSelection, descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);
        }

        [TestCaseSource(nameof(AllSelections))]
        public void MapFrom_Selection_ReturnsSplitData(string[] descriptions, bool hasTrap, int stuckDc, int lockedDc, bool isSpecial, int dcBonus, int woodenOverride, int nonWoodenOverride)
        {
            var newSelection = BuildSelection(descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);

            var data = selection.MapFrom(newSelection);
            var expected = BuildData(descriptions, hasTrap, stuckDc, lockedDc, isSpecial, dcBonus, woodenOverride, nonWoodenOverride);
            Assert.That(data, Is.EqualTo(expected));
        }

        private string[] BuildData(string[] descriptions, bool hasTrap, int stuckDc, int lockedDc, bool isSpecial, int dcBonus, int woodenOverride, int nonWoodenOverride)
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.DoorData.Descriptions] = string.Join(DoorDataSelection.Delimiter, descriptions);
            data[DataIndexConstants.DoorData.HasTrap] = hasTrap.ToString();
            data[DataIndexConstants.DoorData.StuckDC] = stuckDc.ToString();
            data[DataIndexConstants.DoorData.LockedDC] = lockedDc.ToString();
            data[DataIndexConstants.DoorData.IsSpecial] = isSpecial.ToString();
            data[DataIndexConstants.DoorData.DcBonus] = dcBonus.ToString();
            data[DataIndexConstants.DoorData.WoodenDcOverride] = woodenOverride.ToString();
            data[DataIndexConstants.DoorData.NonWoodenDcOverride] = nonWoodenOverride.ToString();

            return data;
        }

        private static DoorDataSelection BuildSelection(string[] descriptions, bool hasTrap, int stuckDc, int lockedDc, bool isSpecial, int dcBonus, int woodenOverride, int nonWoodenOverride) => new()
        {
            Descriptions = descriptions,
            HasTrap = hasTrap,
            StuckDC = stuckDc,
            LockedDC = lockedDc,
            IsSpecial = isSpecial,
            DcBonus = dcBonus,
            WoodenDcOverride = woodenOverride,
            NonWoodenDcOverride = nonWoodenOverride,
        };

        private static void AssertSelection(DoorDataSelection actual, string[] descriptions, bool hasTrap, int stuckDc, int lockedDc, bool isSpecial, int dcBonus, int woodenOverride, int nonWoodenOverride)
        {
            Assert.That(actual.Descriptions, Is.EqualTo(descriptions));
            Assert.That(actual.HasTrap, Is.EqualTo(hasTrap));
            Assert.That(actual.StuckDC, Is.EqualTo(stuckDc));
            Assert.That(actual.LockedDC, Is.EqualTo(lockedDc));
            Assert.That(actual.IsSpecial, Is.EqualTo(isSpecial));
            Assert.That(actual.DcBonus, Is.EqualTo(dcBonus));
            Assert.That(actual.WoodenDcOverride, Is.EqualTo(woodenOverride));
            Assert.That(actual.NonWoodenDcOverride, Is.EqualTo(nonWoodenOverride));
        }
    }
}
