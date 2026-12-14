using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.Infrastructure.Helpers;
using NUnit.Framework;

namespace DnDGen.DungeonGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class AreaPercentileTests : PercentileTests
    {
        protected void AssertAreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length.ToString(), width.ToString());

        protected void AssertAreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, string width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length.ToString(), width);

        protected void AssertAreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, string length, int width)
            => AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width.ToString());

        protected void AssertAreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, string length, string width)
        {
            var selection = new AreaDataSelection
            {
                Type = areaType,
                Descriptions = descriptions,
                Contents = contents,
                Length = length,
                Width = width,
            };

            var percentileContents = DataHelper.Parse(selection);
            AssertPercentile(lower, upper, percentileContents);
        }
    }
}
