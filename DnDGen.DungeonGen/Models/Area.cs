using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.RollGen;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.DungeonGen.Models
{
    public class Area
    {
        public string Type { get; set; }
        public int Length { get; set; }
        public int Width { get; set; }
        public int SquareFeet { get; set; }
        public IEnumerable<string> Descriptions { get; set; }
        public Contents Contents { get; set; }

        public Area()
        {
            Contents = new Contents();
            Descriptions = Enumerable.Empty<string>();
            Type = string.Empty;
        }

        internal void CalculateSquareFeet()
        {
            SquareFeet = Length > 0 && Width > 0 ? Length * Width : 0;
        }

        internal static Area From(AreaDataSelection selection, Dice dice)
        {
            var area = new Area
            {
                Type = selection.Type,
                Descriptions = selection.Descriptions,
                Length = dice.Roll(selection.Length).AsSum(),
                Width = dice.Roll(selection.Width).AsSum(),
            };

            area.CalculateSquareFeet();
            area.Contents.Miscellaneous = selection.Contents;

            return area;
        }
    }
}
