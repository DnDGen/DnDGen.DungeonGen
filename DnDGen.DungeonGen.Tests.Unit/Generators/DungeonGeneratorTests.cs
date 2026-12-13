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
using System;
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
        private Mock<AreaGeneratorFactory> mockAreaGeneratorFactory;
        private Mock<IEncounterGenerator> mockEncounterGenerator;
        private Mock<ITrapGenerator> mockTrapGenerator;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<AreaGenerator> mockHallGenerator;
        private EncounterSpecifications specifications;
        private int descriptorCount;

        [SetUp]
        public void Setup()
        {
            mockTypeAndAmountSelector = new Mock<IPercentileTypeAndAmountSelector>();
            mockDescriptorSelector = new Mock<ICollectionDataSelector<AreaDataSelection>>();
            mockDice = new Mock<Dice>();
            mockEncounterGenerator = new Mock<IEncounterGenerator>();
            mockAreaGeneratorFactory = new Mock<AreaGeneratorFactory>();
            mockTrapGenerator = new Mock<ITrapGenerator>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockHallGenerator = new Mock<AreaGenerator>();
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
            descriptorCount = 0;

            mockDice.Setup(d => d.Roll(It.IsAny<string>())).Returns((string s) => ParseRoll(s));
            mockAreaGeneratorFactory.Setup(f => f.Build(AreaTypeConstants.Hall)).Returns(mockHallGenerator.Object);
        }

        private static PartialRoll ParseRoll(string roll)
        {
            if (!int.TryParse(roll, out var result))
                throw new ArgumentException(roll + " is not set up to be rolled");

            return BuildRoll(result);
        }

        private static PartialRoll BuildRoll(int result)
        {
            var mockPartialRoll = new Mock<PartialRoll>();
            mockPartialRoll.Setup(r => r.AsSum<int>()).Returns(result);

            return mockPartialRoll.Object;
        }

        private TypeAndAmountDataSelection Select(AreaDataSelection data, int quantity = 1)
        {
            descriptorCount++;
            var descriptor = $"descriptor {descriptorCount}";

            mockDescriptorSelector.Setup(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, descriptor)).Returns(data);

            return new TypeAndAmountDataSelection { Type = descriptor, Roll = "a roll", AmountAsDouble = quantity };
        }

        private void SetUpTable(string tableName, params TypeAndAmountDataSelection[] selections)
        {
            var sequence = mockTypeAndAmountSelector.SetupSequence(s => s.SelectFrom(Config.Name, tableName));

            foreach (var selection in selections)
                sequence.Returns(selection);
        }

        private Mock<AreaGenerator> SetUpSpecificGenerator()
        {
            var mockAreaGenerator = new Mock<AreaGenerator>();
            mockAreaGeneratorFactory.Setup(f => f.HasSpecificGenerator("area type")).Returns(true);
            mockAreaGeneratorFactory.Setup(f => f.Build("area type")).Returns(mockAreaGenerator.Object);

            return mockAreaGenerator;
        }

        private static AreaDataSelection GeneralArea(params string[] contents)
            => new() { Type = AreaTypeConstants.General, Contents = contents };

        [Test]
        public void GenerateHallAreasFromTable()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type", Length = "600", Width = "42" }));

            var area = dungeonGenerator.GenerateFromHall(9266, specifications).Single();
            Assert.That(area.Type, Is.EqualTo("area type"));
            Assert.That(area.Length, Is.EqualTo(600));
            Assert.That(area.Width, Is.EqualTo(42));
        }

        [Test]
        public void GenerateGeneralAreaFromHall()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromHall,
                Select(GeneralArea("contents 1", "contents 2")),
                Select(new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] }));

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0], Is.Not.EqualTo(areas[1]));

            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[0].Contents.Miscellaneous, Is.EqualTo(["contents 1", "contents 2"]));

            Assert.That(areas[1].Type, Is.EqualTo("area type"));
            Assert.That(areas[1].Contents.Miscellaneous, Is.EqualTo(["contents 3", "contents 4"]));
        }

        [Test]
        public void GenerateMultipleGeneralAreasFromHall()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromHall,
                Select(GeneralArea("contents 1", "contents 2")),
                Select(GeneralArea("contents a", "contents b")),
                Select(new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] }));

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
        public void GenerateSpecificAreaFromHall()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type" }));
            var mockAreaGenerator = SetUpSpecificGenerator();

            var specificArea = new Area();
            var otherSpecificArea = new Area();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
        }

        [Test]
        public void GenerateMultipleSpecificAreasFromHall()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type" }, 2));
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
        public void GenerateGeneralAndSpecificAreasFromHall()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromHall,
                Select(GeneralArea("contents 1", "contents 2")),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void SelectDescriptorAgainForEachQuantity()
        {
            var selection = Select(new AreaDataSelection { Type = "area type" }, 3);
            SetUpTable(TableNameConstants.DungeonAreaFromHall, selection);
            var mockAreaGenerator = SetUpSpecificGenerator();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns(() => [new Area()]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas.Count(), Is.EqualTo(3));
            Assert.That(areas, Is.Unique);

            mockTypeAndAmountSelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.DungeonAreaFromHall), Times.Once);
            mockDescriptorSelector.Verify(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, selection.Type), Times.Exactly(3));
            mockAreaGenerator.Verify(g => g.Generate(9266, specifications), Times.Exactly(3));
        }

        [Test]
        public void RollEachQuantityOfPassThroughAreasIndependently()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type", Length = "1d6", Width = "2d4" }, 2));
            mockDice.SetupSequence(d => d.Roll("1d6")).Returns(BuildRoll(3)).Returns(BuildRoll(4));
            mockDice.SetupSequence(d => d.Roll("2d4")).Returns(BuildRoll(5)).Returns(BuildRoll(7));

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0].Length, Is.EqualTo(3));
            Assert.That(areas[0].Width, Is.EqualTo(5));
            Assert.That(areas[1].Length, Is.EqualTo(4));
            Assert.That(areas[1].Width, Is.EqualTo(7));

            mockDice.Verify(d => d.Roll("1d6"), Times.Exactly(2));
            mockDice.Verify(d => d.Roll("2d4"), Times.Exactly(2));
        }

        [Test]
        public void GenerateEncountersFromHall()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromHall,
                Select(GeneralArea(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter)),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void EncountersFromHallIncludeAquatic(string content, bool hasAquatic)
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromHall,
                Select(GeneralArea(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter)),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void GenerateTrapsFromHall()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromHall,
                Select(GeneralArea(ContentsTypeConstants.Trap, ContentsTypeConstants.Trap)),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void SetDoorLocationFromHall()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type" }, 2));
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
        public void DoorsToSideAlsoHaveHallContinuing()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type" }, 2));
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
        public void DoorStraightAheadPreventsHallContinuing()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type" }, 2));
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

        [Test]
        public void ContinuingHallHasSameWidth()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = AreaTypeConstants.Hall, Width = "42", Length = "600" }));

            var area = dungeonGenerator.GenerateFromHall(9266, specifications).Single();
            Assert.That(area.Type, Is.EqualTo(AreaTypeConstants.Hall));
            Assert.That(area.Length, Is.EqualTo(600));
            Assert.That(area.Width, Is.EqualTo(0));
        }

        [Test]
        public void HallsWithGeneralAreasContinueWithSameWidth()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromHall,
                Select(GeneralArea("contents 1", "contents 2")),
                Select(new AreaDataSelection { Type = AreaTypeConstants.Hall, Width = "42", Length = "600" }));

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));

            var last = areas.Last();
            Assert.That(last.Type, Is.EqualTo(AreaTypeConstants.Hall));
            Assert.That(last.Width, Is.EqualTo(0));
            Assert.That(last.Length, Is.EqualTo(600));
        }

        [Test]
        public void NewHallsHaveNewWidth()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type" }, 2));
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
        public void DoNotApplyDoorLocationToChamberDoors()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromHall, Select(new AreaDataSelection { Type = "area type" }));
            var mockAreaGenerator = SetUpSpecificGenerator();

            var specificArea = new Area();
            var otherSpecificArea = new Area { Type = AreaTypeConstants.Door, Descriptions = ["strong", "wood"] };

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromHall(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
            Assert.That(otherSpecificArea.Descriptions, Is.EquivalentTo(["strong", "wood"]));
        }

        [Test]
        public void GenerateDoorAreasFromTable()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromDoor, Select(new AreaDataSelection { Type = "area type", Length = "600", Width = "42" }));

            var area = dungeonGenerator.GenerateFromDoor(9266, specifications).Single();
            Assert.That(area.Type, Is.EqualTo("area type"));
            Assert.That(area.Length, Is.EqualTo(600));
            Assert.That(area.Width, Is.EqualTo(42));
        }

        [Test]
        public void GenerateGeneralAreaFromDoor()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromDoor,
                Select(GeneralArea("contents 1", "contents 2")),
                Select(new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] }));

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Has.Count.EqualTo(2));
            Assert.That(areas[0], Is.Not.EqualTo(areas[1]));

            Assert.That(areas[0].Type, Is.EqualTo(AreaTypeConstants.General));
            Assert.That(areas[0].Contents.Miscellaneous, Is.EqualTo(["contents 1", "contents 2"]));

            Assert.That(areas[1].Type, Is.EqualTo("area type"));
            Assert.That(areas[1].Contents.Miscellaneous, Is.EqualTo(["contents 3", "contents 4"]));
        }

        [Test]
        public void GenerateMultipleGeneralAreasFromDoor()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromDoor,
                Select(GeneralArea("contents 1", "contents 2")),
                Select(GeneralArea("contents a", "contents b")),
                Select(new AreaDataSelection { Type = "area type", Contents = ["contents 3", "contents 4"] }));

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
        public void GenerateSpecificAreaFromDoor()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromDoor, Select(new AreaDataSelection { Type = "area type" }));
            var mockAreaGenerator = SetUpSpecificGenerator();

            var specificArea = new Area();
            var otherSpecificArea = new Area();
            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
        }

        [Test]
        public void GenerateMultipleSpecificAreasFromDoor()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromDoor, Select(new AreaDataSelection { Type = "area type" }, 2));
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
        public void GenerateGeneralAndSpecificAreasFromDoor()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromDoor,
                Select(GeneralArea("contents 1", "contents 2")),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void GenerateEncountersFromDoor()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromDoor,
                Select(GeneralArea(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter)),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void EncountersFromDoorIncludeAquatic(string content, bool hasAquatic)
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromDoor,
                Select(GeneralArea(ContentsTypeConstants.Encounter, ContentsTypeConstants.Encounter)),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void GenerateTrapsFromDoor()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromDoor,
                Select(GeneralArea(ContentsTypeConstants.Trap, ContentsTypeConstants.Trap)),
                Select(new AreaDataSelection { Type = "area type" }));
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
        public void DoNotApplyDoorLocationToRoomDoors()
        {
            SetUpTable(TableNameConstants.DungeonAreaFromDoor, Select(new AreaDataSelection { Type = "area type" }));
            var mockAreaGenerator = SetUpSpecificGenerator();

            var specificArea = new Area();
            var otherSpecificArea = new Area { Type = AreaTypeConstants.Door, Descriptions = ["strong", "wood"] };

            mockAreaGenerator.Setup(g => g.Generate(9266, specifications)).Returns([specificArea, otherSpecificArea]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications);
            Assert.That(areas, Is.EqualTo([specificArea, otherSpecificArea]));
            Assert.That(otherSpecificArea.Descriptions, Is.EquivalentTo(["strong", "wood"]));
        }

        [Test]
        public void HallBehindDoorHasNewWidth()
        {
            SetUpTable(
                TableNameConstants.DungeonAreaFromDoor,
                Select(new AreaDataSelection { Type = AreaTypeConstants.Hall, Width = "42", Length = "600", Descriptions = ["a u-turn of chaos"] }));

            var newHall = new Area { Length = 1337, Width = 1234, Descriptions = ["some description or whatnot"] };
            mockHallGenerator.Setup(g => g.Generate(9266, specifications)).Returns([newHall]);

            var area = dungeonGenerator.GenerateFromDoor(9266, specifications).Single();
            Assert.That(area, Is.SameAs(newHall));
            Assert.That(area.Descriptions, Is.EquivalentTo(["some description or whatnot", "a u-turn of chaos"]));
            Assert.That(area.Length, Is.EqualTo(1337));
            Assert.That(area.Width, Is.EqualTo(1234));
        }

        [Test]
        public void GenerateNewHallForEachQuantityBehindDoors()
        {
            var selection = Select(new AreaDataSelection { Type = AreaTypeConstants.Hall, Descriptions = ["a u-turn of chaos"] }, 2);
            SetUpTable(TableNameConstants.DungeonAreaFromDoor, selection);

            var newHall = new Area { Descriptions = ["some description or whatnot"] };
            var otherNewHall = new Area { Descriptions = ["other description"] };
            mockHallGenerator.SetupSequence(g => g.Generate(9266, specifications)).Returns([newHall]).Returns([otherNewHall]);

            var areas = dungeonGenerator.GenerateFromDoor(9266, specifications).ToList();
            Assert.That(areas, Is.EqualTo([newHall, otherNewHall]));
            Assert.That(newHall.Descriptions, Is.EquivalentTo(["some description or whatnot", "a u-turn of chaos"]));
            Assert.That(otherNewHall.Descriptions, Is.EquivalentTo(["other description", "a u-turn of chaos"]));
            mockDescriptorSelector.Verify(s => s.SelectOneFrom(Config.Name, TableNameConstants.AreaDescriptors, selection.Type), Times.Exactly(2));
        }
    }
}
