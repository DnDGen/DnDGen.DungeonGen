using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.ContentGenerators;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.TreasureGen;
using DnDGen.TreasureGen.Generators;
using Moq;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.ContentGenerators
{
    [TestFixture]
    public class DomainPoolGeneratorTests
    {
        private PoolGenerator poolGenerator;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<IEncounterGenerator> mockEncounterGenerator;
        private Mock<ITreasureGenerator> mockTreasureGenerator;
        private Mock<IPercentileDataSelector<ContentsDataSelection>> mockPoolSelector;
        private ContentsDataSelection selectedPool;
        private Encounter encounter;
        private Treasure treasure;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockPoolSelector = new Mock<IPercentileDataSelector<ContentsDataSelection>>();
            mockEncounterGenerator = new Mock<IEncounterGenerator>();
            mockTreasureGenerator = new Mock<ITreasureGenerator>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();
            poolGenerator = new DomainPoolGenerator(mockPercentileSelector.Object, mockPoolSelector.Object, mockJustInTimeFactory.Object);

            specifications = new EncounterSpecifications();
            selectedPool = new ContentsDataSelection();
            encounter = new Encounter();
            treasure = new Treasure();

            specifications.Environment = "environment";
            specifications.Level = 9266;
            specifications.Temperature = "temperature";
            specifications.TimeOfDay = "time of day";

            mockJustInTimeFactory.Setup(f => f.Build<IEncounterGenerator>()).Returns(mockEncounterGenerator.Object);
            mockJustInTimeFactory.Setup(f => f.Build<ITreasureGenerator>()).Returns(mockTreasureGenerator.Object);
            mockPoolSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Pools)).Returns(() => selectedPool);
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   s.AllowAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(encounter);
            mockTreasureGenerator.Setup(g => g.GenerateAtLevel(specifications.Level)).Returns(treasure);
        }

        [Test]
        public void GenerateNoPool()
        {
            var pool = poolGenerator.Generate(specifications);
            Assert.That(pool, Is.Null);
        }

        [Test]
        public void GeneratePool()
        {
            selectedPool.Contents = ["swimming pool"];

            var pool = poolGenerator.Generate(specifications);
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool.Encounter, Is.Null);
            Assert.That(pool.MagicPower, Is.Empty);
            Assert.That(pool.Treasure, Is.Null);
        }

        [Test]
        public void GeneratePoolWithEncounter()
        {
            selectedPool.Contents = [ContentsTypeConstants.Encounter];

            var pool = poolGenerator.Generate(specifications);
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool.Encounter, Is.EqualTo(encounter));
            Assert.That(pool.MagicPower, Is.Empty);
            Assert.That(pool.Treasure, Is.Null);
        }

        [Test]
        public void GeneratePoolWithTreasureAndEncounter()
        {
            selectedPool.Contents = [ContentsTypeConstants.Encounter, ContentsTypeConstants.Treasure];
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureContainers)).Returns("fannypack");

            var pool = poolGenerator.Generate(specifications);
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool.Encounter, Is.EqualTo(encounter));
            Assert.That(pool.MagicPower, Is.Empty);
            Assert.That(pool.Treasure.Treasure, Is.EqualTo(treasure));
            Assert.That(pool.Treasure.Container, Is.EqualTo("fannypack"));
        }

        [Test]
        public void GenerateMagicPool()
        {
            selectedPool.Contents = [ContentsConstants.MagicPool];

            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.MagicPoolPowers)).Returns("grant wishes");

            var pool = poolGenerator.Generate(specifications);
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool.Encounter, Is.Null);
            Assert.That(pool.MagicPower, Is.EqualTo("grant wishes"));
            Assert.That(pool.Treasure, Is.Null);
        }

        [Test]
        public void GenerateMagicPoolWithAlignment()
        {
            selectedPool.Contents = [ContentsConstants.MagicPool];

            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.MagicPoolPowers)).Returns(ContentsConstants.LikesAlignment);
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.MagicPoolAlignments)).Returns("buttheady");

            var pool = poolGenerator.Generate(specifications);
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool.Encounter, Is.Null);
            Assert.That(pool.MagicPower, Is.EqualTo("Talking pool (grants wish to buttheady characters, deals 1d20 points of damage to anyone else who speaks to it)"));
            Assert.That(pool.Treasure, Is.Null);
        }

        [Test]
        public void GenerateMagicTeleportingPool()
        {
            selectedPool.Contents = [ContentsConstants.MagicPool];

            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.MagicPoolPowers)).Returns(ContentsConstants.TeleportationPool);
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.MagicPoolTeleportationDestinations)).Returns("to your mom's house");

            var pool = poolGenerator.Generate(specifications);
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool.Encounter, Is.Null);
            Assert.That(pool.MagicPower, Is.EqualTo("Wading into the pool teleports the character to your mom's house"));
            Assert.That(pool.Treasure, Is.Null);
        }
    }
}
