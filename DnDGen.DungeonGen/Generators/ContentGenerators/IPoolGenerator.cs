using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Generators;

namespace DnDGen.DungeonGen.Generators
{
    internal interface IPoolGenerator
    {
        Pool Generate(EncounterSpecifications environment);
    }
}
