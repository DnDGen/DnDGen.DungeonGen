namespace DnDGen.DungeonGen.Selectors
{
    internal interface IDungeonAreaSelector
    {
        AreaQuantity SelectFrom(string tableName);
    }
}
