using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Tables;
using DnDGen.Infrastructure.Mappers.Percentiles;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.DungeonGen.Tests.Integration.Tables.Areas.Rooms
{
    [TestFixture]
    public class LakeContentsTests : CollectionTests
    {
        //INFO: Source: AD&D 1st edition DMG, Appendix A, Table VIII.B: Lakes (p. 172), including its footnotes: monsters come from the encounter matrix, and an enchanted lake leads to another dimension, a special temple, or a special map.
        protected override string tableName => TableNameConstants.LakeContents;

        [Test]
        public void LakeContents_Names_AreComplete()
        {
            var percentileMapper = GetNewInstanceOf<PercentileMapper>();
            var lakes = percentileMapper.Map(Config.Name, TableNameConstants.Lakes);

            AssertNamesAreComplete(lakes.Values.Distinct());
        }

        [TestCase("None")]
        [TestCase("Lake", ContentsTypeConstants.Lake)]
        [TestCase("Lake and encounter", ContentsTypeConstants.Lake, ContentsTypeConstants.Encounter)]
        [TestCase("Enchanted lake", "Enchanted lake leading to different dimension, special temple, or map")]
        [TestCase("Enchanted lake and encounter", "Enchanted lake leading to different dimension, special temple, or map", ContentsTypeConstants.Encounter)]
        public void LakeContents_Name_ContainsEntries(string name, params string[] entries) => AssertOrderedCollection(name, entries);
    }
}
