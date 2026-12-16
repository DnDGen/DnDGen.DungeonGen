using DnDGen.DungeonGen.Generators.AreaGenerators;

namespace DnDGen.DungeonGen.Generators.Factories
{
    internal interface IAreaGeneratorFactory
    {
        bool HasSpecificGenerator(string areaType);
        IAreaGenerator Build(string areaType);
    }
}
