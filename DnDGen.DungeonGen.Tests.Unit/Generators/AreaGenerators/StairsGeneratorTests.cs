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

namespace DnDGen.DungeonGen.Tests.Unit.Generators.AreaGenerators
{
    [TestFixture]
    public class StairsGeneratorTests
    {
        private IAreaGenerator stairsGenerator;
        private Mock<IPercentileDataSelector<StairsDataSelection>> mockStairsSelector;
        private StairsDataSelection selectedStairs;
        private Mock<Dice> mockDice;
        private Mock<IAreaGenerator> mockChamberGenerator;
        private Mock<IAreaGeneratorFactory> mockAreaGeneratorFactory;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockStairsSelector = new Mock<IPercentileDataSelector<StairsDataSelection>>();
            mockDice = new Mock<Dice>();
            mockChamberGenerator = new Mock<IAreaGenerator>();
            mockAreaGeneratorFactory = new Mock<IAreaGeneratorFactory>();
            stairsGenerator = new StairsGenerator(mockStairsSelector.Object, mockDice.Object, mockAreaGeneratorFactory.Object);
            selectedStairs = new StairsDataSelection();
            specifications = new EncounterSpecifications();

            mockAreaGeneratorFactory.Setup(f => f.Build(AreaTypeConstants.Chamber)).Returns(mockChamberGenerator.Object);
            mockStairsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Stairs)).Returns(selectedStairs);
            mockDice.Setup(d => d.Roll(1).d(100).AsTrueOrFalse(It.IsAny<int>())).Returns(true);
            mockDice.Setup(d => d.Roll(1).d(6).AsTrueOrFalse(It.IsAny<int>())).Returns(true);
        }

        private void SetUpHallContinues(int deadEndChance, bool hallContinues)
        {
            mockDice.Setup(d => d.Roll(1).d(100).AsTrueOrFalse(deadEndChance + 1)).Returns(hallContinues);
        }

        private void SetUpChute(bool chuteFound)
        {
            mockDice.Setup(d => d.Roll(1).d(6).AsTrueOrFalse(2)).Returns(!chuteFound);
        }

        private static void AssertStairs(Area stairs, params string[] descriptions)
        {
            Assert.That(stairs.Type, Is.EqualTo(AreaTypeConstants.Stairs));
            Assert.That(stairs.Descriptions, Is.EquivalentTo(descriptions));
            Assert.That(stairs.Contents.IsEmpty, Is.True);
            Assert.That(stairs.Length, Is.EqualTo(0));
            Assert.That(stairs.Width, Is.EqualTo(0));
            Assert.That(stairs.SquareFeet, Is.EqualTo(0));
        }

        private static void AssertDeadEndWithChute(Area deadEnd, string chute)
        {
            Assert.That(deadEnd.Type, Is.EqualTo(AreaTypeConstants.DeadEnd));
            Assert.That(deadEnd.Contents.IsEmpty, Is.True);
            Assert.That(deadEnd.Descriptions, Is.EqualTo([chute]));
            Assert.That(deadEnd.Length, Is.EqualTo(0));
            Assert.That(deadEnd.Width, Is.EqualTo(0));
            Assert.That(deadEnd.SquareFeet, Is.EqualTo(0));
        }

        private static void AssertDeadEnd(Area deadEnd)
        {
            Assert.That(deadEnd.Type, Is.EqualTo(AreaTypeConstants.DeadEnd));
            Assert.That(deadEnd.Contents.IsEmpty, Is.True);
            Assert.That(deadEnd.Descriptions, Is.Empty);
            Assert.That(deadEnd.Length, Is.EqualTo(0));
            Assert.That(deadEnd.Width, Is.EqualTo(0));
            Assert.That(deadEnd.SquareFeet, Is.EqualTo(0));
        }

        private static void AssertEntranceExit(Area exit, params string[] descriptions)
        {
            Assert.That(exit.Type, Is.EqualTo(AreaTypeConstants.EntranceExit));
            Assert.That(exit.Descriptions, Is.EquivalentTo(descriptions));
            Assert.That(exit.Contents.IsEmpty, Is.True);
            Assert.That(exit.Length, Is.EqualTo(0));
            Assert.That(exit.Width, Is.EqualTo(0));
            Assert.That(exit.SquareFeet, Is.EqualTo(0));
        }

        private static void AssertContinuingHall(Area hall)
        {
            Assert.That(hall.Type, Is.EqualTo(AreaTypeConstants.Hall));
            Assert.That(hall.Contents.IsEmpty, Is.True);
            Assert.That(hall.Descriptions, Is.Empty);
            Assert.That(hall.Length, Is.EqualTo(30));
            Assert.That(hall.Width, Is.EqualTo(0));
            Assert.That(hall.SquareFeet, Is.EqualTo(0));
        }

        [Test]
        public void AreaType_Default_IsStairs()
        {
            Assert.That(stairsGenerator.AreaType, Is.EqualTo(AreaTypeConstants.Stairs));
        }

        [Test]
        public void Generate_StairsDown_ReturnsStairsToTheLowerLevel()
        {
            selectedStairs.LevelChange = 600;

            var stairs = stairsGenerator.Generate(9266, specifications).Single();

            AssertStairs(stairs, "Down to level 9866");
        }

        [Test]
        public void Generate_StairsWithDeadEndChanceAndHallDoesNotContinue_ReturnsStairsAndDeadEnd()
        {
            selectedStairs.LevelChange = 600;
            selectedStairs.DeadEndChance = 42;
            SetUpHallContinues(42, false);

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertStairs(stairs[0], "Down to level 9866");
            AssertDeadEnd(stairs[1]);
        }

        [Test]
        public void Generate_StairsWithDeadEndChanceAndHallContinues_ReturnsOnlyStairs()
        {
            selectedStairs.LevelChange = 600;
            selectedStairs.DeadEndChance = 42;
            SetUpHallContinues(42, true);

            var stairs = stairsGenerator.Generate(9266, specifications).Single();

            AssertStairs(stairs, "Down to level 9866");
        }

        [Test]
        public void Generate_StairsDownToADeadEndWithAChute_ReturnsStairsAndDeadEndWithTheChute()
        {
            selectedStairs.LevelChange = 1;
            selectedStairs.DeadEndChance = 100;
            selectedStairs.ChuteLevels = 1;
            SetUpHallContinues(100, false);
            SetUpChute(true);

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertStairs(stairs[0], "Down to level 9267");
            AssertDeadEndWithChute(stairs[1], "Chute down to level 9268");
        }

        [Test]
        public void Generate_StairsUpToADeadEndWithAChute_ReturnsStairsAndDeadEndWithTheChute()
        {
            selectedStairs.LevelChange = -1;
            selectedStairs.DeadEndChance = 100;
            selectedStairs.ChuteLevels = 2;
            SetUpHallContinues(100, false);
            SetUpChute(true);

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertStairs(stairs[0], "Up to level 9265");
            AssertDeadEndWithChute(stairs[1], "Chute down to level 9267");
        }

        [Test]
        public void Generate_DeadEndWithoutAChuteRoll_ReturnsPlainDeadEnd()
        {
            selectedStairs.LevelChange = 1;
            selectedStairs.DeadEndChance = 100;
            selectedStairs.ChuteLevels = 1;
            SetUpHallContinues(100, false);
            SetUpChute(false);

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertDeadEnd(stairs[1]);
        }

        [Test]
        public void Generate_DeadEndWithNoChuteLevels_ReturnsPlainDeadEndWhateverIsRolled()
        {
            selectedStairs.LevelChange = 600;
            selectedStairs.DeadEndChance = 42;
            selectedStairs.ChuteLevels = 0;
            SetUpHallContinues(42, false);
            SetUpChute(true);

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertDeadEnd(stairs[1]);
        }

        [Test]
        public void Generate_StairsThatContinue_HaveNoChute()
        {
            selectedStairs.LevelChange = 1;
            selectedStairs.DeadEndChance = 100;
            selectedStairs.ChuteLevels = 1;
            SetUpHallContinues(100, true);
            SetUpChute(true);

            var stairs = stairsGenerator.Generate(9266, specifications).Single();

            AssertStairs(stairs, "Down to level 9267");
        }

        [Test]
        public void Generate_StairsUp_ReturnsStairsToTheHigherLevel()
        {
            selectedStairs.LevelChange = -42;

            var stairs = stairsGenerator.Generate(9266, specifications).Single();

            AssertStairs(stairs, "Up to level 9224");
        }

        [TestCase(-9266)]
        [TestCase(-9267)]
        public void Generate_StairsUpToTheSurfaceOrBeyond_ReturnsEntranceExit(int levelChange)
        {
            selectedStairs.LevelChange = levelChange;

            var stairs = stairsGenerator.Generate(9266, specifications).Single();

            AssertEntranceExit(stairs, "Up to the surface");
        }

        [Test]
        public void Generate_StairsUpToLevelOne_ReturnsStairs()
        {
            selectedStairs.LevelChange = -9265;

            var stairs = stairsGenerator.Generate(9266, specifications).Single();

            AssertStairs(stairs, "Up to level 1");
        }

        [Test]
        public void Generate_Chimney_ReturnsHallAndChimney()
        {
            selectedStairs.LevelChange = -600;
            selectedStairs.Descriptions = [DescriptionConstants.Chimney];

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertContinuingHall(stairs[0]);
            AssertStairs(stairs[1], DescriptionConstants.Chimney, "Up to level 8666");
        }

        [Test]
        public void Generate_ChimneyUpToLevelOne_ReturnsHallAndChimney()
        {
            selectedStairs.LevelChange = -9265;
            selectedStairs.Descriptions = [DescriptionConstants.Chimney];

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertContinuingHall(stairs[0]);
            AssertStairs(stairs[1], DescriptionConstants.Chimney, "Up to level 1");
        }

        [TestCase(-9266)]
        [TestCase(-9267)]
        public void Generate_ChimneyUpToTheSurfaceOrBeyond_ReturnsHallAndEntranceExit(int levelChange)
        {
            selectedStairs.LevelChange = levelChange;
            selectedStairs.Descriptions = [DescriptionConstants.Chimney];

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertContinuingHall(stairs[0]);
            AssertEntranceExit(stairs[1], DescriptionConstants.Chimney, "Up to the surface");
        }

        [Test]
        public void Generate_TrapDoor_ReturnsHallAndTrapDoor()
        {
            selectedStairs.LevelChange = 600;
            selectedStairs.Descriptions = [DescriptionConstants.TrapDoor];

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertContinuingHall(stairs[0]);
            AssertStairs(stairs[1], DescriptionConstants.TrapDoor, "Down to level 9866");
        }

        [Test]
        public void Generate_StairsWithChamber_ReturnsStairsAndChamber()
        {
            selectedStairs.LevelChange = 600;
            selectedStairs.HasChamber = true;

            var chamber = new Area { Type = AreaTypeConstants.Chamber };
            var exit = new Area { Type = AreaTypeConstants.Door };
            mockChamberGenerator.Setup(g => g.Generate(9266, specifications)).Returns([chamber, exit]);

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(3));
            AssertStairs(stairs[0], "Down to level 9866");
            Assert.That(stairs[1], Is.EqualTo(chamber));
            Assert.That(stairs[2], Is.EqualTo(exit));
        }

        [Test]
        public void Generate_StairsWithChamberAndDeadEndChance_DoesNotAddDeadEnd()
        {
            selectedStairs.LevelChange = 600;
            selectedStairs.HasChamber = true;
            selectedStairs.DeadEndChance = 100;
            SetUpHallContinues(100, false);

            var chamber = new Area { Type = AreaTypeConstants.Chamber };
            mockChamberGenerator.Setup(g => g.Generate(9266, specifications)).Returns([chamber]);

            var stairs = stairsGenerator.Generate(9266, specifications).ToArray();

            Assert.That(stairs, Has.Length.EqualTo(2));
            AssertStairs(stairs[0], "Down to level 9866");
            Assert.That(stairs[1], Is.EqualTo(chamber));
        }

        [Test]
        public void Generate_StairsWithChamberUpToTheSurface_ReturnsEntranceExit()
        {
            selectedStairs.LevelChange = -9266;
            selectedStairs.HasChamber = true;

            var stairs = stairsGenerator.Generate(9266, specifications).Single();

            AssertEntranceExit(stairs, "Up to the surface");
        }
    }
}
