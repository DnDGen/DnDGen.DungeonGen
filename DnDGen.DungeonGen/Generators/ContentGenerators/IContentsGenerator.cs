using DnDGen.DungeonGen.Models;

namespace DnDGen.DungeonGen.Generators.ContentGenerators
{
    internal interface IContentsGenerator
    {
        Contents Generate(int partyLevel);
    }
}
