using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Helpers;
using DnDGen.Infrastructure.Mappers.Percentiles;
using DnDGen.Infrastructure.Models;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas
{
    [TestFixture]
    public class AreaDescriptorsTests : CollectionTests
    {
        //INFO: Source: Derived from the areas named in AD&D 1st edition DMG, Appendix A, Table I: Periodic Check and Table II: Doors (p. 170): the hall, door, side passage, turn, chamber, room, stairs, and dead end results, with the width and length each is generated with.
        protected override string tableName => TableNameConstants.AreaDescriptors;

        [Test]
        public void AreaDescriptors_Names_AreComplete()
        {
            var percentileMapper = GetNewInstanceOf<PercentileMapper>();
            var doorRows = percentileMapper.Map(Config.Name, TableNameConstants.DungeonAreaFromDoor).Values;
            var hallRows = percentileMapper.Map(Config.Name, TableNameConstants.DungeonAreaFromHall).Values;

            var descriptors = doorRows
                .Concat(hallRows)
                .Select(DataHelper.Parse<TypeAndAmountDataSelection>)
                .Select(s => s.Type)
                .Distinct();

            AssertNamesAreComplete(descriptors);
        }

        [TestCase("Parallel passage", SidePassageConstants.ParallelPassage, new string[0], new string[0], "30")]
        [TestCase("Hall, straight ahead", AreaTypeConstants.Hall, new[] { DescriptionConstants.StraightAhead }, new string[0], "30")]
        [TestCase("Hall, 45 degrees left", AreaTypeConstants.Hall, new[] { "45 degrees left" }, new string[0], "30")]
        [TestCase("Hall, 45 degrees right", AreaTypeConstants.Hall, new[] { "45 degrees right" }, new string[0], "30")]
        [TestCase("Hall", AreaTypeConstants.Hall, new string[0], new string[0], "30")]
        [TestCase("Room", AreaTypeConstants.Room, new string[0], new string[0], "0")]
        [TestCase("Chamber", AreaTypeConstants.Chamber, new string[0], new string[0], "0")]
        [TestCase("Door", AreaTypeConstants.Door, new string[0], new string[0], "0")]
        [TestCase("Side passage", AreaTypeConstants.SidePassage, new string[0], new string[0], "30")]
        [TestCase("Turn", AreaTypeConstants.Turn, new string[0], new string[0], "30")]
        [TestCase("Stairs", AreaTypeConstants.Stairs, new string[0], new string[0], "0")]
        [TestCase("Dead end", AreaTypeConstants.DeadEnd, new[] { "Check for secret doors along already mapped walls" }, new string[0], "0")]
        [TestCase("General, trap", AreaTypeConstants.General, new string[0], new[] { ContentsTypeConstants.Trap }, "0")]
        [TestCase("General, encounter", AreaTypeConstants.General, new string[0], new[] { ContentsTypeConstants.Encounter }, "0")]
        public void AreaDescriptors_Name_ContainsArea(string descriptor, string type, string[] descriptions, string[] contents, string length)
        {
            var selection = new AreaDataSelection
            {
                Type = type,
                Descriptions = descriptions,
                Contents = contents,
                Length = length,
                Width = "0",
            };

            var raw = DataHelper.Parse(selection);
            AssertOrderedCollection(descriptor, raw);
        }
    }
}
