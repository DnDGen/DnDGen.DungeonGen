using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;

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
        }

        [Test]
        public void SelectFrom_Table_ReturnsAreaFromSelection()
        {
            mockDice.SetUpRoll("length roll", 9266);
            mockDice.SetUpRoll("width roll", 90210);

            var selection = new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description"],
                Contents = ["contents"],
                Length = "length roll",
                Width = "width roll",
            };

            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(selection);

            var area = areaPercentileSelector.SelectFrom("table name");
            Assert.That(area.Type, Is.EqualTo("area type"));
            Assert.That(area.Descriptions, Is.EqualTo(["description"]));
            Assert.That(area.Contents.Miscellaneous, Is.EqualTo(["contents"]));
            Assert.That(area.Length, Is.EqualTo(9266));
            Assert.That(area.Width, Is.EqualTo(90210));
        }

        [Test]
        public void SelectFrom_SameTableTwice_RollsDimensionsForEachCall()
        {
            mockDice.SetUpRollSequence("length roll", 9266, 42);
            mockDice.SetUpRollSequence("width roll", 90210, 600);

            var selection = new AreaDataSelection { Type = "area type", Length = "length roll", Width = "width roll" };
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(selection);

            var first = areaPercentileSelector.SelectFrom("table name");
            var second = areaPercentileSelector.SelectFrom("table name");

            Assert.That(first.Length, Is.EqualTo(9266));
            Assert.That(first.Width, Is.EqualTo(90210));
            Assert.That(second.Length, Is.EqualTo(42));
            Assert.That(second.Width, Is.EqualTo(600));
        }
    }
}
