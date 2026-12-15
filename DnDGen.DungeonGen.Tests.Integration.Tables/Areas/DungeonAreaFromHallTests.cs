using DnDGen.DungeonGen.Tables;
using DnDGen.RollGen;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromHallTests : TypeAndAmountPercentileTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table I: Periodic Check (p. 170). The book rolls a d20; the results are converted to percentiles (each d20 result is 5%).
        //INFO: After a door, the book checks this table again (Table II, footnote *), and each check has a 3 in 20 chance of another door, up to one door per wall (3 doors). The door quantity roll reproduces those odds in one roll: 1 door 85%, 2 doors 12.75%, 3 doors 2.25%.
        //INFO: Each "min(1,max(0,1d20-17))" is 1 on a 18-20 (3 in 20) and 0 otherwise. It is a second door, then, only if that comes up, a third.
        private const string DoorQuantityRoll = "1+min(1,max(0,1d20-17))*(1+min(1,max(0,1d20-17)))";
        private const int MaxDoors = 3;
        //INFO: 1,000,000 iterations is what DnDGen.Stress treats as complete confidence (StressorOptions.DefaultConfidenceIterations). At that size, two independent estimates of 85% differ by about 0.05 percentage points from chance alone, so the tolerance is 0.25 (about five standard deviations).
        private const int Iterations = 1_000_000;
        private const double PercentageTolerance = 0.25;

        protected override string tableName => TableNameConstants.DungeonAreaFromHall;

        [Test]
        public void DungeonAreaFromHall_Percentiles_AreComplete() => AssertTableIsComplete();

        [TestCase(1, 10, "Hall", "1")]
        [TestCase(11, 25, "Door", DoorQuantityRoll)]
        [TestCase(26, 50, "Side passage", "1")]
        [TestCase(51, 65, "Turn", "1")]
        [TestCase(66, 80, "Chamber", "1")]
        [TestCase(81, 85, "Stairs", "1")]
        [TestCase(86, 90, "Dead end", "1")]
        [TestCase(91, 95, "General, trap", "1")]
        [TestCase(96, 100, "General, encounter", "1")]
        public void DungeonAreaFromHall_Percentile_ReturnsDescriptorAndQuantity(int lower, int upper, string descriptor, string roll)
            => AssertTypeAndAmountPercentile(lower, upper, descriptor, roll);

        [Test]
        public void DungeonAreaFromHall_DoorQuantity_MatchesTheRepeatedPeriodicCheck()
        {
            var dice = GetNewInstanceOf<Dice>();
            var random = new Random();
            var expected = new Dictionary<int, int>();
            var actual = new Dictionary<int, int>();

            for (var i = 0; i < Iterations; i++)
            {
                var checkedDoors = RollDoorsByRepeatingTheCheck(random);
                expected[checkedDoors] = expected.GetValueOrDefault(checkedDoors) + 1;

                var rolledDoors = dice.Roll(DoorQuantityRoll).AsSum<int>();
                actual[rolledDoors] = actual.GetValueOrDefault(rolledDoors) + 1;
            }

            Assert.That(actual.Keys, Is.SubsetOf(Enumerable.Range(1, MaxDoors)));

            for (var doors = 1; doors <= MaxDoors; doors++)
            {
                var expectedPercentage = 100.0 * expected.GetValueOrDefault(doors) / Iterations;
                var actualPercentage = 100.0 * actual.GetValueOrDefault(doors) / Iterations;

                Assert.That(actualPercentage, Is.EqualTo(expectedPercentage).Within(PercentageTolerance), $"{doors} doors");
            }
        }

        private static int RollDoorsByRepeatingTheCheck(Random random)
        {
            var doors = 1;

            while (doors < MaxDoors && random.Next(1, 21) <= 3)
                doors++;

            return doors;
        }
    }
}
