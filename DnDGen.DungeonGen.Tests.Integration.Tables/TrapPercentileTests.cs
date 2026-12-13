using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;
using System;

namespace DnDGen.DungeonGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class TrapPercentileTests : PercentileTests
    {
        public virtual void TrapPercentile(int lower, int upper, string name, string description, int challengeRating, int searchDC, int disableDeviceDC)
        {
            var selection = new TrapDataSelection
            {
                Name = name,
                Descriptions = description.Split('/', StringSplitOptions.RemoveEmptyEntries),
                ChallengeRating = challengeRating,
                SearchDC = searchDC,
                DisableDeviceDC = disableDeviceDC,
            };

            var percentileContents = DataHelper.Parse(selection);
            Percentile(lower, upper, percentileContents);
        }
    }
}
