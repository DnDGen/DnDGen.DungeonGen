using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Models;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using Moq;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors
{
    [TestFixture]
    public class DungeonAreaSelectorTests
    {
        private IDungeonAreaSelector dungeonAreaSelector;
        private Mock<IPercentileTypeAndAmountSelector> mockTypeAndAmountSelector;
        private Mock<ICollectionDataSelector<AreaDataSelection>> mockDescriptorSelector;
        private Mock<IAreaDataMapper> mockMapper;

        [SetUp]
        public void Setup()
        {
            mockTypeAndAmountSelector = new Mock<IPercentileTypeAndAmountSelector>();
            mockDescriptorSelector = new Mock<ICollectionDataSelector<AreaDataSelection>>();
            mockMapper = new Mock<IAreaDataMapper>();
            dungeonAreaSelector = new DungeonAreaSelector(mockTypeAndAmountSelector.Object, mockDescriptorSelector.Object, mockMapper.Object);
        }

        private Area SetUpArea(string tableName, string descriptor, int amount)
        {
            var typeAndAmount = new TypeAndAmountDataSelection { Type = descriptor, Roll = "a roll", AmountAsDouble = amount };
            var descriptorData = new AreaDataSelection { Type = "type of " + descriptor };
            var area = new Area { Type = "area of " + descriptor };

            mockTypeAndAmountSelector.Setup(s => s.SelectFrom(Config.Name, tableName)).Returns(typeAndAmount);
            mockDescriptorSelector.Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, descriptor)).Returns(descriptorData);
            mockMapper.Setup(m => m.Map(descriptorData)).Returns(area);

            return area;
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(1337)]
        public void ReturnAreaAndQuantity(int amount)
        {
            var area = SetUpArea("table name", "my descriptor", amount);

            var selected = dungeonAreaSelector.SelectFrom("table name");
            Assert.That(selected.Area, Is.SameAs(area));
            Assert.That(selected.Quantity, Is.EqualTo(amount));
        }

        [Test]
        public void ReadEachTableByName()
        {
            var area = SetUpArea("table name", "my descriptor", 9266);
            var otherArea = SetUpArea("other table name", "other descriptor", 42);

            var selected = dungeonAreaSelector.SelectFrom("table name");
            var otherSelected = dungeonAreaSelector.SelectFrom("other table name");

            Assert.That(selected.Area, Is.SameAs(area));
            Assert.That(selected.Quantity, Is.EqualTo(9266));
            Assert.That(otherSelected.Area, Is.SameAs(otherArea));
            Assert.That(otherSelected.Quantity, Is.EqualTo(42));
        }

        [Test]
        public void SelectEachReadAgain()
        {
            var typeAndAmount = new TypeAndAmountDataSelection { Type = "my descriptor", Roll = "1d3", AmountAsDouble = 2 };
            var otherTypeAndAmount = new TypeAndAmountDataSelection { Type = "other descriptor", Roll = "1d3", AmountAsDouble = 3 };
            var descriptorData = new AreaDataSelection { Type = "type" };
            var otherDescriptorData = new AreaDataSelection { Type = "other type" };
            var area = new Area { Type = "area" };
            var otherArea = new Area { Type = "other area" };

            mockTypeAndAmountSelector.SetupSequence(s => s.SelectFrom(Config.Name, "table name"))
                .Returns(typeAndAmount)
                .Returns(otherTypeAndAmount);
            mockDescriptorSelector.Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, "my descriptor")).Returns(descriptorData);
            mockDescriptorSelector.Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, "other descriptor")).Returns(otherDescriptorData);
            mockMapper.Setup(m => m.Map(descriptorData)).Returns(area);
            mockMapper.Setup(m => m.Map(otherDescriptorData)).Returns(otherArea);

            var first = dungeonAreaSelector.SelectFrom("table name");
            var second = dungeonAreaSelector.SelectFrom("table name");

            Assert.That(first.Area, Is.SameAs(area));
            Assert.That(first.Quantity, Is.EqualTo(2));
            Assert.That(second.Area, Is.SameAs(otherArea));
            Assert.That(second.Quantity, Is.EqualTo(3));
        }
    }
}
