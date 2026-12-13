using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;

namespace DnDGen.DungeonGen.Selectors
{
    internal interface IAreaDataMapper
    {
        Area Map(AreaDataSelection selection);
    }
}
