using DnDGen.RollGen;
using Moq;

namespace DnDGen.DungeonGen.Tests.Unit
{
    internal static class DiceMockExtensions
    {
        public static void SetUpRoll(this Mock<Dice> mockDice, string roll, int result)
            => mockDice.Setup(d => d.Roll(roll).AsSum<int>()).Returns(result);

        public static void SetUpRollSequence(this Mock<Dice> mockDice, string roll, params int[] results)
        {
            var sequence = mockDice.SetupSequence(d => d.Roll(roll).AsSum<int>());

            foreach (var result in results)
                sequence.Returns(result);
        }
    }
}
