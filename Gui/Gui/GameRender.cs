using System.Collections.Generic;
using System.Drawing;
using GameEngine;

namespace Gui
{
    public interface IRenderer
    {
        void Draw(Graphics g, Map map, Player player, bool isPreview);
    }

    public class GameRenderer : IRenderer
    {
        public Dictionary<char, Image> TileSet { get; private set; } = new Dictionary<char, Image>();

        public int CellSize { get; private set; } = 50;

        public IEnumerable<Point> GetMapCells(Map map)
        {
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    yield return new Point(x, y);
        }

        public void Draw(Graphics g, Map map, Player player, bool isPreview)
        {
            if (map == null) return;

            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

            foreach (Point p in GetMapCells(map))
            {
                char symbol = map[p.Y, p.X];
                int drawX = p.X * CellSize;
                int drawY = p.Y * CellSize;

                g.DrawImage(TileSet['.'], drawX, drawY, CellSize, CellSize);

                if (isPreview && (symbol == '@' || symbol == 'X' || symbol == 'Z'))
                    continue;

                if (TileSet.ContainsKey(symbol) && symbol != '.')
                {
                    g.DrawImage(TileSet[symbol], drawX, drawY, CellSize, CellSize);
                }
            }
        }
    }
}