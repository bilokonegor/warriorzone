namespace GameEngine
{
    public class Map
    {
        private GameObject[,] field;
        public int Height { get; }
        public int Width { get; }

        public GameObject GetTile(int x, int y)
        {
            return field[y, x];
        }

        public void SetTile(int x, int y, GameObject obj)
        {
            field[y, x] = obj;
        }

        public Map(string fileName) 
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string mapPath = Path.Combine(baseDir, "Maps", fileName);
            if (!File.Exists(mapPath))
            {
                mapPath = Path.Combine(baseDir, fileName);
            }

            string[] lines = File.ReadAllLines(mapPath);
            Height = lines.Length;
            Width = lines[0].Length;
            field = new GameObject[Height, Width];

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    field[y, x] = GameObjectFactory.Create(lines[y][x]);
                }
            }
        }
    }
}