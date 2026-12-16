using DnDGen.DungeonGen.Generators.AreaGenerators;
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
    public class DoorGeneratorTests
    {
        private IAreaGenerator doorGenerator;
        private Mock<IPercentileDataSelector<DoorDataSelection>> mockDoorSelector;
        private DoorDataSelection selectedDoor;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockDoorSelector = new Mock<IPercentileDataSelector<DoorDataSelection>>();
            doorGenerator = new DoorGenerator(mockDoorSelector.Object);

            selectedDoor = new DoorDataSelection { Descriptions = ["complicated", DescriptionConstants.Wooden] };
            specifications = new EncounterSpecifications();

            mockDoorSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.DoorTypes)).Returns(selectedDoor);
        }

        private void SetUpDoors(params DoorDataSelection[] doors)
        {
            var sequence = mockDoorSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.DoorTypes));

            foreach (var door in doors)
                sequence.Returns(door);
        }

        private static DoorDataSelection BuildSpecialDoor(string description, int dcBonus) => new()
        {
            IsSpecial = true,
            Descriptions = [description],
            DcBonus = dcBonus,
        };

        private static DoorDataSelection BuildReinforcedDoor(int woodenDc, int nonWoodenDc) => new()
        {
            IsSpecial = true,
            Descriptions = [DescriptionConstants.MagicallyReinforced],
            WoodenMagicReinforcementDc = woodenDc,
            NonWoodenMagicReinforcementDc = nonWoodenDc,
        };

        private void MakeSelectedDoorNonWooden()
        {
            selectedDoor.Descriptions = ["complicated"];
        }

        private static void AssertDoor(Area door, string[] descriptions)
        {
            Assert.That(door.Type, Is.EqualTo(AreaTypeConstants.Door));
            Assert.That(door.Descriptions, Is.EquivalentTo(descriptions));
            Assert.That(door.Length, Is.EqualTo(0));
            Assert.That(door.Width, Is.EqualTo(0));
            Assert.That(door.SquareFeet, Is.EqualTo(0));
        }

        [Test]
        public void AreaType_Default_IsDoor()
        {
            Assert.That(doorGenerator.AreaType, Is.EqualTo(AreaTypeConstants.Door));
        }

        [Test]
        public void Generate_Door_ReturnsASingleDoor()
        {
            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["complicated", DescriptionConstants.Wooden]);
            Assert.That(door.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void Generate_DoorWithTrap_ReturnsDoorWithTrap()
        {
            selectedDoor.HasTrap = true;

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["complicated", DescriptionConstants.Wooden]);
            Assert.That(door.Contents.Miscellaneous, Is.EqualTo([ContentsTypeConstants.Trap]));
        }

        [Test]
        public void Generate_StuckDoor_AddsTheStuckDescription()
        {
            selectedDoor.StuckDC = 600;

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["complicated", DescriptionConstants.Wooden, "Stuck (Break DC 600)"]);
        }

        [Test]
        public void Generate_LockedDoor_AddsTheLockedDescription()
        {
            selectedDoor.LockedDC = 600;

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["complicated", DescriptionConstants.Wooden, "Locked (Break DC 600)"]);
        }

        [Test]
        public void Generate_StuckAndLockedDoor_AddsBothDescriptions()
        {
            selectedDoor.StuckDC = 600;
            selectedDoor.LockedDC = 42;

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["complicated", DescriptionConstants.Wooden, "Stuck (Break DC 600)", "Locked (Break DC 42)"]);
        }

        [Test]
        public void Generate_SpecialDoorOnDoorWithoutDcs_AddsOnlyTheSpecialDescription()
        {
            var specialDoor = BuildSpecialDoor("a very special door", 600);
            SetUpDoors(specialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "complicated", DescriptionConstants.Wooden]);
        }

        [Test]
        public void Generate_SpecialDoorOnStuckDoor_AddsTheBonusToTheStuckDc()
        {
            selectedDoor.StuckDC = 90210;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            SetUpDoors(specialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 90252)"]);
        }

        [Test]
        public void Generate_SpecialDoorOnLockedDoor_AddsTheBonusToTheLockedDc()
        {
            selectedDoor.LockedDC = 600;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            SetUpDoors(specialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "complicated", DescriptionConstants.Wooden, "Locked (Break DC 642)"]);
        }

        [Test]
        public void Generate_SpecialDoorOnStuckAndLockedDoor_AddsTheBonusToBothDcs()
        {
            selectedDoor.StuckDC = 90210;
            selectedDoor.LockedDC = 600;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            SetUpDoors(specialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 90252)", "Locked (Break DC 642)"]);
        }

        [Test]
        public void Generate_SpecialDoorOnNonWoodenDoor_AddsTheBonusRegardlessOfMaterial()
        {
            MakeSelectedDoorNonWooden();
            selectedDoor.StuckDC = 90210;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            SetUpDoors(specialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "complicated", "Stuck (Break DC 90252)"]);
        }

        [Test]
        public void Generate_SpecialDoorThenAnotherSpecialDoor_StacksBothSpecialDoors()
        {
            selectedDoor.StuckDC = 600;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            var otherSpecialDoor = BuildSpecialDoor("a not-so-special door", 1337);
            SetUpDoors(specialDoor, otherSpecialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "a not-so-special door", "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 1979)"]);
        }

        [Test]
        public void Generate_ManySpecialDoors_StacksEverySpecialDoor()
        {
            selectedDoor.StuckDC = 600;
            selectedDoor.LockedDC = 90210;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            var otherSpecialDoor = BuildSpecialDoor("a not-so-special door", 1337);
            var thirdSpecialDoor = BuildSpecialDoor("a mundane door", 1234);
            var fourthSpecialDoor = BuildSpecialDoor("a boring door", 9266);
            SetUpDoors(specialDoor, otherSpecialDoor, thirdSpecialDoor, fourthSpecialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "a not-so-special door", "a mundane door", "a boring door", "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 12479)", "Locked (Break DC 102089)"]);
        }

        [Test]
        public void Generate_SameSpecialDoorTwice_AppliesTheSpecialDoorTwice()
        {
            selectedDoor.StuckDC = 600;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            var sameSpecialDoor = BuildSpecialDoor("a very special door", 42);
            SetUpDoors(specialDoor, sameSpecialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", "a very special door", "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 684)"]);
        }

        [Test]
        public void Generate_ReinforcedDoorThenSpecialDoor_SetsTheReinforcedDcWithoutTheBonus()
        {
            selectedDoor.StuckDC = 600;
            var reinforcedDoor = BuildReinforcedDoor(1337, 90210);
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            SetUpDoors(reinforcedDoor, specialDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "a very special door", "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 1337)"]);
        }

        [Test]
        public void Generate_SpecialDoorThenReinforcedDoor_SetsTheReinforcedDcWithoutTheBonus()
        {
            selectedDoor.StuckDC = 600;
            var specialDoor = BuildSpecialDoor("a very special door", 42);
            var reinforcedDoor = BuildReinforcedDoor(1337, 90210);
            SetUpDoors(specialDoor, reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, ["a very special door", DescriptionConstants.MagicallyReinforced, "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 1337)"]);
        }

        [Test]
        public void Generate_TwoDifferentReinforcedDoors_SetsTheHighestDc()
        {
            selectedDoor.StuckDC = 600;
            var reinforcedDoor = BuildReinforcedDoor(1337, 42);
            var otherReinforcedDoor = BuildReinforcedDoor(90210, 42);
            otherReinforcedDoor.Descriptions = ["a very reinforced door"];
            var lowerReinforcedDoor = BuildReinforcedDoor(1234, 42);
            lowerReinforcedDoor.Descriptions = ["a barely reinforced door"];
            SetUpDoors(reinforcedDoor, otherReinforcedDoor, lowerReinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "a very reinforced door", "a barely reinforced door", "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 90210)"]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnWoodenDoorWithoutDcs_AddsOnlyTheReinforcedDescription()
        {
            var reinforcedDoor = BuildReinforcedDoor(600, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated", DescriptionConstants.Wooden]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnNonWoodenDoorWithoutDcs_AddsOnlyTheReinforcedDescription()
        {
            MakeSelectedDoorNonWooden();
            var reinforcedDoor = BuildReinforcedDoor(600, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated"]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnStuckWoodenDoor_SetsTheWoodenStuckDc()
        {
            selectedDoor.StuckDC = 600;
            var reinforcedDoor = BuildReinforcedDoor(1337, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 1337)"]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnStuckNonWoodenDoor_SetsTheNonWoodenStuckDc()
        {
            MakeSelectedDoorNonWooden();
            selectedDoor.StuckDC = 600;
            var reinforcedDoor = BuildReinforcedDoor(1337, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated", "Stuck (Break DC 42)"]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnLockedWoodenDoor_SetsTheWoodenLockedDc()
        {
            selectedDoor.LockedDC = 600;
            var reinforcedDoor = BuildReinforcedDoor(1337, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated", DescriptionConstants.Wooden, "Locked (Break DC 1337)"]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnLockedNonWoodenDoor_SetsTheNonWoodenLockedDc()
        {
            MakeSelectedDoorNonWooden();
            selectedDoor.LockedDC = 600;
            var reinforcedDoor = BuildReinforcedDoor(1337, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated", "Locked (Break DC 42)"]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnStuckAndLockedDoor_SetsBothDcs()
        {
            selectedDoor.StuckDC = 600;
            selectedDoor.LockedDC = 90210;
            var reinforcedDoor = BuildReinforcedDoor(1337, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated", DescriptionConstants.Wooden, "Stuck (Break DC 1337)", "Locked (Break DC 1337)"]);
        }

        [Test]
        public void Generate_ReinforcedDoorOnStuckAndLockedNonWoodenDoor_SetsBothDcs()
        {
            MakeSelectedDoorNonWooden();
            selectedDoor.StuckDC = 600;
            selectedDoor.LockedDC = 90210;
            var reinforcedDoor = BuildReinforcedDoor(1337, 42);
            SetUpDoors(reinforcedDoor, selectedDoor);

            var door = doorGenerator.Generate(9266, specifications).Single();

            AssertDoor(door, [DescriptionConstants.MagicallyReinforced, "complicated", "Stuck (Break DC 42)", "Locked (Break DC 42)"]);
        }
    }
}
