using System;
using System.IO;
using System.Linq;

static class MapLoader
{
    public static char[,] LoadFromFile(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Map file not found", path);
        var lines = File.ReadAllLines(path).Where(l => l != null).ToArray();
        int h = lines.Length;
        int w = lines.Any() ? lines.Max(l => l.Length) : 0;
        var map = new char[h, w];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                map[y, x] = x < lines[y].Length ? lines[y][x] : '.';
            }
        }
        return map;
    }
}
