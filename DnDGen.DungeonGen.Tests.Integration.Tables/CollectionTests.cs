using DnDGen.Infrastructure.Mappers.Collections;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.DungeonGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class CollectionTests : TableTests
    {
        internal CollectionMapper collectionMapper;
        protected Dictionary<string, IEnumerable<string>> table;

        [SetUp]
        public void CollectionSetup()
        {
            collectionMapper = GetNewInstanceOf<CollectionMapper>();
            table = collectionMapper.Map(Config.Name, tableName);
        }

        protected void AssertNamesAreComplete(IEnumerable<string> names)
        {
            Assert.That(names, Is.Unique);
            Assert.That(table.Keys, Is.Unique);
            Assert.That(table.Keys, Is.EquivalentTo(names));
        }

        protected void AssertOrderedCollection(string name, params string[] entries)
        {
            Assert.That(table, Contains.Key(name));
            Assert.That(table[name], Is.EqualTo(entries));
        }
    }
}
