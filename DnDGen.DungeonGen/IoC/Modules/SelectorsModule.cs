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

            Kernel.BindDataSelection<AreaDataSelection>();
            Kernel.BindDataSelection<ContentsDataSelection>();
            Kernel.BindDataSelection<TrapDataSelection>();
        }
    }
}
