using DnDGen.DungeonGen.Generators.ContentGenerators;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using DnDGen.TreasureGen;
using DnDGen.TreasureGen.Generators;
using Moq;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.ContentGenerators
{
    [TestFixture]
    public class DomainContentsGeneratorTests
    {
        private ContentsGenerator contentsGenerator;
        private Mock<IPercentileDataSelector<AreaContentsDataSelection>> mockContentsSelector;
        private AreaContentsDataSelection selectedContents;
        private Mock<Dice> mockDice;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<ITreasureGenerator> mockTreasureGenerator;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;

        [SetUp]
        public void Setup()
        {
            mockContentsSelector = new Mock<IPercentileDataSelector<AreaContentsDataSelection>>();
            mockDice = new Mock<Dice>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockTreasureGenerator = new Mock<ITreasureGenerator>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();
            contentsGenerator = new DomainContentsGenerator(mockContentsSelector.Object, mockDice.Object, mockPercentileSelector.Object, mockJustInTimeFactory.Object);
            selectedContents = new AreaContentsDataSelection();

            mockContentsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Contents)).Returns(selectedContents);
            mockJustInTimeFactory.Setup(f => f.Build<ITreasureGenerator>()).Returns(mockTreasureGenerator.Object);
            mockDice.SetUpRoll("0", 0);
        }

        private void SetUpFeatures(string tableName, string feature)
        {
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, tableName)).Returns(feature);
        }

        private void SetUpNumberedFeatures(string tableName, string prefix)
        {
            var count = 1;
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, tableName)).Returns(() => $"{prefix} {count++}");
        }

        private void SetUpTreasure(string container, string concealment)
        {
            selectedContents.Contents = [ContentsTypeConstants.Treasure];

            mockTreasureGenerator.Setup(g => g.GenerateAtLevel(9266)).Returns(generatedTreasure);
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureContainers)).Returns(container);
            mockPercentileSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.TreasureConcealment)).Returns(concealment);
        }

        private readonly Treasure generatedTreasure = new();

        [Test]
        public void Generate_NoContents_ReturnsEmptyContents()
        {
            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents, Is.Not.Null);
            Assert.That(contents.IsEmpty, Is.True);
        }

        [Test]
        public void Generate_ContentsInRow_ReturnsThoseContents()
        {
            selectedContents.Contents = ["stuff", "more stuff"];

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.IsEmpty, Is.False);
            Assert.That(contents.Miscellaneous, Is.EqualTo(["stuff", "more stuff"]));
        }

        [Test]
        public void Generate_MinorFeatureQuantity_AddsThatManyMinorFeatures()
        {
            selectedContents.MinorFeatureQuantity = "minor roll";
            mockDice.SetUpRoll("minor roll", 600);
            SetUpNumberedFeatures(TableNameConstants.MinorFeatures, "minor feature");

            var contents = contentsGenerator.Generate(9266);

            var expected = Enumerable.Range(1, 600).Select(i => $"minor feature {i}");
            Assert.That(contents.Miscellaneous, Is.EqualTo(expected));
        }

        [Test]
        public void Generate_MajorFeatureQuantity_AddsThatManyMajorFeatures()
        {
            selectedContents.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("major roll", 42);
            SetUpNumberedFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            var expected = Enumerable.Range(1, 42).Select(i => $"major feature {i}");
            Assert.That(contents.Miscellaneous, Is.EqualTo(expected));
        }

        [Test]
        public void Generate_MinorAndMajorFeatureQuantities_AddsMinorThenMajorFeatures()
        {
            selectedContents.MinorFeatureQuantity = "minor roll";
            selectedContents.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("minor roll", 600);
            mockDice.SetUpRoll("major roll", 42);
            SetUpNumberedFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpNumberedFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            var minor = Enumerable.Range(1, 600).Select(i => $"minor feature {i}");
            var major = Enumerable.Range(1, 42).Select(i => $"major feature {i}");
            Assert.That(contents.Miscellaneous, Is.EqualTo(minor.Concat(major)));
        }

        [Test]
        public void Generate_ContentsAndFeatures_ReturnsContentsThenMinorThenMajorFeatures()
        {
            selectedContents.Contents = ["stuff"];
            selectedContents.MinorFeatureQuantity = "minor roll";
            selectedContents.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("minor roll", 1);
            mockDice.SetUpRoll("major roll", 1);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo(["stuff", "minor feature", "major feature"]));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-9266)]
        public void Generate_MinorFeatureQuantityOfZeroOrLess_AddsNoMinorFeaturesAndStillAddsMajorFeatures(int quantity)
        {
            selectedContents.MinorFeatureQuantity = "minor roll";
            selectedContents.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("minor roll", quantity);
            mockDice.SetUpRoll("major roll", 2);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo(["major feature", "major feature"]));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-9266)]
        public void Generate_MajorFeatureQuantityOfZeroOrLess_AddsNoMajorFeaturesAndStillAddsMinorFeatures(int quantity)
        {
            selectedContents.MinorFeatureQuantity = "minor roll";
            selectedContents.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("minor roll", 2);
            mockDice.SetUpRoll("major roll", quantity);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo(["minor feature", "minor feature"]));
        }

        [Test]
        public void Generate_DuplicateFeatures_KeepsEveryFeature()
        {
            selectedContents.MinorFeatureQuantity = "minor roll";
            selectedContents.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("minor roll", 90210);
            mockDice.SetUpRoll("major roll", 42);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous.Count(), Is.EqualTo(90252));
            Assert.That(contents.Miscellaneous.Count(m => m == "minor feature"), Is.EqualTo(90210));
            Assert.That(contents.Miscellaneous.Count(m => m == "major feature"), Is.EqualTo(42));
        }

        [Test]
        public void Generate_CalledTwice_RollsTheQuantitiesAgain()
        {
            selectedContents.MinorFeatureQuantity = "minor roll";
            mockDice.SetUpRollSequence("minor roll", 1, 3);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");

            var first = contentsGenerator.Generate(9266);
            var second = contentsGenerator.Generate(9266);

            Assert.That(first.Miscellaneous.Count(), Is.EqualTo(1));
            Assert.That(second.Miscellaneous.Count(), Is.EqualTo(3));
        }

        [Test]
        public void Generate_TreasureWithoutContainerOrConcealment_ReturnsUncontainedTreasure()
        {
            SetUpTreasure(string.Empty, string.Empty);

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo([ContentsTypeConstants.Treasure]));

            var treasure = contents.Treasures.Single();
            Assert.That(treasure.Treasure, Is.EqualTo(generatedTreasure));
            Assert.That(treasure.Container, Is.Empty);
            Assert.That(treasure.Concealment, Is.Empty);
        }

        [Test]
        public void Generate_TreasureWithContainer_ReturnsContainedTreasure()
        {
            SetUpTreasure("container", string.Empty);

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo([ContentsTypeConstants.Treasure]));

            var treasure = contents.Treasures.Single();
            Assert.That(treasure.Treasure, Is.EqualTo(generatedTreasure));
            Assert.That(treasure.Container, Is.EqualTo("container"));
            Assert.That(treasure.Concealment, Is.Empty);
        }

        [Test]
        public void Generate_TreasureWithConcealment_ReturnsHiddenTreasure()
        {
            SetUpTreasure(string.Empty, "peek-a-boo");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo([ContentsTypeConstants.Treasure]));

            var treasure = contents.Treasures.Single();
            Assert.That(treasure.Treasure, Is.EqualTo(generatedTreasure));
            Assert.That(treasure.Container, Is.Empty);
            Assert.That(treasure.Concealment, Is.EqualTo("peek-a-boo"));
        }

        [Test]
        public void Generate_TreasureWithContainerAndConcealment_ReturnsHiddenContainedTreasure()
        {
            SetUpTreasure("container", "peek-a-boo");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo([ContentsTypeConstants.Treasure]));

            var treasure = contents.Treasures.Single();
            Assert.That(treasure.Treasure, Is.EqualTo(generatedTreasure));
            Assert.That(treasure.Container, Is.EqualTo("container"));
            Assert.That(treasure.Concealment, Is.EqualTo("peek-a-boo"));
        }

        [Test]
        public void Generate_NoTreasure_ReturnsNoTreasure()
        {
            selectedContents.Contents = [ContentsTypeConstants.Encounter, ContentsTypeConstants.Trap];

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Treasures, Is.Empty);
            mockTreasureGenerator.Verify(g => g.GenerateAtLevel(It.IsAny<int>()), Times.Never);
        }
    }
}
