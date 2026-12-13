using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class ContentsPercentileTests : PercentileTests
    {
        protected void AssertContentsPercentile(int lower, int upper, string[] contents)
        {
            var selection = new ContentsDataSelection { Contents = contents };

            var percentileContents = DataHelper.Parse(selection);
            Percentile(lower, upper, percentileContents);
        }
    }
}
