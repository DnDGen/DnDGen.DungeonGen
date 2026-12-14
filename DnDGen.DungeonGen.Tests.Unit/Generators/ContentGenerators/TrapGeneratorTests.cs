using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.ContentGenerators;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Selectors.Percentiles;
using Moq;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Unit.Generators.ContentGenerators
{
    [TestFixture]
    public class TrapGeneratorTests
    {
        private ITrapGenerator trapGenerator;
        private Mock<IPercentileDataSelector<TrapDataSelection>> mockTrapSelector;
        private TrapDataSelection selectedLowLevelTrap;
        private TrapDataSelection selectedMidLevelTrap;
        private TrapDataSelection selectedHighLevelTrap;

        [SetUp]
        public void Setup()
        {
            mockTrapSelector = new Mock<IPercentileDataSelector<TrapDataSelection>>();
            trapGenerator = new TrapGenerator(mockTrapSelector.Object);
            selectedLowLevelTrap = new TrapDataSelection { Name = "low trap", Descriptions = ["low description"], ChallengeRating = 1, SearchDC = 2, DisableDeviceDC = 3 };
            selectedMidLevelTrap = new TrapDataSelection { Name = "mid trap", Descriptions = ["mid description"], ChallengeRating = 4, SearchDC = 5, DisableDeviceDC = 6 };
            selectedHighLevelTrap = new TrapDataSelection { Name = "high trap", Descriptions = ["high description"], ChallengeRating = 7, SearchDC = 8, DisableDeviceDC = 9 };

            mockTrapSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.LowLevelTraps)).Returns(selectedLowLevelTrap);
            mockTrapSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.MidLevelTraps)).Returns(selectedMidLevelTrap);
            mockTrapSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.HighLevelTraps)).Returns(selectedHighLevelTrap);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        public void Generate_PartyLevelOfSixOrLess_ReturnsLowLevelTrap(int partyLevel)
        {
            selectedLowLevelTrap.Name = "trap of trappiness";
            selectedLowLevelTrap.ChallengeRating = 2;
            selectedLowLevelTrap.SearchDC = 42;
            selectedLowLevelTrap.DisableDeviceDC = 600;
            selectedLowLevelTrap.Descriptions = ["this trap will trap you", "forEVA"];

            var trap = trapGenerator.Generate(partyLevel);
            Assert.That(trap.Name, Is.EqualTo("trap of trappiness"));
            Assert.That(trap.ChallengeRating, Is.EqualTo(2));
            Assert.That(trap.SearchDC, Is.EqualTo(42));
            Assert.That(trap.DisableDeviceDC, Is.EqualTo(600));
            Assert.That(trap.Descriptions, Is.EqualTo(["this trap will trap you", "forEVA"]));
        }

        [TestCase(7)]
        [TestCase(8)]
        [TestCase(9)]
        [TestCase(10)]
        [TestCase(11)]
        [TestCase(12)]
        public void Generate_PartyLevelFromSevenToTwelve_ReturnsMidLevelTrap(int partyLevel)
        {
            selectedMidLevelTrap.Name = "trap of midlevelness";
            selectedMidLevelTrap.ChallengeRating = 5;
            selectedMidLevelTrap.SearchDC = 1337;
            selectedMidLevelTrap.DisableDeviceDC = 9266;
            selectedMidLevelTrap.Descriptions = ["this trap will trap you in the middle", "for a while"];

            var trap = trapGenerator.Generate(partyLevel);
            Assert.That(trap.Name, Is.EqualTo("trap of midlevelness"));
            Assert.That(trap.ChallengeRating, Is.EqualTo(5));
            Assert.That(trap.SearchDC, Is.EqualTo(1337));
            Assert.That(trap.DisableDeviceDC, Is.EqualTo(9266));
            Assert.That(trap.Descriptions, Is.EqualTo(["this trap will trap you in the middle", "for a while"]));
        }

        [TestCase(13)]
        [TestCase(14)]
        [TestCase(15)]
        [TestCase(16)]
        [TestCase(17)]
        [TestCase(18)]
        [TestCase(19)]
        [TestCase(20)]
        public void Generate_PartyLevelAboveTwelve_ReturnsHighLevelTrap(int partyLevel)
        {
            selectedHighLevelTrap.Name = "trap of highness";
            selectedHighLevelTrap.ChallengeRating = 10;
            selectedHighLevelTrap.SearchDC = 90210;
            selectedHighLevelTrap.DisableDeviceDC = 8245;
            selectedHighLevelTrap.Descriptions = ["this trap will trap you at the top", "forEVA and EVA"];

            var trap = trapGenerator.Generate(partyLevel);
            Assert.That(trap.Name, Is.EqualTo("trap of highness"));
            Assert.That(trap.ChallengeRating, Is.EqualTo(10));
            Assert.That(trap.SearchDC, Is.EqualTo(90210));
            Assert.That(trap.DisableDeviceDC, Is.EqualTo(8245));
            Assert.That(trap.Descriptions, Is.EqualTo(["this trap will trap you at the top", "forEVA and EVA"]));
        }
    }
}
