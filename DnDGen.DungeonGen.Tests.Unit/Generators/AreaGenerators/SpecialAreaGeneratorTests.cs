using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Selectors.Percentiles;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.AreaGenerators
{
    [TestFixture]
    public class SpecialAreaGeneratorTests
    {
        private IAreaGenerator specialAreaGenerator;
        private Mock<IPercentileDataSelector<SpecialAreaSizeDataSelection>> mockSizeSelector;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<IPoolGenerator> mockPoolGenerator;
        private Mock<IAreaGenerator> mockCaveGenerator;
        private Mock<IAreaGeneratorFactory> mockAreaGeneratorFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockSizeSelector = new Mock<IPercentileDataSelector<SpecialAreaSizeDataSelection>>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockPoolGenerator = new Mock<IPoolGenerator>();
            mockCaveGenerator = new Mock<IAreaGenerator>();
            mockAreaGeneratorFactory = new Mock<IAreaGeneratorFactory>();
            specialAreaGenerator = new SpecialAreaGenerator(
                mockSizeSelector.Object,
                mockPercentileSelector.Object,
                mockPoolGenerator.Object,
                mockAreaGeneratorFactory.Object);

            specifications = new EncounterSpecifications();
            mockAreaGeneratorFactory.Setup(f => f.Build(AreaTypeConstants.Cave)).Returns(mockCaveGenerator.Object);
        }

        private void SetUpShape(string shape)
        {
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.SpecialAreaShapes)).Returns(shape);
        }

        private void SetUpSize(int size)
        {
            var selection = new SpecialAreaSizeDataSelection { Size = size };
            mockSizeSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.SpecialAreaSizes)).Returns(selection);
        }

        private void SetUpSizes(params (int Size, bool RollAgain)[] sizes)
        {
            var sequence = mockSizeSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.SpecialAreaSizes));

            foreach (var size in sizes)
            {
                var selection = new SpecialAreaSizeDataSelection { Size = size.Size, RollAgain = size.RollAgain };
                sequence.Returns(selection);
            }
        }

        [Test]
        public void AreaType_Default_IsSpecial()
        {
            Assert.That(specialAreaGenerator.AreaType, Is.EqualTo(AreaTypeConstants.Special));
        }

        [Test]
        public void Generate_SpecialShape_ReturnsAreaOfThatShapeAndSize()
        {
            SetUpShape("dodecahedron");
            SetUpSize(90210);

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Descriptions, Is.EqualTo(["dodecahedron"]));
            Assert.That(area.Length, Is.EqualTo(90210));
            Assert.That(area.Width, Is.EqualTo(1));
        }

        [Test]
        public void Generate_SpecialShape_SquareFeetIsTheSize()
        {
            SetUpShape("dodecahedron");
            SetUpSize(90210);

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.SquareFeet, Is.EqualTo(90210));
        }

        [Test]
        public void Generate_RollAgainRowsAndSizes_SquareFeetIsTheSumOfEverySelectedSize()
        {
            SetUpShape("dodecahedron");
            SetUpSizes((500, true), (900, true), (1300, false));

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.SquareFeet, Is.EqualTo(500 + 900 + 1300));
        }

        [Test]
        public void Generate_CircularShape_SquareFeetIsTheSize()
        {
            SetUpShape(DescriptionConstants.Circular);
            SetUpSize(42);

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.SquareFeet, Is.EqualTo(42));
        }

        [Test]
        public void Generate_RollAgainOnce_AddsTheBaseAndTheNextSize()
        {
            SetUpShape("dodecahedron");
            SetUpSizes((2000, true), (900, false));

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Length, Is.EqualTo(2900));
            Assert.That(area.Width, Is.EqualTo(1));
        }

        [Test]
        public void Generate_RollAgainTwice_AddsTheBaseEachTime()
        {
            SetUpShape("dodecahedron");
            SetUpSizes((2000, true), (2000, true), (900, false));

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Length, Is.EqualTo(2000 + 2000 + 900));
        }

        [Test]
        public void Generate_RollAgainManyTimes_AddsTheBaseEachTime()
        {
            SetUpShape("dodecahedron");
            SetUpSizes((2000, true), (2000, true), (2000, true), (2000, true), (500, false));

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Length, Is.EqualTo(2000 * 4 + 500));
        }

        [Test]
        public void Generate_RollAgainRowWithAnotherBase_AddsThatBaseEachTime()
        {
            SetUpShape("dodecahedron");
            SetUpSizes((42, true), (42, true), (10, false));

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Length, Is.EqualTo(42 + 42 + 10));
        }

        [Test]
        public void Generate_RollAgainRowsAndSizes_AddsEverySelectedSize()
        {
            SetUpShape("dodecahedron");
            SetUpSizes((500, true), (900, true), (1300, false));

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Length, Is.EqualTo(500 + 900 + 1300));
        }

        [Test]
        public void Generate_CircularShape_GeneratesAPool()
        {
            SetUpShape(DescriptionConstants.Circular);
            SetUpSize(90210);

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Descriptions, Is.EqualTo([DescriptionConstants.Circular]));
            Assert.That(area.Length, Is.EqualTo(90210));
            Assert.That(area.Width, Is.EqualTo(1));
            Assert.That(area.Contents.Pool, Is.EqualTo(pool));
        }

        [Test]
        public void Generate_NonCircularShape_GeneratesNoPool()
        {
            SetUpShape("dodecahedron");
            SetUpSize(90210);

            var pool = new Pool();
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(pool);

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Descriptions, Is.EqualTo(["dodecahedron"]));
            Assert.That(area.Length, Is.EqualTo(90210));
            Assert.That(area.Width, Is.EqualTo(1));
            Assert.That(area.Contents.Pool, Is.Null);
        }

        [Test]
        public void Generate_CircularShapeWithNoPool_ReturnsAreaWithoutAPool()
        {
            SetUpShape(DescriptionConstants.Circular);
            SetUpSize(90210);

            Pool noPool = null;
            mockPoolGenerator.Setup(g => g.Generate(specifications)).Returns(noPool);

            var area = specialAreaGenerator.Generate(9266, specifications).Single();

            Assert.That(area.Descriptions, Is.EqualTo([DescriptionConstants.Circular]));
            Assert.That(area.Length, Is.EqualTo(90210));
            Assert.That(area.Width, Is.EqualTo(1));
            Assert.That(area.Contents.Pool, Is.Null);
        }

        [Test]
        public void Generate_CaveShape_ReturnsTheCaves()
        {
            SetUpShape(AreaTypeConstants.Cave);

            var cave = new Area();
            var otherCave = new Area();
            mockCaveGenerator.Setup(g => g.Generate(9266, specifications)).Returns([cave, otherCave]);

            var areas = specialAreaGenerator.Generate(9266, specifications);

            Assert.That(areas, Is.EqualTo([cave, otherCave]));
            mockSizeSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.SpecialAreaSizes), Times.Never);
        }
    }
}
