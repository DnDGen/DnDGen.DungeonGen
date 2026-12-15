using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Generators.ContentGenerators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using DnDGen.Infrastructure.Models;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators
{
    [TestFixture]
    public class DungeonGeneratorTests
    {
        private IDungeonGenerator dungeonGenerator;
        private Mock<IPercentileTypeAndAmountSelector> mockTypeAndAmountSelector;
        private Mock<ICollectionDataSelector<AreaDataSelection>> mockDescriptorSelector;
        private Mock<Dice> mockDice;
        private Mock<IAreaGeneratorFactory> mockAreaGeneratorFactory;
        private Mock<IEncounterGenerator> mockEncounterGenerator;
        private Mock<ITrapGenerator> mockTrapGenerator;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<IAreaGenerator> mockHallGenerator;
        private EncounterSpecifications specifications;

        [SetUp]
        public void Setup()
        {
            mockTypeAndAmountSelector = new Mock<IPercentileTypeAndAmountSelector>();
            mockDescriptorSelector = new Mock<ICollectionDataSelector<AreaDataSelection>>();
            mockDice = new Mock<Dice>();
            mockEncounterGenerator = new Mock<IEncounterGenerator>();
            mockAreaGeneratorFactory = new Mock<IAreaGeneratorFactory>();
            mockTrapGenerator = new Mock<ITrapGenerator>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockHallGenerator = new Mock<IAreaGenerator>();
            dungeonGenerator = new DungeonGenerator(
                mockTypeAndAmountSelector.Object,
                mockDescriptorSelector.Object,
                mockDice.Object,
                mockAreaGeneratorFactory.Object,
                mockTrapGenerator.Object,
                mockPercentileSelector.Object,
                mockEncounterGenerator.Object);

            specifications = new EncounterSpecifications
            {
                Environment = "environment",
                Level = 90210,
                Temperature = "temperature",
                TimeOfDay = "time of day",
            };

            mockDice.SetUpRoll("0", 0);
            mockAreaGeneratorFactory.Setup(f => f.Build(AreaTypeConstants.Hall)).Returns(mockHallGenerator.Object);
        }

        private void SetUpAreaDescriptor(string descriptor, AreaDataSelection areaSelection)
        {
            mockDescriptorSelector
                .Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, descriptor))
                .Returns(areaSelection);
        }

        private static TypeAndAmountDataSelection BuildTypeAndAmount(string descriptor, int quantity)
            => new() { Type = descriptor, Roll = "a roll", AmountAsDouble = quantity };

        private void SetUpAreaSelection(string tableName, AreaDataSelection areaSelection, int quantity)
        {
            SetUpAreaDescriptor("descriptor", areaSelection);

            var typeAndAmount = BuildTypeAndAmount("descriptor", quantity);
            mockTypeAndAmountSelector.Setup(s => s.SelectFrom(Config.Name, tableName)).Returns(typeAndAmount);
        }

        private void SetUpAreaSelections(string tableName, params AreaDataSelection[] areaSelections)
        {
            var sequence = mockTypeAndAmountSelector.SetupSequence(s => s.SelectFrom(Config.Name, tableName));

            for (var i = 0; i < areaSelections.Length; i++)
            {
                var descriptor = $"descriptor {i}";
                SetUpAreaDescriptor(descriptor, areaSelections[i]);

                var typeAndAmount = BuildTypeAndAmount(descriptor, 1);
                sequence.Returns(typeAndAmount);
            }
        }

        private Mock<IAreaGenerator> SetUpSpecificGenerator()
        {
            var mockAreaGenerator = new Mock<IAreaGenerator>();
            mockAreaGeneratorFactory.Setup(f => f.HasSpecificGenerator("area type")).Returns(true);
            mockAreaGeneratorFactory.Setup(f => f.Build("area type")).Returns(mockAreaGenerator.Object);

            return mockAreaGenerator;
        }

        private static AreaDataSelection BuildGeneralSelection(params string[] contents)
            => new() { Type = AreaTypeConstants.General, Contents = contents };

        [Test]
        public void GenerateFromHall_PassThroughArea_ReturnsAreaWithRolledDimensions()
        {
            mockDice.SetUpRoll("length roll", 600);
            mockDice.SetUpRoll("width roll", 42);

            var areaSelection = new AreaDataSelection { Type = "area type", Length = "length roll", Width = "width roll" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, areaSelection);

            var area = dungeonGenerator.GenerateFromHall(9266, specifications).Single();
            Assert.That(area.Type, Is.EqualTo("area type"));
            Assert.That(area.Length, Is.EqualTo(600));
            Assert.That(area.Width, Is.EqualTo(42));
        }

        [Test]
        public void GenerateFromHall_GeneralAreaThenOtherArea_RerollsAndReturnsBothAreas()
        {
            var generalSelection = BuildGeneralSelection("contents 1", "contents 2");
            var areaSelection = new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, generalSelection, areaSelection);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0], Is.Not.EqualTo(areas[1]));

            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[0].Contents.Miscellaneous, Is.EqualTo(["contents 1", "contents 2"]));

            Assert.That(areas[1].Type, Is.EqualTo("area type"));
            Assert.That(areas[1].Contents.Miscellaneous, Is.EqualTo(["contents 3", "contents 4"]));
        }

        [Test]
        public void GenerateFromHall_MultipleGeneralAreas_RerollsUntilAnotherAreaIsSelected()
        {
            var generalSelection = BuildGeneralSelection("contents 1", "contents 2");
            var otherGeneralSelection = BuildGeneralSelection("contents a", "contents b");
            var areaSelection = new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, generalSelection, otherGeneralSelection, areaSelection);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[0].Contents.Miscellaneous, Is.EqualTo(["contents 1", "contents 2"]));

            Assert.That(areas[1].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[1].Contents.Miscellaneous, Is.EqualTo(["contents a", "contents b"]));

            Assert.That(areas[2].Type, Is.EqualTo("area type"));
            Assert.That(areas[2].Contents.Miscellaneous, Is.EqualTo(["contents 3", "contents 4"]));
        }

        [Test]
        public void GenerateFromHall_SpecificAreaType_ReturnsAreasFromTheSpecificGenerator()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
        }

        [Test]
        public void GenerateFromHall_SpecificAreaTypeWithMultipleQuantity_ReturnsAreasFromEachGeneration()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromHall, areaSelection, 2);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();
            var thirdSpecificArea = new Area();
            var fourthSpecificArea = new Area();

            mockAreaGenerator.SetupSequence(g => g.Generate(9266, specifications))
                .Returns([specificArea, otherSpecificArea])
                .Returns([thirdSpecificArea, fourthSpecificArea]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea, thirdSpecificArea, fourthSpecificArea]));
        }

        [Test]
        public void GenerateFromHall_GeneralAreaThenSpecificArea_ReturnsGeneralAreaAndGeneratedAreas()
        {
            var generalSelection = BuildGeneralSelection("contents 1", "contents 2");
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));
            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[1], Is.SameAs(specificArea));
            Assert.That(areas[2], Is.SameAs(otherSpecificArea));
        }

        [Test]
        public void GenerateFromHall_SpecificAreaWithQuantity_SelectsDescriptorForEachQuantity()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromHall, areaSelection, 3);

            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns(() => [new Area()]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas.Count(), Is.EqualTo(3));
            Assert.That(areas, Is.Unique);

            mockTypeAndAmountSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.DungeonAreaFromHall), Times.Once);
            mockDescriptorSelector.Verify(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, "descriptor"), Times.Exactly(3));
            mockAreaGenerator.Verify(g => g.Generate(9266, specifications), Times.Exactly(3));
        }

        [Test]
        public void GenerateFromHall_PassThroughAreaWithQuantity_RollsDimensionsForEachQuantity()
        {
            mockDice.SetUpRollSequence("length roll", 3, 4);
            mockDice.SetUpRollSequence("width roll", 5, 7);

            var areaSelection = new AreaDataSelection { Type = "area type", Length = "length roll", Width = "width roll" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromHall, areaSelection, 2);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0].Length, Is.EqualTo(3));
            Assert.That(areas[0].Width, Is.EqualTo(5));
            Assert.That(areas[1].Length, Is.EqualTo(4));
            Assert.That(areas[1].Width, Is.EqualTo(7));
        }

        [Test]
        public void GenerateFromHall_AreasWithEncounterContents_GeneratesAnEncounterForEach()
        {
            var generalSelection = BuildGeneralSelection(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter);
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();

            specificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter];
            otherSpecificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter];

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   !s.AllowAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(() => new Encounter());

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            var generalArea = areas[0];
            Assert.That(generalArea.Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[1], Is.SameAs(specificArea));
            Assert.That(areas[2], Is.SameAs(otherSpecificArea));

            Assert.That(generalArea.Contents.Encounters.Count(), Is.EqualTo(2));
            Assert.That(generalArea.Contents.Encounters, Is.Unique);
            Assert.That(specificArea.Contents.Encounters.Count(), Is.EqualTo(1));
            Assert.That(otherSpecificArea.Contents.Encounters.Count(), Is.EqualTo(1));
        }

        [TestCase(ContentsConstants.Chasm, false)]
        [TestCase(ContentsConstants.Gallery, false)]
        [TestCase(ContentsConstants.GalleryStairs_Beginning, false)]
        [TestCase(ContentsConstants.GalleryStairs_End, false)]
        [TestCase(ContentsConstants.LikesAlignment, false)]
        [TestCase(ContentsConstants.MagicPool, true)]
        [TestCase(ContentsConstants.River, true)]
        [TestCase(ContentsConstants.Stream, true)]
        [TestCase(ContentsConstants.TeleportationPool, true)]
        [TestCase(ContentsTypeConstants.Encounter, false)]
        [TestCase(ContentsTypeConstants.Lake, true)]
        [TestCase(ContentsTypeConstants.Pool, true)]
        [TestCase(ContentsTypeConstants.Trap, false)]
        [TestCase(ContentsTypeConstants.Treasure, false)]
        public void GenerateFromHall_EncounterAlongsideOtherContent_IncludesAquaticOnlyForWaterContent(string content, bool hasAquatic)
        {
            var generalSelection = BuildGeneralSelection(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter);
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();

            specificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter, content];
            otherSpecificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter, content];

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   s.AllowAquatic == hasAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(() => new Encounter());

            var generalEncounter = new Encounter();
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   !s.AllowAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(generalEncounter);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            var generalArea = areas[0];
            Assert.That(generalArea.Contents.Encounters, Is.Not.Empty);
            Assert.That(generalArea.Contents.Encounters, Is.All.EqualTo(generalEncounter));
            Assert.That(specificArea.Contents.Encounters, Is.Not.Empty);
            Assert.That(otherSpecificArea.Contents.Encounters, Is.Not.Empty);

            if (content != ContentsTypeConstants.Encounter)
            {
                Assert.That(specificArea.Contents.Encounters, Is.Unique);
                Assert.That(otherSpecificArea.Contents.Encounters, Is.Unique);
            }
        }

        [Test]
        public void GenerateFromHall_AreasWithTrapContents_GeneratesATrapForEach()
        {
            var generalSelection = BuildGeneralSelection(ContentsTypeConstants.Trap, ContentsTypeConstants.Trap);
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();

            specificArea.Contents.Miscellaneous = [ContentsTypeConstants.Trap];
            otherSpecificArea.Contents.Miscellaneous = [ContentsTypeConstants.Trap];

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);
            mockTrapGenerator.Setup(g => g.Generate(90210)).Returns(() => new Trap());

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            var generalArea = areas[0];
            Assert.That(generalArea.Contents.Traps.Count(), Is.EqualTo(2));
            Assert.That(generalArea.Contents.Traps, Is.Unique);
            Assert.That(specificArea.Contents.Traps.Count(), Is.EqualTo(1));
            Assert.That(otherSpecificArea.Contents.Traps.Count(), Is.EqualTo(1));
        }

        [Test]
        public void GenerateFromHall_DoorsOnly_AddsADoorLocationToEachDoor()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromHall, areaSelection, 2);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var door = new Area { Type = AreaTypeConstants.Door, Descriptions = ["description"] };
            var otherDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["other description", "locked"] };

            mockAreaGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns([door]).Returns([otherDoor]);
            mockPercentileSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("below").Returns("on the ceiling");

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Contains.Item(door));
            Assert.That(areas, Contains.Item(otherDoor));

            Assert.That(door.Descriptions, Is.EquivalentTo(["below", "description"]));
            Assert.That(otherDoor.Descriptions, Is.EquivalentTo(["on the ceiling", "other description", "locked"]));
        }

        [Test]
        public void GenerateFromHall_DoorsToTheSide_AddsTheContinuingHall()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromHall, areaSelection, 2);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var door = new Area { Type = AreaTypeConstants.Door, Descriptions = ["description"] };
            var otherDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["other description", "locked"] };

            mockAreaGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns([door]).Returns([otherDoor]);
            mockPercentileSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("below").Returns("on the ceiling");

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Contains.Item(door));
            Assert.That(areas, Contains.Item(otherDoor));
            Assert.That(areas.Count(), Is.EqualTo(3));

            Assert.That(door.Descriptions, Is.EquivalentTo(["below", "description"]));
            Assert.That(otherDoor.Descriptions, Is.EquivalentTo(["on the ceiling", "other description", "locked"]));

            var last = areas.Last();
            Assert.That(last, Is.Not.EqualTo(door));
            Assert.That(last, Is.Not.EqualTo(otherDoor));
            Assert.That(last.Type, Is.EqualTo(AreaTypeConstants.Hall));
            Assert.That(last.Width, Is.EqualTo(0));
            Assert.That(last.Length, Is.EqualTo(30));
            Assert.That(last.Contents.IsEmpty, Is.True);
            Assert.That(last.Descriptions, Is.Empty);
        }

        [Test]
        public void GenerateFromHall_DoorStraightAhead_DoesNotAddTheContinuingHall()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromHall, areaSelection, 2);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var door = new Area { Type = AreaTypeConstants.Door, Descriptions = ["description"] };
            var otherDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["other description", "locked"] };

            mockAreaGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns([door]).Returns([otherDoor]);
            mockPercentileSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("below").Returns(DescriptionConstants.StraightAhead);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Is.EqualTo([door, otherDoor]));

            Assert.That(door.Descriptions, Is.EquivalentTo(["below", "description"]));
            Assert.That(otherDoor.Descriptions, Is.EquivalentTo(["other description", "locked", DescriptionConstants.StraightAhead]));
        }

        private static AreaDataSelection BuildDoorSelection(params string[] descriptions)
            => new() { Type = AreaTypeConstants.Door, Descriptions = descriptions };

        private static AreaDataSelection BuildNonDoorSelection()
            => new() { Type = "not a door" };

        [Test]
        public void GenerateFromHall_DoorFollowedByAnotherDoorCheck_AddsThatDoor()
        {
            var firstDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["first"] };
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([firstDoor]);
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, new AreaDataSelection { Type = "area type" }, BuildDoorSelection("second"), BuildNonDoorSelection());
            mockPercentileSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("on the left").Returns("on the right");

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();

            Assert.That(areas, Has.Count.EqualTo(3));
            Assert.That(areas[0], Is.EqualTo(firstDoor));
            Assert.That(areas[0].Descriptions, Is.EquivalentTo(["first", "on the left"]));
            Assert.That(areas[1].Type, Is.EqualTo(AreaTypeConstants.Door));
            Assert.That(areas[1].Descriptions, Is.EquivalentTo(["second", "on the right"]));
            Assert.That(areas[2].Type, Is.EqualTo(AreaTypeConstants.Hall));
        }

        [Test]
        public void GenerateFromHall_DoorFollowedByManyDoorChecks_AddsEveryDoorUntilTheCheckIsNotADoor()
        {
            var firstDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["first"] };
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([firstDoor]);
            SetUpAreaSelections(
                TableNameConstants.DungeonAreaFromHall,
                new AreaDataSelection { Type = "area type" },
                BuildDoorSelection("second"),
                BuildDoorSelection("third"),
                BuildDoorSelection("fourth"),
                BuildNonDoorSelection());
            mockPercentileSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("one").Returns("two").Returns("three").Returns("four");

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();

            var doors = areas.Where(a => a.Type == AreaTypeConstants.Door).ToList();
            Assert.That(doors, Has.Count.EqualTo(4));
            Assert.That(doors[1].Descriptions, Is.EquivalentTo(["second", "two"]));
            Assert.That(doors[2].Descriptions, Is.EquivalentTo(["third", "three"]));
            Assert.That(doors[3].Descriptions, Is.EquivalentTo(["fourth", "four"]));
        }

        [Test]
        public void GenerateFromHall_DoorThatIsNotFollowedByADoorCheck_AddsNoOtherDoor()
        {
            var firstDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["first"] };
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([firstDoor]);
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, new AreaDataSelection { Type = "area type" }, BuildNonDoorSelection());
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("on the left");

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();

            Assert.That(areas.Where(a => a.Type == AreaTypeConstants.Door), Is.EqualTo([firstDoor]));
        }

        [Test]
        public void GenerateFromHall_DoorStraightAhead_DoesNotCheckForAnotherDoor()
        {
            var firstDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["first"] };
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([firstDoor]);
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, new AreaDataSelection { Type = "area type" }, BuildDoorSelection("second"));
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns(DescriptionConstants.StraightAhead);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();

            Assert.That(areas, Is.EqualTo([firstDoor]));
            mockTypeAndAmountSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.DungeonAreaFromHall), Times.Once);
        }

        [Test]
        public void GenerateFromHall_AnotherDoorStraightAhead_StopsCheckingAndAddsNoContinuingHall()
        {
            var firstDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["first"] };
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([firstDoor]);
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, new AreaDataSelection { Type = "area type" }, BuildDoorSelection("second"), BuildDoorSelection("third"));
            mockPercentileSelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("on the left").Returns(DescriptionConstants.StraightAhead);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();

            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas.All(a => a.Type == AreaTypeConstants.Door), Is.True);
            mockTypeAndAmountSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.DungeonAreaFromHall), Times.Exactly(2));
        }

        [Test]
        public void GenerateFromHall_AnotherDoorWithATrap_GeneratesTheTrapForThatDoor()
        {
            var firstDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["first"] };
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([firstDoor]);
            var trappedDoor = BuildDoorSelection("second");
            trappedDoor.Contents = [ContentsTypeConstants.Trap];
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, new AreaDataSelection { Type = "area type" }, trappedDoor, BuildNonDoorSelection());
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("on the left");

            var trap = new Trap { Name = "my trap" };
            mockTrapGenerator.Setup(g => g.Generate(specifications.Level)).Returns(trap);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();

            var secondDoor = areas.Where(a => a.Type == AreaTypeConstants.Door).ElementAt(1);
            Assert.That(secondDoor.Contents.Traps, Is.EqualTo([trap]));
        }

        [Test]
        public void GenerateFromDoor_DoorsOnly_DoesNotCheckForAnotherDoor()
        {
            var firstDoor = new Area { Type = AreaTypeConstants.Door, Descriptions = ["first"] };
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([firstDoor]);
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, new AreaDataSelection { Type = "area type" }, BuildDoorSelection("second"));
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.DoorLocations)).Returns("on the left");

            dungeonGenerator.GenerateFromDoor(9266, specifications);

            mockTypeAndAmountSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.DungeonAreaFromDoor), Times.Once);
        }

        [Test]
        public void GenerateFromHall_LoneHall_ResetsWidthToContinueAtTheSameWidth()
        {
            mockDice.SetUpRoll("length roll", 600);
            mockDice.SetUpRoll("width roll", 42);

            var areaSelection = new AreaDataSelection { Type = AreaTypeConstants.Hall, Width = "width roll", Length = "length roll" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, areaSelection);

            var area = dungeonGenerator.GenerateFromHall(9266, specifications).Single();
            Assert.That(area.Type, Is.EqualTo(AreaTypeConstants.Hall));
            Assert.That(area.Length, Is.EqualTo(600));
            Assert.That(area.Width, Is.EqualTo(0));
        }

        [Test]
        public void GenerateFromHall_GeneralAreaAndLoneHall_ResetsHallWidthToContinueAtTheSameWidth()
        {
            mockDice.SetUpRoll("length roll", 600);
            mockDice.SetUpRoll("width roll", 42);

            var generalSelection = BuildGeneralSelection("contents 1", "contents 2");
            var areaSelection = new AreaDataSelection { Type = AreaTypeConstants.Hall, Width = "width roll", Length = "length roll" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, generalSelection, areaSelection);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));

            var last = areas.Last();
            Assert.That(last.Type, Is.EqualTo(AreaTypeConstants.Hall));
            Assert.That(last.Width, Is.EqualTo(0));
            Assert.That(last.Length, Is.EqualTo(600));
        }

        [Test]
        public void GenerateFromHall_MultipleGeneratedAreas_KeepsTheirGeneratedWidths()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromHall, areaSelection, 2);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area { Width = 42 };
            var otherSpecificArea = new Area { Type = AreaTypeConstants.Hall };
            var thirdSpecificArea = new Area { Type = AreaTypeConstants.Hall, Width = 600 };

            mockAreaGenerator.SetupSequence(g => g.Generate(9266, specifications))
                .Returns([specificArea, otherSpecificArea])
                .Returns([thirdSpecificArea]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea, thirdSpecificArea]));

            Assert.That(specificArea.Width, Is.EqualTo(42));
            Assert.That(otherSpecificArea.Width, Is.EqualTo(0));
            Assert.That(thirdSpecificArea.Width, Is.EqualTo(600));
        }

        [Test]
        public void GenerateFromHall_DoorAmongOtherAreas_DoesNotAddADoorLocation()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromHall, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area { Type = AreaTypeConstants.Door, Descriptions = ["strong", "wood"] };

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
            Assert.That(otherSpecificArea.Descriptions, Is.EquivalentTo(["strong", "wood"]));
        }

        [Test]
        public void GenerateFromDoor_PassThroughArea_ReturnsAreaWithRolledDimensions()
        {
            mockDice.SetUpRoll("length roll", 600);
            mockDice.SetUpRoll("width roll", 42);

            var areaSelection = new AreaDataSelection { Type = "area type", Length = "length roll", Width = "width roll" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, areaSelection);

            var area = dungeonGenerator.GenerateFromDoor(9266, specifications).Single();
            Assert.That(area.Type, Is.EqualTo("area type"));
            Assert.That(area.Length, Is.EqualTo(600));
            Assert.That(area.Width, Is.EqualTo(42));
        }

        [Test]
        public void GenerateFromDoor_GeneralAreaThenOtherArea_RerollsAndReturnsBothAreas()
        {
            var generalSelection = BuildGeneralSelection("contents 1", "contents 2");
            var areaSelection = new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, generalSelection, areaSelection);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0], Is.Not.EqualTo(areas[1]));

            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[0].Contents.Miscellaneous, Is.EqualTo(["contents 1", "contents 2"]));

            Assert.That(areas[1].Type, Is.EqualTo("area type"));
            Assert.That(areas[1].Contents.Miscellaneous, Is.EqualTo(["contents 3", "contents 4"]));
        }

        [Test]
        public void GenerateFromDoor_MultipleGeneralAreas_RerollsUntilAnotherAreaIsSelected()
        {
            var generalSelection = BuildGeneralSelection("contents 1", "contents 2");
            var otherGeneralSelection = BuildGeneralSelection("contents a", "contents b");
            var areaSelection = new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, generalSelection, otherGeneralSelection, areaSelection);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[0].Contents.Miscellaneous, Is.EqualTo(["contents 1", "contents 2"]));

            Assert.That(areas[1].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[1].Contents.Miscellaneous, Is.EqualTo(["contents a", "contents b"]));

            Assert.That(areas[2].Type, Is.EqualTo("area type"));
            Assert.That(areas[2].Contents.Miscellaneous, Is.EqualTo(["contents 3", "contents 4"]));
        }

        [Test]
        public void GenerateFromDoor_SpecificAreaType_ReturnsAreasFromTheSpecificGenerator()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
        }

        [Test]
        public void GenerateFromDoor_SpecificAreaTypeWithMultipleQuantity_ReturnsAreasFromEachGeneration()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromDoor, areaSelection, 2);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();
            var thirdSpecificArea = new Area();
            var fourthSpecificArea = new Area();

            mockAreaGenerator.SetupSequence(g => g.Generate(9266, specifications))
                .Returns([specificArea, otherSpecificArea])
                .Returns([thirdSpecificArea, fourthSpecificArea]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea, thirdSpecificArea, fourthSpecificArea]));
        }

        [Test]
        public void GenerateFromDoor_GeneralAreaThenSpecificArea_ReturnsGeneralAreaAndGeneratedAreas()
        {
            var generalSelection = BuildGeneralSelection("contents 1", "contents 2");
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));
            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[1], Is.SameAs(specificArea));
            Assert.That(areas[2], Is.SameAs(otherSpecificArea));
        }

        [Test]
        public void GenerateFromDoor_AreasWithEncounterContents_GeneratesAnEncounterForEach()
        {
            var generalSelection = BuildGeneralSelection(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter);
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();

            specificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter];
            otherSpecificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter];

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   !s.AllowAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(() => new Encounter());

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            var generalArea = areas[0];
            Assert.That(generalArea.Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[1], Is.SameAs(specificArea));
            Assert.That(areas[2], Is.SameAs(otherSpecificArea));

            Assert.That(generalArea.Contents.Encounters.Count(), Is.EqualTo(2));
            Assert.That(generalArea.Contents.Encounters, Is.Unique);
            Assert.That(specificArea.Contents.Encounters.Count(), Is.EqualTo(1));
            Assert.That(otherSpecificArea.Contents.Encounters.Count(), Is.EqualTo(1));
        }

        [TestCase(ContentsConstants.Chasm, false)]
        [TestCase(ContentsConstants.Gallery, false)]
        [TestCase(ContentsConstants.GalleryStairs_Beginning, false)]
        [TestCase(ContentsConstants.GalleryStairs_End, false)]
        [TestCase(ContentsConstants.LikesAlignment, false)]
        [TestCase(ContentsConstants.MagicPool, true)]
        [TestCase(ContentsConstants.River, true)]
        [TestCase(ContentsConstants.Stream, true)]
        [TestCase(ContentsConstants.TeleportationPool, true)]
        [TestCase(ContentsTypeConstants.Encounter, false)]
        [TestCase(ContentsTypeConstants.Lake, true)]
        [TestCase(ContentsTypeConstants.Pool, true)]
        [TestCase(ContentsTypeConstants.Trap, false)]
        [TestCase(ContentsTypeConstants.Treasure, false)]
        public void GenerateFromDoor_EncounterAlongsideOtherContent_IncludesAquaticOnlyForWaterContent(string content, bool hasAquatic)
        {
            var generalSelection = BuildGeneralSelection(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter);
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();

            specificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter, content];
            otherSpecificArea.Contents.Miscellaneous = [ContentsTypeConstants.Encounter, content];

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   s.AllowAquatic == hasAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(() => new Encounter());

            var generalEncounter = new Encounter();
            mockEncounterGenerator.Setup(g => g.Generate(
                It.Is<EncounterSpecifications>(s =>
                   !s.AllowAquatic
                   && s.Environment == specifications.Environment
                   && s.Level == specifications.Level
                   && s.Temperature == specifications.Temperature
                   && s.TimeOfDay == specifications.TimeOfDay
                ))).Returns(generalEncounter);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            var generalArea = areas[0];
            Assert.That(generalArea.Contents.Encounters, Is.Not.Empty);
            Assert.That(generalArea.Contents.Encounters, Is.All.EqualTo(generalEncounter));
            Assert.That(specificArea.Contents.Encounters, Is.Not.Empty);
            Assert.That(otherSpecificArea.Contents.Encounters, Is.Not.Empty);

            if (content != ContentsTypeConstants.Encounter)
            {
                Assert.That(specificArea.Contents.Encounters, Is.Unique);
                Assert.That(otherSpecificArea.Contents.Encounters, Is.Unique);
            }
        }

        [Test]
        public void GenerateFromDoor_AreasWithTrapContents_GeneratesATrapForEach()
        {
            var generalSelection = BuildGeneralSelection(ContentsTypeConstants.Trap, ContentsTypeConstants.Trap);
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, generalSelection, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area();

            specificArea.Contents.Miscellaneous = [ContentsTypeConstants.Trap];
            otherSpecificArea.Contents.Miscellaneous = [ContentsTypeConstants.Trap];

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);
            mockTrapGenerator.Setup(g => g.Generate(90210)).Returns(() => new Trap());

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(3));

            var generalArea = areas[0];
            Assert.That(generalArea.Contents.Traps.Count(), Is.EqualTo(2));
            Assert.That(generalArea.Contents.Traps, Is.Unique);
            Assert.That(specificArea.Contents.Traps.Count(), Is.EqualTo(1));
            Assert.That(otherSpecificArea.Contents.Traps.Count(), Is.EqualTo(1));
        }

        [Test]
        public void GenerateFromDoor_DoorAmongOtherAreas_DoesNotAddADoorLocation()
        {
            var areaSelection = new AreaDataSelection { Type = "area type" };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, areaSelection);

            var mockAreaGenerator = SetUpSpecificGenerator();
            var specificArea = new Area();
            var otherSpecificArea = new Area { Type = AreaTypeConstants.Door, Descriptions = ["strong", "wood"] };

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
            Assert.That(otherSpecificArea.Descriptions, Is.EquivalentTo(["strong", "wood"]));
        }

        [Test]
        public void GenerateFromDoor_HallBehindDoor_ReturnsTheNewHallWithTheDescriptionsMerged()
        {
            mockDice.SetUpRoll("length roll", 600);
            mockDice.SetUpRoll("width roll", 42);

            var areaSelection = new AreaDataSelection
            {
                Type = AreaTypeConstants.Hall,
                Width = "width roll",
                Length = "length roll",
                Descriptions = ["a u-turn of chaos"],
            };
            SetUpAreaSelections(TableNameConstants.DungeonAreaFromDoor, areaSelection);

            var newHall = new Area { Length = 1337, Width = 1234, Descriptions = ["some description or whatnot"] };
            mockHallGenerator.Setup(g => g.Generate(9266, specifications)).Returns([newHall]);

            var area = dungeonGenerator.GenerateFromDoor(9266, specifications).Single();
            Assert.That(area, Is.SameAs(newHall));
            Assert.That(area.Descriptions, Is.EquivalentTo(["some description or whatnot", "a u-turn of chaos"]));
            Assert.That(area.Length, Is.EqualTo(1337));
            Assert.That(area.Width, Is.EqualTo(1234));
        }

        [Test]
        public void GenerateFromDoor_HallWithQuantity_GeneratesNewHallForEachQuantity()
        {
            var areaSelection = new AreaDataSelection { Type = AreaTypeConstants.Hall, Descriptions = ["a u-turn of chaos"] };
            SetUpAreaSelection(TableNameConstants.DungeonAreaFromDoor, areaSelection, 2);

            var newHall = new Area { Descriptions = ["some description or whatnot"] };
            var otherNewHall = new Area { Descriptions = ["other description"] };
            mockHallGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns([newHall]).Returns([otherNewHall]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Is.EqualTo([newHall, otherNewHall]));
            Assert.That(newHall.Descriptions, Is.EquivalentTo(["some description or whatnot", "a u-turn of chaos"]));
            Assert.That(otherNewHall.Descriptions, Is.EquivalentTo(["other description", "a u-turn of chaos"]));

            mockDescriptorSelector.Verify(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, "descriptor"), Times.Exactly(2));
        }
    }
}
