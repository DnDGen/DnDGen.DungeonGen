using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Generators.ContentGenerators;
using DnDGen.DungeonGen.Generators.ExitGenerators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using Ninject.Modules;

namespace DnDGen.DungeonGen.IoC.Modules
{
    internal class GeneratorsModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IDungeonGenerator>().To<DungeonGenerator>();

            Bind<IAreaGeneratorFactory>().To<AreaGeneratorFactory>();

            Bind<ITrapGenerator>().To<TrapGenerator>();
            Bind<IContentsGenerator>().To<ContentsGenerator>();
            Bind<IPoolGenerator>().To<PoolGenerator>();

            Bind<IAreaGenerator>().To<CaveGenerator>().Named(AreaTypeConstants.Cave);
            Bind<IAreaGenerator>().To<ChamberGenerator>().Named(AreaTypeConstants.Chamber);
            Bind<IAreaGenerator>().To<DoorGenerator>().Named(AreaTypeConstants.Door);
            Bind<IAreaGenerator>().To<HallGenerator>().Named(AreaTypeConstants.Hall);
            Bind<IAreaGenerator>().To<RoomGenerator>().Named(AreaTypeConstants.Room);
            Bind<IAreaGenerator>().To<ParallelPassageGenerator>().Named(SidePassageConstants.ParallelPassage);
            Bind<IAreaGenerator>().To<SidePassageGenerator>().Named(AreaTypeConstants.SidePassage);
            Bind<IAreaGenerator>().To<SpecialAreaGenerator>().Named(AreaTypeConstants.Special);
            Bind<IAreaGenerator>().To<StairsGenerator>().Named(AreaTypeConstants.Stairs);
            Bind<IAreaGenerator>().To<TurnGenerator>().Named(AreaTypeConstants.Turn);

            Bind<IExitGenerator>().To<ChamberExitGenerator>().Named(AreaTypeConstants.Chamber);
            Bind<IExitGenerator>().To<RoomExitGenerator>().Named(AreaTypeConstants.Room);
        }
    }
}
