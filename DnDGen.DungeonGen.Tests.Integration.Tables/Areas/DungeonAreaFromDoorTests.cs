using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using Ninject;
using NUnit.Framework;
using System;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class DungeonAreaFromDoorTests : AreaPercentileTests
    {
        [Inject]
        internal AreaGeneratorFactory AreaGeneratorFactory { get; set; }

        protected override string tableName
        {
            get
            {
                return TableNameConstants.DungeonAreaFromDoor;
            }
        }

        [Test]
        public override void TableIsComplete()
        {
            AssertTableIsComplete();
        }

        [TestCase(1, 20, SidePassageConstants.ParallelPassage, new string[0], new string[0], 30, 1)]
        [TestCase(21, 40, AreaTypeConstants.Hall, new[] { "Straight ahead" }, new string[0], 30, 0)]
        [TestCase(41, 45, AreaTypeConstants.Hall, new[] { "45 degrees left" }, new string[0], 30, 0)]
        [TestCase(46, 50, AreaTypeConstants.Hall, new[] { "45 degrees right" }, new string[0], 30, 0)]
        [TestCase(51, 90, AreaTypeConstants.Room, new string[0], new string[0], 0, 1)]
        [TestCase(91, 100, AreaTypeConstants.Chamber, new string[0], new string[0], 0, 1)]
        public void AreaPercentile(int lower, int upper, string areaType, string[] descriptions, string[] contents, int length, int width)
        {
            AssertAreaPercentile(lower, upper, areaType, descriptions, contents, length, width);

            var expectedWidth = Convert.ToInt32(AreaGeneratorFactory.HasSpecificGenerator(areaType));
            Assert.That(width, Is.EqualTo(expectedWidth));
        }
    }
}
