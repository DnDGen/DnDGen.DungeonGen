using DnDGen.DungeonGen.Generators.ExitGenerators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.ExitGenerators
{
    [TestFixture]
    public class ChamberExitGeneratorTests
    {
        private IExitGenerator exitGenerator;
        private Mock<IPercentileDataSelector<ExitDataSelection>> mockExitSelector;
        private Mock<IAreaGenerator> mockHallGenerator;
        private Mock<IAreaGenerator> mockDoorGenerator;
        private ExitDataSelection selectedExit;
        private Mock<Dice> mockDice;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<IAreaGeneratorFactory> mockAreaGeneratorFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockExitSelector = new Mock<IPercentileDataSelector<ExitDataSelection>>();
            mockHallGenerator = new Mock<IAreaGenerator>();
            mockDoorGenerator = new Mock<IAreaGenerator>();
            mockDice = new Mock<Dice>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockAreaGeneratorFactory = new Mock<IAreaGeneratorFactory>();
            exitGenerator = new ChamberExitGenerator(mockExitSelector.Object, mockAreaGeneratorFactory.Object, mockPercentileSelector.Object, mockDice.Object);

            specifications = new EncounterSpecifications();

            selectedExit = new ExitDataSelection
            {
                Type = AreaTypeConstants.Hall,
                AreaSizeThreshold = 42 * 600,
                Quantity = "quantity roll",
            };

            mockExitSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.ChamberExits)).Returns(selectedExit);
            mockAreaGeneratorFactory.Setup(f => f.Build(AreaTypeConstants.Hall)).Returns(mockHallGenerator.Object);
            mockAreaGeneratorFactory.Setup(f => f.Build(AreaTypeConstants.Door)).Returns(mockDoorGenerator.Object);
            mockHallGenerator.Setup(g => g.Generate(9266, specifications)).Returns(() => [new Area { Type = AreaTypeConstants.Hall }]);
            mockDoorGenerator.Setup(g => g.Generate(9266, specifications)).Returns(() => [new Area { Type = AreaTypeConstants.Door }]);
            mockDice.SetUpRoll("quantity roll", 1);
        }

        private static void SetUpExits(Mock<IAreaGenerator> mockGenerator, params Area[] exits)
        {
            var sequence = mockGenerator.SetupSequence(g => g.Generate(9266, It.IsAny<EncounterSpecifications>()));

            foreach (var exit in exits)
                sequence.Returns([exit]);
        }

        private void SetUpLocation(string location)
        {
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.ExitLocation)).Returns(location);
        }

        private void SetUpDirection(string direction)
        {
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.ExitDirection)).Returns(direction);
        }

        [Test]
        public void Generate_ExitTypeDoor_ReturnsTheDoorFromTheDoorGenerator()
        {
            selectedExit.Type = AreaTypeConstants.Door;
            var door = new Area { Type = AreaTypeConstants.Door };
            SetUpExits(mockDoorGenerator, door);

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Single(), Is.EqualTo(door));
        }

        [Test]
        public void Generate_ExitTypeHall_ReturnsTheHallFromTheHallGenerator()
        {
            selectedExit.Type = AreaTypeConstants.Hall;
            var hall = new Area { Type = AreaTypeConstants.Hall };
            SetUpExits(mockHallGenerator, hall);

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Single(), Is.EqualTo(hall));
        }

        [Test]
        public void Generate_ManyExits_ReturnsEachExit()
        {
            selectedExit.Type = AreaTypeConstants.Door;
            mockDice.SetUpRoll("quantity roll", 2);
            var door = new Area { Type = AreaTypeConstants.Door };
            var otherDoor = new Area { Type = AreaTypeConstants.Door };
            SetUpExits(mockDoorGenerator, door, otherDoor);

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits, Is.EqualTo([door, otherDoor]));
        }

        [Test]
        public void Generate_QuantityOfZero_ReturnsNoExits()
        {
            mockDice.SetUpRoll("quantity roll", 0);

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits, Is.Empty);
        }

        [TestCase(0, 1)]
        [TestCase(1, 2)]
        [TestCase(2, 3)]
        [TestCase(3, 4)]
        public void Generate_AreaBiggerThanThreshold_AddsExtraExit(int rolledExits, int totalExits)
        {
            selectedExit.AreaSizeThreshold = 42 * 600 - 1;
            mockDice.SetUpRoll("quantity roll", rolledExits);

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Count(), Is.EqualTo(totalExits));
        }

        [TestCase(0, 0)]
        [TestCase(1, 1)]
        [TestCase(3, 3)]
        public void Generate_AreaEqualToThreshold_DoesNotAddExtraExit(int rolledExits, int totalExits)
        {
            selectedExit.AreaSizeThreshold = 42 * 600;
            mockDice.SetUpRoll("quantity roll", rolledExits);

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Count(), Is.EqualTo(totalExits));
        }

        [Test]
        public void Generate_AreaSmallerThanThreshold_DoesNotAddExtraExit()
        {
            selectedExit.AreaSizeThreshold = 42 * 600 + 1;

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Count(), Is.EqualTo(1));
        }

        [Test]
        public void Generate_ThresholdOfZero_DoesNotAddExtraExit()
        {
            selectedExit.AreaSizeThreshold = 0;

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Count(), Is.EqualTo(1));
        }

        [Test]
        public void Generate_CalledTwice_RollsTheQuantityAgain()
        {
            mockDice.SetUpRollSequence("quantity roll", 1, 3);

            var first = exitGenerator.Generate(9266, specifications, 42, 600);
            var second = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(first.Count(), Is.EqualTo(1));
            Assert.That(second.Count(), Is.EqualTo(3));
        }

        [Test]
        public void Generate_Hall_AddsLocationAndDirection()
        {
            selectedExit.Type = AreaTypeConstants.Hall;
            var hall = new Area { Type = AreaTypeConstants.Hall };
            SetUpExits(mockHallGenerator, hall);
            SetUpLocation("on the ceiling");
            SetUpDirection("to the right");

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Single(), Is.EqualTo(hall));
            Assert.That(hall.Descriptions, Is.EquivalentTo(["on the ceiling", "to the right"]));
        }

        [Test]
        public void Generate_Hall_KeepsExistingDescriptions()
        {
            selectedExit.Type = AreaTypeConstants.Hall;
            var hall = new Area { Type = AreaTypeConstants.Hall, Descriptions = ["dark", "dank"] };
            SetUpExits(mockHallGenerator, hall);
            SetUpLocation("on the ceiling");
            SetUpDirection("to the right");

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Single(), Is.EqualTo(hall));
            Assert.That(hall.Descriptions, Is.EquivalentTo(["on the ceiling", "to the right", "dark", "dank"]));
        }

        [Test]
        public void Generate_ManyDoors_AddsEachDoorItsOwnLocation()
        {
            selectedExit.Type = AreaTypeConstants.Door;
            mockDice.SetUpRoll("quantity roll", 2);
            var door = new Area { Type = AreaTypeConstants.Door };
            var otherDoor = new Area { Type = AreaTypeConstants.Door };
            SetUpExits(mockDoorGenerator, door, otherDoor);
            mockPercentileSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.ExitLocation)).Returns("on the ceiling").Returns("behind you");
            SetUpDirection("to the right");

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits, Is.EqualTo([door, otherDoor]));
            Assert.That(door.Descriptions, Is.EqualTo(["on the ceiling"]));
            Assert.That(otherDoor.Descriptions, Is.EqualTo(["behind you"]));
        }

        [Test]
        public void Generate_Door_KeepsExistingDescriptions()
        {
            selectedExit.Type = AreaTypeConstants.Door;
            var door = new Area { Type = AreaTypeConstants.Door, Descriptions = ["sliding", "like Star Trek"] };
            SetUpExits(mockDoorGenerator, door);
            SetUpLocation("on the ceiling");

            var exits = exitGenerator.Generate(9266, specifications, 42, 600);

            Assert.That(exits.Single(), Is.EqualTo(door));
            Assert.That(door.Descriptions, Is.EquivalentTo(["on the ceiling", "sliding", "like Star Trek"]));
        }
    }
}
