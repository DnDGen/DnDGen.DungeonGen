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

        public abstract void EntriesAreComplete();

        protected void AssertNamesAreComplete(IEnumerable<string> entries)
        {
            Assert.That(entries, Is.Unique);
            Assert.That(table.Keys, Is.Unique);
            Assert.That(table.Keys, Is.EquivalentTo(entries));
        }

        protected void AssertOrderedCollection(string entry, params string[] items)
        {
            Assert.That(table, Contains.Key(entry));
            Assert.That(table[entry], Is.EqualTo(items));
        }
    }
}
