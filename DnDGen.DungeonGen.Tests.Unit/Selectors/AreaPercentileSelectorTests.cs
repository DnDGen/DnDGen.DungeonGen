using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using Moq;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Unit.Selectors
{
    [TestFixture]
    public class AreaPercentileSelectorTests
    {
        private IAreaPercentileSelector areaPercentileSelector;
        private Mock<IPercentileDataSelector<AreaDataSelection>> mockInnerSelector;
        private Mock<IAreaDataMapper> mockMapper;

        [SetUp]
        public void Setup()
        {
            mockInnerSelector = new Mock<IPercentileDataSelector<AreaDataSelection>>();
            mockMapper = new Mock<IAreaDataMapper>();
            areaPercentileSelector = new AreaPercentileSelector(mockInnerSelector.Object, mockMapper.Object);
        }

        [Test]
        public void ReturnMappedAreaFromTable()
        {
            var selection = new AreaDataSelection { Type = "area type" };
            var area = new Area { Type = "mapped area type" };

            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(selection);
            mockMapper.Setup(m => m.Map(selection)).Returns(area);

            var selectedArea = areaPercentileSelector.SelectFrom("table name");
            Assert.That(selectedArea, Is.SameAs(area));
        }

        [Test]
        public void ReadEachTableByName()
        {
            var selection = new AreaDataSelection { Type = "area type" };
            var otherSelection = new AreaDataSelection { Type = "other area type" };
            var area = new Area { Type = "mapped area type" };
            var otherArea = new Area { Type = "other mapped area type" };

            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "table name")).Returns(selection);
            mockInnerSelector.Setup(s => s.SelectFrom(Config.Name, "other table name")).Returns(otherSelection);
            mockMapper.Setup(m => m.Map(selection)).Returns(area);
            mockMapper.Setup(m => m.Map(otherSelection)).Returns(otherArea);

            Assert.That(areaPercentileSelector.SelectFrom("table name"), Is.SameAs(area));
            Assert.That(areaPercentileSelector.SelectFrom("other table name"), Is.SameAs(otherArea));
        }
    }
}
