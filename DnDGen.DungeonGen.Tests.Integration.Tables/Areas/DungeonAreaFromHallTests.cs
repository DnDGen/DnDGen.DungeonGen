using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using Ninject;
using NUnit.Framework;
using System;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromHallTests : AreaPercentileTests
    {
        [Inject]
        internal AreaGeneratorFactory AreaGeneratorFactory { get; set; }

        protected override string tableName
        {
            get
            {
                return TableNameConstants.DungeonAreaFromHall;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 10, AreaTypeConstants.Hall, new string[0], new string[0], 30, 0)]
        [TestCase(26, 50, AreaTypeConstants.SidePassage, new string[0], new string[0], 30, 1)]
        [TestCase(51, 65, AreaTypeConstants.Turn, new string[0], new string[0], 30, 1)]
        [TestCase(66, 80, AreaTypeConstants.Chamber, new string[0], new string[0], 0, 1)]
        [TestCase(81, 85, AreaTypeConstants.Stairs, new string[0], new string[0], 0, 1)]
        [TestCase(86, 90, AreaTypeConstants.DeadEnd, new[] { "Check for secret doors along already mapped walls" }, new string[0], 0, 0)]
        [TestCase(91, 95, AreaTypeConstants.General, new string[0], new[] { ContentsTypeConstants.Trap }, 0, 0)]
        [TestCase(96, 100, AreaTypeConstants.General, new string[0], new[] { ContentsTypeConstants.Encounter }, 0, 0)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);

            var expectedWidth = Convert.ToInt32(AreaGeneratorFactory.HasSpecificGenerator(areaType));
            Assert.That(width, Is.EqualTo(expectedWidth));
        }

        [TestCase(11, 25, AreaTypeConstants.Door, new string[0], new string[0], 0, "1d3")]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, string width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);
        }
    }
}
