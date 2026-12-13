using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.IoC.Modules
{
    [TestFixture]
    public class SelectorModuleTests : IoCTests
    {
        [Test]
        public void AreaPercentileSelectorIsNotASingleton()
        {
            AssertInstanceOf<IAreaPercentileSelector, AreaPercentileSelector>();
        }

        [Test]
        public void AreaDataMapperIsNotASingleton()
        {
            AssertInstanceOf<IAreaDataMapper, AreaDataMapper>();
        }

        [Test]
        public void DungeonAreaSelectorIsNotASingleton()
        {
            AssertInstanceOf<IDungeonAreaSelector, DungeonAreaSelector>();
        }

        [Test]
        public void TypeAndAmountPercentileSelectorResolves()
        {
            AssertInstanceOf<IPercentileTypeAndAmountSelector>();
        }

        [Test]
        public void AreaDataCollectionSelectorResolves()
        {
            AssertInstanceOf<ICollectionDataSelector<AreaDataSelection>>();
        }

        [Test]
        public void AreaDataSelectorIsNotASingleton()
        {
            AssertInstanceOf<IPercentileDataSelector<AreaDataSelection>>();
        }

        [Test]
        public void TrapDataSelectorIsNotASingleton()
        {
            AssertInstanceOf<IPercentileDataSelector<TrapDataSelection>>();
        }
    }
}
