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

        private static PartialRoll ParseRoll(string roll)
        {
            if (!int.TryParse(roll, out var result))
                throw new ArgumentException(roll + " is not set up to be rolled");

            var mockPartialRoll = new Mock<PartialRoll>();
            mockPartialRoll.Setup(r => r.AsSum<int>()).Returns(result);

            return mockPartialRoll.Object;
        }

        private static Mock<PartialRoll> BuildRoll(int result)
        {
            var mockPartialRoll = new Mock<PartialRoll>();
            mockPartialRoll.Setup(r => r.AsSum<int>()).Returns(result);

            return mockPartialRoll;
        }

        [Test]
        public void ReturnAreaFromTable()
        {
            var selection = new AreaDataSelection
            {
                Type = "area type",
                Descriptions = ["description"],
                Contents = ["contents"],
                Length = "9266",
                Width = "90210",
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
        public void ReadEachTableByName()
        {
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(new AreaDataSelection { Type = "area type" });
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "other table name")).Returns(new AreaDataSelection { Type = "other area type" });

            Assert.That(areaPercentileSelector.SelectFrom("table name").Type, Is.EqualTo("area type"));
            Assert.That(areaPercentileSelector.SelectFrom("other table name").Type, Is.EqualTo("other area type"));
        }

        [Test]
        public void RollDimensionsWithTheDiceItWasGiven()
        {
            mockDice.Setup(d => d.Roll("1d2")).Returns(BuildRoll(9266).Object);
            mockDice.Setup(d => d.Roll("3d4")).Returns(BuildRoll(90210).Object);
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(new AreaDataSelection { Type = "area type", Length = "1d2", Width = "3d4" });

            var area = areaPercentileSelector.SelectFrom("table name");
            Assert.That(area.Length, Is.EqualTo(9266));
            Assert.That(area.Width, Is.EqualTo(90210));
        }

        [Test]
        public void ReturnNewAreaOnEachRead()
        {
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(new AreaDataSelection { Type = "area type" });

            var first = areaPercentileSelector.SelectFrom("table name");
            var second = areaPercentileSelector.SelectFrom("table name");

            Assert.That(second, Is.Not.SameAs(first));
        }

        [Test]
        public void RerollDimensionsOnEachRead()
        {
            mockDice
                .SetupSequence(d => d.Roll("1d2"))
                .Returns(BuildRoll(9266).Object)
                .Returns(BuildRoll(42).Object);
            mockDice
                .SetupSequence(d => d.Roll("3d4"))
                .Returns(BuildRoll(90210).Object)
                .Returns(BuildRoll(600).Object);
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(new AreaDataSelection { Type = "area type", Length = "1d2", Width = "3d4" });

            var first = areaPercentileSelector.SelectFrom("table name");
            var second = areaPercentileSelector.SelectFrom("table name");

            Assert.That(first.Length, Is.EqualTo(9266));
            Assert.That(first.Width, Is.EqualTo(90210));
            Assert.That(second.Length, Is.EqualTo(42));
            Assert.That(second.Width, Is.EqualTo(600));
            mockDice.Verify(d => d.Roll("1d2"), Times.Exactly(2));
            mockDice.Verify(d => d.Roll("3d4"), Times.Exactly(2));
        }
    }
}
