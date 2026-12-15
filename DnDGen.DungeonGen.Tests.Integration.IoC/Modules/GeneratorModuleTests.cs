using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Generators.ContentGenerators;
using DnDGen.DungeonGen.Generators.ExitGenerators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Generators;
using DnDGen.RollGen;
using DnDGen.TreasureGen.Generators;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.IoC.Modules
{
    [TestFixture]
    public class GeneratorModuleTests : IoCTests
    {
        [Test]
        public void DungeonGeneratorIsInjected()
        {
            AssertInstanceOf<IDungeonGenerator, DungeonGenerator>();
        }

        [Test]
        public void AreaGeneratorFactoryIsInjected()
        {
            AssertInstanceOf<IAreaGeneratorFactory, AreaGeneratorFactory>();
        }

        [Test]
        public void TrapGeneratorIsInjected()
        {
            AssertInstanceOf<ITrapGenerator, TrapGenerator>();
        }

        [Test]
        public void SpecialAreaGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, SpecialAreaGenerator>(AreaTypeConstants.Special);
        }

        [Test]
        public void ChamberGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, ChamberGenerator>(AreaTypeConstants.Chamber);
        }

        [Test]
        public void DoorGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, DoorGenerator>(AreaTypeConstants.Door);
        }

        [Test]
        public void HallGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, HallGenerator>(AreaTypeConstants.Hall);
        }

        [Test]
        public void RoomGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, RoomGenerator>(AreaTypeConstants.Room);
        }

        [Test]
        public void SidePassageGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, SidePassageGenerator>(AreaTypeConstants.SidePassage);
        }

        [Test]
        public void StairsGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, StairsGenerator>(AreaTypeConstants.Stairs);
        }

        [Test]
        public void TurnGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, TurnGenerator>(AreaTypeConstants.Turn);
        }

        [Test]
        public void RoomExitGeneratorIsInjected()
        {
            AssertInstanceOf<IExitGenerator, RoomExitGenerator>(AreaTypeConstants.Room);
        }

        [Test]
        public void ChamberExitGeneratorIsInjected()
        {
            AssertInstanceOf<IExitGenerator, ChamberExitGenerator>(AreaTypeConstants.Chamber);
        }

        [Test]
        public void ContentsGeneratorIsInjected()
        {
            AssertInstanceOf<IContentsGenerator, ContentsGenerator>();
        }

        [Test]
        public void PoolGeneratorIsInjected()
        {
            AssertInstanceOf<IPoolGenerator, PoolGenerator>();
        }

        [Test]
        public void CaveGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, CaveGenerator>(AreaTypeConstants.Cave);
        }

        [Test]
        public void ParallelPassageGeneratorIsInjected()
        {
            AssertInstanceOf<IAreaGenerator, ParallelPassageGenerator>(SidePassageConstants.ParallelPassage);
        }

        [Test]
        public void EXTERNAL_DiceIsInjected()
        {
            AssertInstanceOf<Dice>();
        }

        [Test]
        public void EXTERNAL_TreasureGeneratorIsInjected()
        {
            AssertInstanceOf<ITreasureGenerator>();
        }

        [Test]
        public void EXTERNAL_EncounterGeneratorIsInjected()
        {
            AssertInstanceOf<IEncounterGenerator>();
        }
    }
}
