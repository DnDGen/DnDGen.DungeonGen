using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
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
        public void AreaDataSelectorIsNotASingleton()
        {
            AssertInstanceOf<IPercentileDataSelector<AreaDataSelection>>();
        }

        [Test]
        public void ContentsDataSelectorIsNotASingleton()
        {
            AssertInstanceOf<IPercentileDataSelector<ContentsDataSelection>>();
        }

        [Test]
        public void TrapDataSelectorIsNotASingleton()
        {
            AssertInstanceOf<IPercentileDataSelector<TrapDataSelection>>();
        }
    }
}
