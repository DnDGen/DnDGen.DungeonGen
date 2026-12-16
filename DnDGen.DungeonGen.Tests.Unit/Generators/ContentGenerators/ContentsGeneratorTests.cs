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
    public class ContentsGeneratorTests
    {
        private IContentsGenerator contentsGenerator;
        private Mock<IPercentileDataSelector<AreaContentsDataSelection>> mockContentsSelector;
        private AreaContentsDataSelection selectedContents;
        private Mock<IPercentileDataSelector<FeatureQuantityDataSelection>> mockFeatureQuantitySelector;
        private FeatureQuantityDataSelection selectedFeatureQuantities;
        private Mock<Dice> mockDice;
        private Mock<IPercentileSelector> mockPercentileSelector;
        private Mock<ITreasureGenerator> mockTreasureGenerator;
        private Mock<JustInTimeFactory> mockJustInTimeFactory;

        [SetUp]
        public void Setup()
        {
            mockContentsSelector = new Mock<IPercentileDataSelector<AreaContentsDataSelection>>();
            mockFeatureQuantitySelector = new Mock<IPercentileDataSelector<FeatureQuantityDataSelection>>();
            mockDice = new Mock<Dice>();
            mockPercentileSelector = new Mock<IPercentileSelector>();
            mockTreasureGenerator = new Mock<ITreasureGenerator>();
            mockJustInTimeFactory = new Mock<JustInTimeFactory>();
            contentsGenerator = new ContentsGenerator(mockContentsSelector.Object, mockFeatureQuantitySelector.Object, mockDice.Object, mockPercentileSelector.Object, mockJustInTimeFactory.Object);
            selectedContents = new AreaContentsDataSelection();
            selectedFeatureQuantities = new FeatureQuantityDataSelection();

            mockContentsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Contents)).Returns(selectedContents);
            mockFeatureQuantitySelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.FeatureQuantities)).Returns(selectedFeatureQuantities);
            mockJustInTimeFactory.Setup(f => f.Build<ITreasureGenerator>()).Returns(mockTreasureGenerator.Object);
            mockDice.SetUpRoll("0", 0);
        }

        private void SetUpFeatureQuantities(int minorFeatureQuantity, int majorFeatureQuantity)
        {
            selectedContents.HasFeatures = true;
            selectedFeatureQuantities.MinorFeatureQuantity = "minor roll";
            selectedFeatureQuantities.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("minor roll", minorFeatureQuantity);
            mockDice.SetUpRoll("major roll", majorFeatureQuantity);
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
            SetUpFeatureQuantities(600, 0);
            SetUpNumberedFeatures(TableNameConstants.MinorFeatures, "minor feature");

            var contents = contentsGenerator.Generate(9266);

            var expected = Enumerable.Range(1, 600).Select(i => $"minor feature {i}");
            Assert.That(contents.Miscellaneous, Is.EqualTo(expected));
        }

        [Test]
        public void Generate_MajorFeatureQuantity_AddsThatManyMajorFeatures()
        {
            SetUpFeatureQuantities(0, 42);
            SetUpNumberedFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            var expected = Enumerable.Range(1, 42).Select(i => $"major feature {i}");
            Assert.That(contents.Miscellaneous, Is.EqualTo(expected));
        }

        [Test]
        public void Generate_MinorAndMajorFeatureQuantities_AddsMinorThenMajorFeatures()
        {
            SetUpFeatureQuantities(600, 42);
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
            SetUpFeatureQuantities(1, 1);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo(["stuff", "minor feature", "major feature"]));
        }

        [Test]
        public void Generate_RowWithoutFeatures_AddsNoFeatures()
        {
            selectedContents.HasFeatures = false;
            selectedFeatureQuantities.MinorFeatureQuantity = "minor roll";
            selectedFeatureQuantities.MajorFeatureQuantity = "major roll";
            mockDice.SetUpRoll("minor roll", 2);
            mockDice.SetUpRoll("major roll", 2);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.IsEmpty, Is.True);
            mockFeatureQuantitySelector.Verify(s => s.SelectFrom(Config.Name, TableNameConstants.FeatureQuantities), Times.Never);
        }

        [Test]
        public void Generate_CalledTwice_SelectsAndRollsBothFeatureQuantitiesAgain()
        {
            selectedContents.HasFeatures = true;
            var firstQuantities = new FeatureQuantityDataSelection { MinorFeatureQuantity = "first minor roll", MajorFeatureQuantity = "first major roll" };
            var secondQuantities = new FeatureQuantityDataSelection { MinorFeatureQuantity = "second minor roll", MajorFeatureQuantity = "second major roll" };
            mockFeatureQuantitySelector.SetupSequence(s => s.SelectFrom(Config.Name, TableNameConstants.FeatureQuantities)).Returns(firstQuantities).Returns(secondQuantities);
            mockDice.SetUpRoll("first minor roll", 1);
            mockDice.SetUpRoll("first major roll", 2);
            mockDice.SetUpRoll("second minor roll", 3);
            mockDice.SetUpRoll("second major roll", 4);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var first = contentsGenerator.Generate(9266);
            var second = contentsGenerator.Generate(9266);

            Assert.That(first.Miscellaneous.Count(m => m == "minor feature"), Is.EqualTo(1));
            Assert.That(first.Miscellaneous.Count(m => m == "major feature"), Is.EqualTo(2));
            Assert.That(second.Miscellaneous.Count(m => m == "minor feature"), Is.EqualTo(3));
            Assert.That(second.Miscellaneous.Count(m => m == "major feature"), Is.EqualTo(4));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-9266)]
        public void Generate_MinorFeatureQuantityOfZeroOrLess_AddsNoMinorFeaturesAndStillAddsMajorFeatures(int quantity)
        {
            SetUpFeatureQuantities(quantity, 2);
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
            SetUpFeatureQuantities(2, quantity);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous, Is.EqualTo(["minor feature", "minor feature"]));
        }

        [Test]
        public void Generate_DuplicateFeatures_KeepsEveryFeature()
        {
            SetUpFeatureQuantities(90210, 42);
            SetUpFeatures(TableNameConstants.MinorFeatures, "minor feature");
            SetUpFeatures(TableNameConstants.MajorFeatures, "major feature");

            var contents = contentsGenerator.Generate(9266);

            Assert.That(contents.Miscellaneous.Count(), Is.EqualTo(90252));
            Assert.That(contents.Miscellaneous.Count(m => m == "minor feature"), Is.EqualTo(90210));
            Assert.That(contents.Miscellaneous.Count(m => m == "major feature"), Is.EqualTo(42));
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
