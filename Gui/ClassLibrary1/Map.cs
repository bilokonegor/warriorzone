using System.IO;

    namespace GameEngine
    {
        public class Map
        {
            public GameObject[,] Field { get; }
            public int Height { get; }
            public int Width { get; }

            public char this[int y, int x]
            {
                get => Field[y, x].Symbol;
                set => Field[y, x] = GameObjectFactory.Create(value);
            }

            public Map(string filePath)
            {
                string[] lines = File.ReadAllLines(filePath);
                Height = lines.Length;
                Width = lines[0].Length;
                Field = new GameObject[Height, Width];
                for (int y = 0; y < Height; y++)
                    for (int x = 0; x < Width; x++)
                        Field[y, x] = GameObjectFactory.Create(lines[y][x]);
            }
        }
    }
