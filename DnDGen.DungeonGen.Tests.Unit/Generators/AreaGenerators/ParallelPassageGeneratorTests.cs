using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Generators;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.AreaGenerators
{
    [TestFixture]
    public class ParallelPassageGeneratorTests
    {
        private IAreaGenerator parallelPassageGenerator;
        private Mock<IAreaGenerator> mockHallGenerator;
        private Mock<IAreaGeneratorFactory> mockAreaGeneratorFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockHallGenerator = new Mock<IAreaGenerator>();
            mockAreaGeneratorFactory = new Mock<IAreaGeneratorFactory>();
            parallelPassageGenerator = new ParallelPassageGenerator(mockAreaGeneratorFactory.Object);

            specifications = new EncounterSpecifications();
            mockAreaGeneratorFactory.Setup(f => f.Build(AreaTypeConstants.Hall)).Returns(mockHallGenerator.Object);
        }

        [Test]
        public void AreaTypeIsHall()
        {
            Assert.That(parallelPassageGenerator.AreaType, Is.EqualTo(AreaTypeConstants.Hall));
        }

        [Test]
        public void GeneratorReturnsLeftAndRightHalls()
        {
            var leftHall = new Area();
            var rightHall = new Area();
            mockHallGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns(new[] { leftHall }).Returns(new[] { rightHall });

            var passages = parallelPassageGenerator.Generate(9266, specifications);
            Assert.That(passages.Count(), Is.EqualTo(2));

            var first = passages.First();
            var last = passages.Last();

            Assert.That(first, Is.EqualTo(leftHall));
            Assert.That(first.Descriptions.Single(), Is.EqualTo(SidePassageConstants.Left90Degrees));
            Assert.That(last, Is.EqualTo(rightHall));
            Assert.That(last.Descriptions.Single(), Is.EqualTo(SidePassageConstants.Right90Degrees));
        }

        [Test]
        public void UseLeftHallWidthIfGreater()
        {
            var leftHall = new Area();
            leftHall.Width = 600;

            var rightHall = new Area();
            rightHall.Width = 42;

            mockHallGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns(new[] { leftHall }).Returns(new[] { rightHall });

            var passages = parallelPassageGenerator.Generate(9266, specifications);
            Assert.That(passages.Count(), Is.EqualTo(2));

            var first = passages.First();
            var last = passages.Last();

            Assert.That(first, Is.EqualTo(leftHall));
            Assert.That(first.Width, Is.EqualTo(600));
            Assert.That(last, Is.EqualTo(rightHall));
            Assert.That(last.Width, Is.EqualTo(600));
        }

        [Test]
        public void SquareFeetUseTheSharedWidth()
        {
            var leftHall = new Area { Length = 30, Width = 10, SquareFeet = 300 };
            var rightHall = new Area { Length = 60, Width = 20, SquareFeet = 1200 };

            mockHallGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns(new[] { leftHall }).Returns(new[] { rightHall });

            var passages = parallelPassageGenerator.Generate(9266, specifications);
            Assert.That(passages.Count(), Is.EqualTo(2));
            Assert.That(leftHall.SquareFeet, Is.EqualTo(30 * 20));
            Assert.That(rightHall.SquareFeet, Is.EqualTo(60 * 20));
        }

        [Test]
        public void UseRightHallWidthIfGreater()
        {
            var leftHall = new Area();
            leftHall.Width = 42;

            var rightHall = new Area();
            rightHall.Width = 600;

            mockHallGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns(new[] { leftHall }).Returns(new[] { rightHall });

            var passages = parallelPassageGenerator.Generate(9266, specifications);
            Assert.That(passages.Count(), Is.EqualTo(2));

            var first = passages.First();
            var last = passages.Last();

            Assert.That(first, Is.EqualTo(leftHall));
            Assert.That(first.Width, Is.EqualTo(600));
            Assert.That(last, Is.EqualTo(rightHall));
            Assert.That(last.Width, Is.EqualTo(600));
        }
    }
}
