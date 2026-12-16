using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class TrapPercentileTests : PercentileTests
    {
        protected void AssertTrapPercentile(int lower, int upper, string name, string[] descriptions, int challengeRating, int searchDC, int disableDeviceDC)
        {
            var selection = new TrapDataSelection
            {
                Name = name,
                Descriptions = descriptions,
                ChallengeRating = challengeRating,
                SearchDC = searchDC,
                DisableDeviceDC = disableDeviceDC,
            };

            var percentileContents = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, percentileContents);
        }
    }
}
