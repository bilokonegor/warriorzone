namespace GameEngine
{
    public class Enemy : GameObject
    {
        public override char Symbol => UnfreezeTime > DateTime.Now ? 'Z' : 'X';
        public int X { get; set; }
        public int Y { get; set; }
        public DateTime UnfreezeTime { get; set; }

        public Enemy(int x, int y)
        {
            X = x;
            Y = y;
            UnfreezeTime = DateTime.MinValue;
        }

        public void MoveEnemy(Map map, Player target, List<Enemy> allEnemies)
        {
            if (UnfreezeTime > DateTime.Now) return;

            int[,] dist = GetDistanceMap(map, target.X, target.Y, allEnemies);
            int[] dx = { 0, 0, 1, -1 };
            int[] dy = { 1, -1, 0, 0 };

            int bestX = X;
            int bestY = Y;
            int minDist = int.MaxValue;

            for (int i = 0; i < 4; i++)
            {
                int nx = X + dx[i];
                int ny = Y + dy[i];

                if (ny >= 0 && ny < map.Height && nx >= 0 && nx < map.Width)
                {
                    if (dist[ny, nx] < minDist && !allEnemies.Any(e => e.X == nx && e.Y == ny))
                    {
                        minDist = dist[ny, nx];
                        bestX = nx;
                        bestY = ny;
                    }
                }
            }
            if (bestX != X || bestY != Y)
            {
                map.SetTile(X, Y, new EmptySpace());
                X = bestX;
                Y = bestY;
                map.SetTile(X, Y, this);
            }
        }

        private int[,] GetDistanceMap(Map map, int targetX, int targetY, List<Enemy> enemies)
        {
            int[,] distances = new int[map.Height, map.Width];
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    distances[y, x] = int.MaxValue;

            Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
            distances[targetY, targetX] = 0;
            queue.Enqueue((targetX, targetY));

            int[] dx = { 0, 0, 1, -1 };
            int[] dy = { 1, -1, 0, 0 };

            int enemiesToFind = enemies.Count;
            int enemiesFound = 0;

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (enemies.Any(e => e.X == current.x && e.Y == current.y))
                {
                    enemiesFound++;
                    if (enemiesFound >= enemiesToFind) break;
                }

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.x + dx[i];
                    int ny = current.y + dy[i];

                    if (ny >= 0 && ny < map.Height && nx >= 0 && nx < map.Width)
                    {
                        GameObject tile = map.GetTile(nx, ny);
                        if (distances[ny, nx] == int.MaxValue && (tile is EmptySpace || tile is Enemy))
                        {
                            distances[ny, nx] = distances[current.y, current.x] + 1;
                            queue.Enqueue((nx, ny));
                        }
                    }
                }
            }
            return distances;
        }
    }
}