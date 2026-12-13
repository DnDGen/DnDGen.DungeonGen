using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Percentiles;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.AreaGenerators
{
    [TestFixture]
    public class CaveGeneratorTests
    {
        private AreaGenerator caveGenerator;
        private Mock<IAreaPercentileSelector> mockAreaPercentileSelector;
        private Area selectedCave;
        private Mock<PoolGenerator> mockPoolGenerator;
        private Mock<IPercentileDataSelector<ContentsDataSelection>> mockLakeSelector;
        private Mock<IEncounterGenerator> mockEncounterGenerator;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockAreaPercentileSelector = new Mock<IAreaPercentileSelector>();
            mockPoolGenerator = new Mock<PoolGenerator>();
            mockLakeSelector = new Mock<IPercentileDataSelector<ContentsDataSelection>>();
            mockEncounterGenerator = new Mock<IEncounterGenerator>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();
            caveGenerator = new CaveGenerator(mockAreaPercentileSelector.Object, mockJustInTimeFactory.Object, mockLakeSelector.Object);
            selectedCave = new Area();
            specifications = new EncounterSpecifications
            {
                Environment = "environment",
                Level = 90210,
                Temperature = "temperature",
                TimeOfDay = "time of day"
            };

            mockAreaPercentileSelector.Setup(s => s.SelectFrom(TableNameConstants.Caves)).Returns(selectedCave);
            mockJustInTimeFactory.Setup(f => f.Build<PoolGenerator>()).Returns(mockPoolGenerator.Object);
            mockJustInTimeFactory.Setup(f => f.Build<IEncounterGenerator>()).Returns(mockEncounterGenerator.Object);
        }

        [Test]
        public void AreaTypeIsCave()
        {
            Assert.That(caveGenerator.AreaType, Is.EqualTo(AreaTypeConstants.Cave));
        }

        [Test]
        public void ReturnCave()
        {
            var caves = caveGenerator.Generate(9266, specifications);
            Assert.That(caves, Is.Not.Null);
            Assert.That(caves, Is.Not.Empty);
        }

        [Test]
        public void GenerateCave()
        {
            var caves = caveGenerator.Generate(9266, specifications);
            Assert.That(caves.Single(), Is.EqualTo(selectedCave));
        }

        [Test]
        public void GenerateDoubleCave()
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
        public void GenerateCaveWithPool()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Pool];

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var cave = caveGenerator.Generate(9266, specifications).Single();
            Assert.That(cave, Is.EqualTo(selectedCave));
            Assert.That(cave.Contents.Pool, Is.EqualTo(pool));
        }

        [Test]
        public void GenerateDoubleCaveWithPool()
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
        public void GenerateCaveWithNoLake()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Lake];

            mockLakeSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Lakes)).Returns(new ContentsDataSelection());

            var cave = caveGenerator.Generate(9266, specifications).Single();
            Assert.That(cave, Is.EqualTo(selectedCave));
            Assert.That(cave.Contents.Miscellaneous, Is.Empty);
        }

        [Test]
        public void GenerateCaveWithLake()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Lake];

            mockLakeSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Lakes)).Returns(new ContentsDataSelection { Contents = ["laketown"] });

            var cave = caveGenerator.Generate(9266, specifications).Single();
            Assert.That(cave, Is.EqualTo(selectedCave));
            Assert.That(cave.Contents.Miscellaneous.Single(), Is.EqualTo("laketown"));
        }

        [Test]
        public void GenerateCaveWithLakeAndEncounter()
        {
            selectedCave.Contents.Miscellaneous = [ContentsTypeConstants.Lake];

            mockLakeSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Lakes)).Returns(new ContentsDataSelection { Contents = ["laketown", "Encounter"] });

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
