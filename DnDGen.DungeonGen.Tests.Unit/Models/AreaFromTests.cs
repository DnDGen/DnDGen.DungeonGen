using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;
using System;

namespace DnDGen.DungeonGen.Tests.Unit.Models
{
    [TestFixture]
    public class AreaFromTests
    {
        private Mock<Dice> mockDice;

        [SetUp]
        public void Setup()
        {
            mockDice = new Mock<Dice>();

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
                .Returns(secondRoll.Object);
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
        public void ReturnAreaTypeFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type" };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnEmptyAreaFromSelection()
        {
            var selection = new AreaDataSelection();

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, string.Empty, [], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnDescriptionFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Descriptions = ["description"] };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", ["description"], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnMultipleDescriptionsFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Descriptions = ["description", "other description"] };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", ["description", "other description"], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void BUG_DoNotReplaceRollsInDescriptions()
        {
            var selection = new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description of 1d2 things", "other description of 3d4 things"],
            };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", ["description of 1d2 things", "other description of 3d4 things"], [], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnLengthFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Length = "9266" };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], [], 9266, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnRandomLength()
        {
            SetUpRoll("1d2", 9266);
            var selection = new AreaDataSelection { Type = "area type", Length = "1d2" };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], [], 9266, 0);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnWidthFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Width = "90210" };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], [], 0, 90210);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnRandomWidth()
        {
            SetUpRoll("3d4", 90210);
            var selection = new AreaDataSelection { Type = "area type", Width = "3d4" };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], [], 0, 90210);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ReturnRandomDimensionsWithRollsContainingOperators()
        {
            SetUpRoll("1d12*5+250", 9266);
            SetUpRoll("1d12*5+350", 90210);
            var selection = new AreaDataSelection { Type = "area type", Length = "1d12*5+250", Width = "1d12*5+350" };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], [], 9266, 90210);
        }

        [Test]
        public void RollDimensionsOncePerRead()
        {
            SetUpRoll("1d2", 9266);
            SetUpRoll("3d4", 90210);
            var selection = new AreaDataSelection { Type = "area type", Length = "1d2", Width = "3d4" };

            Area.From(selection, mockDice.Object);

            mockDice.Verify(d => d.Roll("1d2"), Times.Once);
            mockDice.Verify(d => d.Roll("3d4"), Times.Once);
        }

        [Test]
        public void ReturnContentsFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["contents"] };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], ["contents"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnMultipleContentsFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["contents", "more contents", "even more contents"] };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], ["contents", "more contents", "even more contents"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnNumericContentsFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["42", "600"] };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], ["42", "600"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnMultipleNumericContentsFromSelection()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["42", "600", "even more contents"] };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], ["42", "600", "even more contents"], 0, 0);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnDuplicateContentsInOrder()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["60", "60"] };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", [], ["60", "60"], 0, 0);
        }

        [Test]
        public void ReturnContentsOnlyAreaFromSelection()
        {
            var selection = new AreaDataSelection { Contents = ["Encounter"], Length = "9266", Width = "90210" };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, string.Empty, [], ["Encounter"], 9266, 90210);
        }

        [Test]
        public void ReturnFullAreaFromSelection()
        {
            SetUpRoll("1d2", 9266);
            SetUpRoll("3d4", 90210);
            var selection = new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description", "other description"],
                Contents = ["contents", "more contents", "even more contents"],
                Length = "1d2",
                Width = "3d4",
            };

            var area = Area.From(selection, mockDice.Object);
            AssertArea(area, "area type", ["description", "other description"], ["contents", "more contents", "even more contents"], 9266, 90210);
            Assert.That(area.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void ReturnNewAreaOnEachRead()
        {
            var selection = new AreaDataSelection { Type = "area type" };

            var first = Area.From(selection, mockDice.Object);
            var second = Area.From(selection, mockDice.Object);

            Assert.That(second, Is.Not.SameAs(first));
        }

        [Test]
        public void RerollDimensionsOnEachRead()
        {
            SetUpRollSequence("1d2", 9266, 42);
            SetUpRollSequence("3d4", 90210, 600);
            var selection = new AreaDataSelection { Type = "area type", Length = "1d2", Width = "3d4" };

            var first = Area.From(selection, mockDice.Object);
            var second = Area.From(selection, mockDice.Object);

            AssertArea(first, "area type", [], [], 9266, 90210);
            AssertArea(second, "area type", [], [], 42, 600);
            mockDice.Verify(d => d.Roll("1d2"), Times.Exactly(2));
            mockDice.Verify(d => d.Roll("3d4"), Times.Exactly(2));
        }
    }
}
