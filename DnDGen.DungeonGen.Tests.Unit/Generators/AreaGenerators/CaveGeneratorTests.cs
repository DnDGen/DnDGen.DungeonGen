using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.AreaGenerators
{
    [TestFixture]
    public class CaveGeneratorTests
    {
        private IAreaGenerator caveGenerator;
        private Mock<IAreaPercentileSelector> mockAreaPercentileSelector;
        private Area selectedCave;
        private Mock<IPoolGenerator> mockPoolGenerator;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<ICollectionSelector> mockCollectionSelector;
        private Mock<IEncounterGenerator> mockEncounterGenerator;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockAreaPercentileSelector = new Mock<IAreaPercentileSelector>();
            mockPoolGenerator = new Mock<IPoolGenerator>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockCollectionSelector = new Mock<ICollectionSelector>();
            mockEncounterGenerator = new Mock<IEncounterGenerator>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();
            caveGenerator = new CaveGenerator(mockAreaPercentileSelector.Object, mockJustInTimeFactory.Object, mockPercentileSelector.Object, mockCollectionSelector.Object);
            selectedCave = new Area();
            specifications = new EncounterSpecifications
            {
                Environment = "environment",
                Level = 90210,
                Temperature = "temperature",
                TimeOfDay = "time of day"
            };

            mockAreaPercentileSelector.Setup(s => s.SelectFrom(TableNameConstants.Caves)).Returns(selectedCave);
            mockJustInTimeFactory.Setup(f => f.Build<IPoolGenerator>()).Returns(mockPoolGenerator.Object);
            mockJustInTimeFactory.Setup(f => f.Build<IEncounterGenerator>()).Returns(mockEncounterGenerator.Object);
        }

        private void SetUpLake(params string[] contents)
        {
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Lakes)).Returns("lake key");
            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.LakeContents, "lake key")).Returns(contents);
        }

        [Test]
        public void AreaType_Default_IsCave()
        {
            Assert.That(caveGenerator.AreaType, Is.EqualTo(AreaTypeConstants.Cave));
        }

        [Test]
        public void Generate_AnyEnvironment_ReturnsCaves()
        {
            var caves = caveGenerator.Generate(9266, specifications);
            Assert.That(caves, Is.Not.Null);
            Assert.That(caves, Is.Not.Empty);
        }

        [Test]
        public void Generate_SingleCavern_ReturnsTheSelectedCave()
        {
            var caves = caveGenerator.Generate(9266, specifications);
            Assert.That(caves.Single(), Is.EqualTo(selectedCave));
        }

        [Test]
        public void Generate_DoubleCavern_ReturnsBothCaves()
        {
            selectedCave.Descriptions = [DescriptionConstants.DoubleCavern];
            selectedCave.Contents.Miscellaneous = ["42", "600"];

            var caves = caveGenerator.Generate(9266, specifications);
            Assert.That(caves.Count(), Is.EqualTo(2));

            var first = caves.First();
            var last = caves.Last();

            Assert.That(first, Is.EqualTo(selectedCave));
            Assert.That(first.Descriptions, Is.Empty);
            Assert.That(first.Contents.IsEmpty, Is.True);
            Assert.That(last.Length, Is.EqualTo(42));
            Assert.That(last.Width, Is.EqualTo(600));
            Assert.That(last.Contents.IsEmpty, Is.True);
            Assert.That(last.Descriptions, Is.Empty);
            Assert.That(last.Type, Is.EqualTo(AreaTypeConstants.Cave));
        }

        [Test]
        public void Generate_CavernWithPool_ReturnsCaveWithGeneratedPool()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Pool];

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var cave = caveGenerator.Generate(9266, specifications).Single();
            Assert.That(cave, Is.EqualTo(selectedCave));
            Assert.That(cave.Contents.Pool, Is.EqualTo(pool));
        }

        [Test]
        public void Generate_DoubleCavernWithPool_ReturnsBothCavesWithPoolOnTheSecond()
        {
            selectedCave.Descriptions = [DescriptionConstants.DoubleCavern];
            selectedCave.Contents.Miscellaneous = ["42", "600", ContentsTypeConstants.Pool];

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var caves = caveGenerator.Generate(9266, specifications);
            Assert.That(caves.Count(), Is.EqualTo(2));

            var first = caves.First();
            var last = caves.Last();

            Assert.That(first, Is.EqualTo(selectedCave));
            Assert.That(first.Descriptions, Is.Empty);
            Assert.That(first.Contents.IsEmpty, Is.True);
            Assert.That(last.Length, Is.EqualTo(42));
            Assert.That(last.Width, Is.EqualTo(600));
            Assert.That(last.Contents.IsEmpty, Is.False);
            Assert.That(last.Contents.Pool, Is.EqualTo(pool));
            Assert.That(last.Contents.Miscellaneous.Single(), Is.EqualTo(ContentsTypeConstants.Pool));
            Assert.That(last.Descriptions, Is.Empty);
            Assert.That(last.Type, Is.EqualTo(AreaTypeConstants.Cave));
        }

        [Test]
        public void Generate_CavernWithEmptyLake_ReturnsCaveWithoutLakeContents()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Lake];

            SetUpLake();

            var cave = caveGenerator.Generate(9266, specifications).Single();
            Assert.That(cave, Is.EqualTo(selectedCave));
            Assert.That(cave.Contents.Miscellaneous, Is.Empty);
        }

        [Test]
        public void Generate_CavernWithLake_ReturnsCaveWithLakeContents()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Lake];

            SetUpLake("laketown");

            var cave = caveGenerator.Generate(9266, specifications).Single();
            Assert.That(cave, Is.EqualTo(selectedCave));
            Assert.That(cave.Contents.Miscellaneous.Single(), Is.EqualTo("laketown"));
        }

        [Test]
        public void Generate_CavernWithLakeAndEncounter_GeneratesAnAquaticEncounter()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Lake];

            SetUpLake("laketown", "Encounter");

            var encounter = new Encounter();
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   s.AllowAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(encounter);

            var cave = caveGenerator.Generate(9266, specifications).Single();
            Assert.That(cave, Is.EqualTo(selectedCave));
            Assert.That(cave.Contents.Miscellaneous.First(), Is.EqualTo("laketown"));
            Assert.That(cave.Contents.Miscellaneous.Last(), Is.EqualTo(ContentsTypeConstants.Encounter));
            Assert.That(cave.Contents.Miscellaneous.Count(), Is.EqualTo(2));
            Assert.That(cave.Contents.Encounters.Single(), Is.EqualTo(encounter));
        }
    }
}
