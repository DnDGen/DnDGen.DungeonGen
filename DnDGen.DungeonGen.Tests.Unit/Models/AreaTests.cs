using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Unit.Models
{
    [TestFixture]
    public class AreaTests
    {
        private Area area;
        private Mock<Dice> mockDice;

        [SetUp]
        public void Setup()
        {
            area = new Area();
            mockDice = new Mock<Dice>();

            mockDice.SetUpRoll("0", 0);
        }

        [Test]
        public void Constructor_Default_InitializesEmptyArea()
        {
            Assert.That(area.Contents, Is.Not.Null);
            Assert.That(area.Descriptions, Is.Empty);
            Assert.That(area.Length, Is.EqualTo(0));
            Assert.That(area.Width, Is.EqualTo(0));
            Assert.That(area.SquareFeet, Is.EqualTo(0));
            Assert.That(area.Type, Is.Empty);
        }

        [Test]
        public void From_SelectionWithLengthAndWidth_ReturnsAreaWithSquareFeetOfLengthTimesWidth()
        {
            mockDice.SetUpRoll("length roll", 30);
            mockDice.SetUpRoll("width roll", 20);
            var selection = new AreaDataSelection { Type = "area type", Length = "length roll", Width = "width roll" };

            var newArea = Area.From(selection, mockDice.Object);
            Assert.That(newArea.SquareFeet, Is.EqualTo(600));
        }

        [Test]
        public void From_SelectionWithOnlyLength_ReturnsAreaWithUnknownSquareFeet()
        {
            mockDice.SetUpRoll("length roll", 30);
            var selection = new AreaDataSelection { Type = "area type", Length = "length roll" };

            var newArea = Area.From(selection, mockDice.Object);
            Assert.That(newArea.SquareFeet, Is.EqualTo(0));
        }

        [Test]
        public void From_SelectionWithOnlyWidth_ReturnsAreaWithUnknownSquareFeet()
        {
            mockDice.SetUpRoll("width roll", 20);
            var selection = new AreaDataSelection { Type = "area type", Width = "width roll" };

            var newArea = Area.From(selection, mockDice.Object);
            Assert.That(newArea.SquareFeet, Is.EqualTo(0));
        }

        [Test]
        public void From_EmptySelection_ReturnsAreaWithUnknownSquareFeet()
        {
            var newArea = Area.From(new AreaDataSelection(), mockDice.Object);
            Assert.That(newArea.SquareFeet, Is.EqualTo(0));
        }

        [Test]
        public void CalculateSquareFeet_LengthAndWidth_SetsTheProduct()
        {
            area.Length = 9266;
            area.Width = 42;

            area.CalculateSquareFeet();
            Assert.That(area.SquareFeet, Is.EqualTo(9266 * 42));
        }

        [Test]
        public void CalculateSquareFeet_WidthChanged_UpdatesTheProduct()
        {
            area.Length = 30;
            area.Width = 20;
            area.CalculateSquareFeet();

            area.Width = 40;
            area.CalculateSquareFeet();
            Assert.That(area.SquareFeet, Is.EqualTo(1200));
        }

        [Test]
        public void CalculateSquareFeet_WidthResetToZero_ClearsTheSquareFeet()
        {
            area.Length = 30;
            area.Width = 20;
            area.CalculateSquareFeet();

            area.Width = 0;
            area.CalculateSquareFeet();
            Assert.That(area.SquareFeet, Is.EqualTo(0));
        }

        [Test]
        public void CalculateSquareFeet_NoLength_LeavesSquareFeetUnknown()
        {
            area.Width = 20;

            area.CalculateSquareFeet();
            Assert.That(area.SquareFeet, Is.EqualTo(0));
        }

        private static void AssertArea(Area actual, string type, string[] descriptions, string[] contents, int length, int width)
        {
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual.Type, Is.EqualTo(type));
            Assert.That(actual.Descriptions, Is.EqualTo(descriptions));
            Assert.That(actual.Length, Is.EqualTo(length));
            Assert.That(actual.Width, Is.EqualTo(width));
            Assert.That(actual.Contents.Encounters, Is.Empty);
            Assert.That(actual.Contents.Miscellaneous, Is.EqualTo(contents));
            Assert.That(actual.Contents.Traps, Is.Empty);
            Assert.That(actual.Contents.Treasures, Is.Empty);
            Assert.That(actual.Contents.Pool, Is.Null);
        }

        [Test]
        public void From_SelectionWithType_ReturnsAreaWithType()
        {
            var selection = new AreaDataSelection { Type = "area type" };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], [], 0, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void From_EmptySelection_ReturnsEmptyArea()
        {
            var selection = new AreaDataSelection();

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, string.Empty, [], [], 0, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void From_SelectionWithDescription_ReturnsAreaWithDescription()
        {
            var selection = new AreaDataSelection { Type = "area type", Descriptions = ["description"] };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", ["description"], [], 0, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void From_SelectionWithMultipleDescriptions_ReturnsAreaWithAllDescriptions()
        {
            var selection = new AreaDataSelection { Type = "area type", Descriptions = ["description", "other description"] };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", ["description", "other description"], [], 0, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void BUG_From_SelectionWithRollsInDescriptions_ReturnsDescriptionsUnrolled()
        {
            var selection = new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description of 1d2 things", "other description of 3d4 things"],
            };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", ["description of 1d2 things", "other description of 3d4 things"], [], 0, 0);
            mockDice.Verify(d => d.Roll("1d2"), Times.Never);
            mockDice.Verify(d => d.Roll("3d4"), Times.Never);
        }

        [Test]
        public void From_SelectionWithLengthRoll_ReturnsAreaWithRolledLength()
        {
            mockDice.SetUpRoll("length roll", 9266);
            var selection = new AreaDataSelection { Type = "area type", Length = "length roll" };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], [], 9266, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void From_SelectionWithWidthRoll_ReturnsAreaWithRolledWidth()
        {
            mockDice.SetUpRoll("width roll", 90210);
            var selection = new AreaDataSelection { Type = "area type", Width = "width roll" };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], [], 0, 90210);
            Assert.That(newArea.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void From_SelectionWithOperatorsInRolls_RollsTheWholeExpression()
        {
            mockDice.SetUpRoll("1d12*5+250", 9266);
            mockDice.SetUpRoll("1d12*5+350", 90210);
            var selection = new AreaDataSelection { Type = "area type", Length = "1d12*5+250", Width = "1d12*5+350" };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], [], 9266, 90210);
        }

        [Test]
        public void From_SelectionWithRolls_RollsEachDimensionOnce()
        {
            mockDice.SetUpRoll("length roll", 9266);
            mockDice.SetUpRoll("width roll", 90210);
            var selection = new AreaDataSelection { Type = "area type", Length = "length roll", Width = "width roll" };

            Area.From(selection, mockDice.Object);

            mockDice.Verify(d => d.Roll("length roll"), Times.Once);
            mockDice.Verify(d => d.Roll("width roll"), Times.Once);
        }

        [Test]
        public void From_SameSelectionTwice_RollsDimensionsEachTime()
        {
            mockDice.SetUpRollSequence("length roll", 9266, 42);
            mockDice.SetUpRollSequence("width roll", 90210, 600);
            var selection = new AreaDataSelection { Type = "area type", Length = "length roll", Width = "width roll" };

            var first = Area.From(selection, mockDice.Object);
            var second = Area.From(selection, mockDice.Object);

            AssertArea(first, "area type", [], [], 9266, 90210);
            AssertArea(second, "area type", [], [], 42, 600);
        }

        [Test]
        public void From_SelectionWithContents_ReturnsAreaWithContents()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["contents"] };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], ["contents"], 0, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void From_SelectionWithMultipleContents_ReturnsAreaWithAllContents()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["contents", "more contents", "even more contents"] };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], ["contents", "more contents", "even more contents"], 0, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void From_SelectionWithNumericContents_ReturnsContentsAsStrings()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["42", "600", "even more contents"] };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], ["42", "600", "even more contents"], 0, 0);
            Assert.That(newArea.Contents.IsEmpty, Is.False);
        }

        [Test]
        public void From_SelectionWithDuplicateContents_ReturnsContentsInOrder()
        {
            var selection = new AreaDataSelection { Type = "area type", Contents = ["60", "60"] };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", [], ["60", "60"], 0, 0);
        }

        [Test]
        public void From_SelectionWithoutType_ReturnsAreaWithContentsAndDimensions()
        {
            mockDice.SetUpRoll("length roll", 9266);
            mockDice.SetUpRoll("width roll", 90210);
            var selection = new AreaDataSelection { Contents = ["Encounter"], Length = "length roll", Width = "width roll" };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, string.Empty, [], ["Encounter"], 9266, 90210);
        }

        [Test]
        public void From_FullSelection_ReturnsFullArea()
        {
            mockDice.SetUpRoll("length roll", 9266);
            mockDice.SetUpRoll("width roll", 90210);
            var selection = new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description", "other description"],
                Contents = ["contents", "more contents", "even more contents"],
                Length = "length roll",
                Width = "width roll",
            };

            var newArea = Area.From(selection, mockDice.Object);
            AssertArea(newArea, "area type", ["description", "other description"], ["contents", "more contents", "even more contents"], 9266, 90210);
            Assert.That(newArea.Contents.IsEmpty, Is.False);
        }
    }
}
