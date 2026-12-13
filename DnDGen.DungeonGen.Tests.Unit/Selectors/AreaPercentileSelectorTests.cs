using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;
using System;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors
{
    [TestFixture]
    public class AreaPercentileSelectorTests
    {
        private IAreaPercentileSelector areaPercentileSelector;
        private Mock<IPercentileDataSelector<AreaDataSelection>> mockInnerSelector;
        private Mock<Dice> mockDice;

        [SetUp]
        public void Setup()
        {
            mockInnerSelector = new Mock<IPercentileDataSelector<AreaDataSelection>>();
            mockDice = new Mock<Dice>();
            areaPercentileSelector = new AreaPercentileSelector(mockInnerSelector.Object, mockDice.Object);

            mockDice.Setup(d => d.Roll(It.IsAny<string>())).Returns((string s) => ParseRoll(s));
        }

        private PartialRoll ParseRoll(string roll)
        {
            var result = 0;
            if (!int.TryParse(roll, out result))
                throw new ArgumentException(roll + " is not set up to be rolled");

            var mockPartialRoll = new Mock<PartialRoll>();
            mockPartialRoll.Setup(r => r.AsSum<int>()).Returns(result);

            return mockPartialRoll.Object;
        }

        private void SetUpRoll(string roll, int result)
        {
            var mockPartialRoll = new Mock<PartialRoll>();
            mockPartialRoll.Setup(r => r.AsSum<int>()).Returns(result);
            mockDice.Setup(d => d.Roll(roll)).Returns(mockPartialRoll.Object);
        }

        private void SetUpRollSequence(string roll, int first, int second)
        {
            var firstRoll = new Mock<PartialRoll>();
            firstRoll.Setup(r => r.AsSum<int>()).Returns(first);

            var secondRoll = new Mock<PartialRoll>();
            secondRoll.Setup(r => r.AsSum<int>()).Returns(second);

            mockDice
                .SetupSequence(d => d.Roll(roll))
                .Returns(firstRoll.Object)
                .Returns(secondRoll.Object)
                .Returns(firstRoll.Object);
        }

        private void SetUpSelection(AreaDataSelection selection)
        {
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(selection);
        }

        private static void AssertArea(Area area, string type, string[] descriptions, string[] contents, int length, int width)
        {
            Assert.That(area, Is.Not.Null);
            Assert.That(area.Type, Is.EqualTo(type));
            Assert.That(area.Descriptions, Is.EqualTo(descriptions));
            Assert.That(area.Length, Is.EqualTo(length));
            Assert.That(area.Width, Is.EqualTo(width));
            Assert.That(area.Contents.Encounters, Is.Empty);
            Assert.That(area.Contents.Miscellaneous, Is.EqualTo(contents));
            Assert.That(area.Contents.Traps, Is.Empty);
            Assert.That(area.Contents.Treasures, Is.Empty);
            Assert.That(area.Contents.Pool, Is.Null);
        }

        [Test]
        public void ReturnAreaTypeFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type" });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnEmptyAreaFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection());

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, string.Empty, [], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnDescriptionFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Descriptions = ["description"] });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", ["description"], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnMultipleDescriptionsFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Descriptions = ["description", "other description"] });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", ["description", "other description"], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void BUG_DoNotReplaceRollsInDescriptions()
        {
            SetUpSelection(new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description of 1d2 things", "other description of 3d4 things"],
            });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", ["description of 1d2 things", "other description of 3d4 things"], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnLengthFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Length = "9266" });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], [], 9266, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnRandomLength()
        {
            SetUpRoll("1d2", 9266);
            SetUpSelection(new AreaDataSelection { Type = "area type", Length = "1d2" });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], [], 9266, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnWidthFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Width = "90210" });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], [], 0, 90210);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnRandomWidth()
        {
            SetUpRoll("3d4", 90210);
            SetUpSelection(new AreaDataSelection { Type = "area type", Width = "3d4" });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], [], 0, 90210);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnRandomDimensionsWithRollsContainingOperators()
        {
            SetUpRoll("1d12*5+250", 9266);
            SetUpRoll("1d12*5+350", 90210);
            SetUpSelection(new AreaDataSelection { Type = "area type", Length = "1d12*5+250", Width = "1d12*5+350" });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], [], 9266, 90210);
        }

        [Test]
        public void RollDimensionsOncePerRead()
        {
            SetUpRoll("1d2", 9266);
            SetUpRoll("3d4", 90210);
            SetUpSelection(new AreaDataSelection { Type = "area type", Length = "1d2", Width = "3d4" });

            areaPercentileSelector.SelectFrom("table name");

            mockDice.Verify(d => d.Roll("1d2"), Times.Once);
            mockDice.Verify(d => d.Roll("3d4"), Times.Once);
        }

        [Test]
        public void ReturnContentsFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Contents = ["contents"] });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], ["contents"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnMultipleContentsFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Contents = ["contents", "more contents", "even more contents"] });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], ["contents", "more contents", "even more contents"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnNumericContentsFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Contents = ["42", "600"] });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], ["42", "600"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnMultipleNumericContentsFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Contents = ["42", "600", "even more contents"] });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], ["42", "600", "even more contents"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnDuplicateContentsInOrder()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type", Contents = ["60", "60"] });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", [], ["60", "60"], 0, 0);
        }

        [Test]
        public void ReturnContentsOnlyAreaFromInnerSelector()
        {
            SetUpSelection(new AreaDataSelection { Contents = ["Encounter"], Length = "9266", Width = "90210" });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, string.Empty, [], ["Encounter"], 9266, 90210);
        }

        [Test]
        public void ReturnFullAreaFromInnerSelector()
        {
            SetUpRoll("1d2", 9266);
            SetUpRoll("3d4", 90210);
            SetUpSelection(new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description", "other description"],
                Contents = ["contents", "more contents", "even more contents"],
                Length = "1d2",
                Width = "3d4",
            });

            var area = areaPercentileSelector.SelectFrom("table name");
            AssertArea(area, "area type", ["description", "other description"], ["contents", "more contents", "even more contents"], 9266, 90210);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnNewAreaOnEachRead()
        {
            SetUpSelection(new AreaDataSelection { Type = "area type" });

            var first = areaPercentileSelector.SelectFrom("table name");
            var second = areaPercentileSelector.SelectFrom("table name");

            Assert.That(second, Is.Not.SameAs(first));
        }

        [Test]
        public void RerollDimensionsOnEachRead()
        {
            SetUpRollSequence("1d2", 9266, 42);
            SetUpRollSequence("3d4", 90210, 600);
            SetUpSelection(new AreaDataSelection { Type = "area type", Length = "1d2", Width = "3d4" });

            var first = areaPercentileSelector.SelectFrom("table name");
            var second = areaPercentileSelector.SelectFrom("table name");
            var third = areaPercentileSelector.SelectFrom("table name");

            AssertArea(first, "area type", [], [], 9266, 90210);
            AssertArea(second, "area type", [], [], 42, 600);
            AssertArea(third, "area type", [], [], 9266, 90210);
            mockDice.Verify(d => d.Roll("1d2"), Times.Exactly(3));
            mockDice.Verify(d => d.Roll("3d4"), Times.Exactly(3));
        }
    }
}
