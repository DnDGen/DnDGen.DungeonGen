using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.AreaGenerators
{
    [TestFixture]
    public class CaveGeneratorTests
    {
        private IAreaGenerator caveGenerator;
        private Mock<IPercentileDataSelector<CaveDataSelection>> mockCaveSelector;
        private CaveDataSelection selectedCave;
        private Mock<Dice> mockDice;
        private Mock<IPoolGenerator> mockPoolGenerator;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<ICollectionSelector> mockCollectionSelector;
        private Mock<IEncounterGenerator> mockEncounterGenerator;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockCaveSelector = new Mock<IPercentileDataSelector<CaveDataSelection>>();
            mockDice = new Mock<Dice>();
            mockPoolGenerator = new Mock<IPoolGenerator>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockCollectionSelector = new Mock<ICollectionSelector>();
            mockEncounterGenerator = new Mock<IEncounterGenerator>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();
            caveGenerator = new CaveGenerator(mockCaveSelector.Object, mockDice.Object, mockJustInTimeFactory.Object, mockPercentileSelector.Object, mockCollectionSelector.Object);
            selectedCave = new CaveDataSelection();
            specifications = new EncounterSpecifications
            {
                Environment = "environment",
                Level = 90210,
                Temperature = "temperature",
                TimeOfDay = "time of day"
            };

            mockCaveSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Caves)).Returns(selectedCave);
            mockJustInTimeFactory.Setup(f => f.Build<IPoolGenerator>()).Returns(mockPoolGenerator.Object);
            mockJustInTimeFactory.Setup(f => f.Build<IEncounterGenerator>()).Returns(mockEncounterGenerator.Object);
            mockDice.SetUpRoll("0", 0);
        }

        private void SetUpLake(params string[] contents)
        {
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Lakes)).Returns("lake key");
            mockCollectionSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.LakeContents, "lake key")).Returns(contents);
        }

        private void SetUpDoubleCavern()
        {
            selectedCave.Length = "length roll";
            selectedCave.Width = "width roll";
            selectedCave.HasSecondCavern = true;
            selectedCave.SecondCavernLength = "second length roll";
            selectedCave.SecondCavernWidth = "second width roll";
            mockDice.SetUpRoll("length roll", 20);
            mockDice.SetUpRoll("width roll", 30);
            mockDice.SetUpRoll("second length roll", 42);
            mockDice.SetUpRoll("second width roll", 600);
        }

        [Test]
        public void AreaType_Default_IsCave()
        {
            Assert.That(caveGenerator.AreaType, Is.EqualTo(AreaTypeConstants.Cave));
        }

        [Test]
        public void Generate_SingleCavern_ReturnsACaveWithRolledDimensions()
        {
            selectedCave.Length = "length roll";
            selectedCave.Width = "width roll";
            mockDice.SetUpRoll("length roll", 600);
            mockDice.SetUpRoll("width roll", 42);

            var cave = caveGenerator.Generate(9266, specifications).Single();

            Assert.That(cave.Type, Is.EqualTo(AreaTypeConstants.Cave));
            Assert.That(cave.Length, Is.EqualTo(600));
            Assert.That(cave.Width, Is.EqualTo(42));
            Assert.That(cave.Descriptions, Is.Empty);
            Assert.That(cave.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void Generate_SingleCavernWithContents_ReturnsTheContents()
        {
            selectedCave.Contents = ["stuff", "more stuff"];

            var cave = caveGenerator.Generate(9266, specifications).Single();

            Assert.That(cave.Contents.Miscellaneous, Is.EqualTo(["stuff", "more stuff"]));
        }

        [Test]
        public void Generate_DoubleCavern_ReturnsBothCavesWithTheirOwnDimensions()
        {
            SetUpDoubleCavern();

            var caves = caveGenerator.Generate(9266, specifications).ToList();

            Assert.That(caves, Has.Count.EqualTo(2));
            Assert.That(caves[0].Type, Is.EqualTo(AreaTypeConstants.Cave));
            Assert.That(caves[0].Length, Is.EqualTo(20));
            Assert.That(caves[0].Width, Is.EqualTo(30));
            Assert.That(caves[0].Descriptions, Is.Empty);
            Assert.That(caves[0].Contents.IsEmpty, Is.True);
            Assert.That(caves[1].Type, Is.EqualTo(AreaTypeConstants.Cave));
            Assert.That(caves[1].Length, Is.EqualTo(42));
            Assert.That(caves[1].Width, Is.EqualTo(600));
            Assert.That(caves[1].Descriptions, Is.Empty);
            Assert.That(caves[1].Contents.IsEmpty, Is.True);
        }

        [Test]
        public void Generate_DoubleCavernWithContentsForEach_GivesEachCaveItsOwnContents()
        {
            SetUpDoubleCavern();
            selectedCave.Contents = ["first stuff"];
            selectedCave.SecondCavernContents = ["second stuff", "more second stuff"];

            var caves = caveGenerator.Generate(9266, specifications).ToList();

            Assert.That(caves[0].Contents.Miscellaneous, Is.EqualTo(["first stuff"]));
            Assert.That(caves[1].Contents.Miscellaneous, Is.EqualTo(["second stuff", "more second stuff"]));
        }

        [Test]
        public void Generate_SecondCavernFieldsWithoutASecondCavern_ReturnsOnlyTheFirstCave()
        {
            SetUpDoubleCavern();
            selectedCave.HasSecondCavern = false;

            var caves = caveGenerator.Generate(9266, specifications).ToList();

            Assert.That(caves, Has.Count.EqualTo(1));
            Assert.That(caves[0].Length, Is.EqualTo(20));
            Assert.That(caves[0].Width, Is.EqualTo(30));
        }

        [Test]
        public void Generate_CavernWithPool_ReturnsCaveWithGeneratedPool()
        {
            selectedCave.Contents = [ContentsTypeConstants.Pool];

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var cave = caveGenerator.Generate(9266, specifications).Single();

            Assert.That(cave.Contents.Pool, Is.EqualTo(pool));
            Assert.That(cave.Contents.Miscellaneous, Is.EqualTo([ContentsTypeConstants.Pool]));
        }

        [Test]
        public void Generate_DoubleCavernWithPoolInTheSecond_ReturnsBothCavesWithPoolOnTheSecond()
        {
            SetUpDoubleCavern();
            selectedCave.SecondCavernContents = [ContentsTypeConstants.Pool];

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var caves = caveGenerator.Generate(9266, specifications).ToList();

            Assert.That(caves, Has.Count.EqualTo(2));
            Assert.That(caves[0].Contents.IsEmpty, Is.True);
            Assert.That(caves[0].Contents.Pool, Is.Null);
            Assert.That(caves[1].Contents.Pool, Is.EqualTo(pool));
            Assert.That(caves[1].Contents.Miscellaneous, Is.EqualTo([ContentsTypeConstants.Pool]));
        }

        [Test]
        public void Generate_DoubleCavernWithPoolInTheFirst_ReturnsPoolOnTheFirstOnly()
        {
            SetUpDoubleCavern();
            selectedCave.Contents = [ContentsTypeConstants.Pool];

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var caves = caveGenerator.Generate(9266, specifications).ToList();

            Assert.That(caves[0].Contents.Pool, Is.EqualTo(pool));
            Assert.That(caves[1].Contents.Pool, Is.Null);
            Assert.That(caves[1].Contents.IsEmpty, Is.True);
        }

        [Test]
        public void Generate_CavernWithEmptyLake_ReturnsCaveWithoutLakeContents()
        {
            selectedCave.Contents = [ContentsTypeConstants.Lake];
            SetUpLake();

            var cave = caveGenerator.Generate(9266, specifications).Single();

            Assert.That(cave.Contents.Miscellaneous, Is.Empty);
        }

        [Test]
        public void Generate_CavernWithLake_ReturnsCaveWithLakeContents()
        {
            selectedCave.Contents = [ContentsTypeConstants.Lake];
            SetUpLake("laketown");

            var cave = caveGenerator.Generate(9266, specifications).Single();

            Assert.That(cave.Contents.Miscellaneous, Is.EqualTo(["laketown"]));
        }

        [Test]
        public void Generate_DoubleCavernWithLakeInTheSecond_ReturnsTheLakeContentsOnTheSecond()
        {
            SetUpDoubleCavern();
            selectedCave.SecondCavernContents = [ContentsTypeConstants.Lake];
            SetUpLake("laketown");

            var caves = caveGenerator.Generate(9266, specifications).ToList();

            Assert.That(caves[0].Contents.IsEmpty, Is.True);
            Assert.That(caves[1].Contents.Miscellaneous, Is.EqualTo(["laketown"]));
        }

        [Test]
        public void Generate_CavernWithLakeAndEncounter_GeneratesAnAquaticEncounter()
        {
            selectedCave.Contents = [ContentsTypeConstants.Lake];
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

            Assert.That(cave.Contents.Miscellaneous, Is.EqualTo(["laketown", ContentsTypeConstants.Encounter]));
            Assert.That(cave.Contents.Encounters, Is.EqualTo([encounter]));
        }
    }
}
