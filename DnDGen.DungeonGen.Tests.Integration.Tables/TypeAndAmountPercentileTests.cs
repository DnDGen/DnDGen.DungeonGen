using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Models;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class TypeAndAmountPercentileTests : PercentileTests
    {
        protected void AssertTypeAndAmountPercentile(int lower, int upper, string type, string roll)
        {
            var selection = new TypeAndAmountDataSelection { Type = type, Roll = roll };

            var percentileContents = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, percentileContents);
        }
    }
}
