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
            Bind<IAreaDataMapper>().To<AreaDataMapper>();
            Bind<IDungeonAreaSelector>().To<DungeonAreaSelector>();

            Kernel.BindDataSelection<AreaDataSelection>();
            Kernel.BindDataSelection<TrapDataSelection>();
        }
    }
}
