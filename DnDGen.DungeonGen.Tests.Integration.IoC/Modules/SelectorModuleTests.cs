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
        public void AreaPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IAreaPercentileSelector, AreaPercentileSelector>();
        }

        [Test]
        public void AreaDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<AreaDataSelection>>();
        }

        [Test]
        public void AreaContentsDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<AreaContentsDataSelection>>();
        }

        [Test]
        public void FeatureQuantityDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<FeatureQuantityDataSelection>>();
        }

        [Test]
        public void CaveDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<CaveDataSelection>>();
        }

        [Test]
        public void DoorDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<DoorDataSelection>>();
        }

        [Test]
        public void ExitDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<ExitDataSelection>>();
        }

        [Test]
        public void SpecialAreaSizeDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<SpecialAreaSizeDataSelection>>();
        }

        [Test]
        public void StairsDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<StairsDataSelection>>();
        }

        [Test]
        public void TrapDataPercentileSelector_Resolves_AsNewInstance()
        {
            AssertInstanceOf<IPercentileDataSelector<TrapDataSelection>>();
        }
    }
}
