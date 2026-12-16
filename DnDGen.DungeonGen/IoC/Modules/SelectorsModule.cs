using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.IoC.Modules;
using Ninject.Modules;

namespace DnDGen.DungeonGen.IoC.Modules
{
    internal class SelectorsModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IAreaPercentileSelector>().To<AreaPercentileSelector>();

            Kernel.BindDataSelection<AreaContentsDataSelection>();
            Kernel.BindDataSelection<AreaDataSelection>();
            Kernel.BindDataSelection<CaveDataSelection>();
            Kernel.BindDataSelection<DoorDataSelection>();
            Kernel.BindDataSelection<FeatureQuantityDataSelection>();
            Kernel.BindDataSelection<ExitDataSelection>();
            Kernel.BindDataSelection<SpecialAreaSizeDataSelection>();
            Kernel.BindDataSelection<StairsDataSelection>();
            Kernel.BindDataSelection<TrapDataSelection>();
        }
    }
}
