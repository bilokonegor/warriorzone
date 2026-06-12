using System;
using System.Collections.Generic;
using System.Linq;

namespace GameEngine
{
    public class Enemy
    {
        public int X { get; set; }
        public int Y { get; set; }
        public DateTime UnfreezeTime { get; set; }

        public Enemy(int x, int y)
        {
            X = x;
            Y = y;
            UnfreezeTime = DateTime.MinValue;
        }
        public static void MoveEnemies(Map map, int pX, int pY, List<Enemy> enemies)
        {
            int[,] dist = GetDistanceMap(map, pX, pY, enemies);
            int[] dx = { 0, 0, 1, -1 };
            int[] dy = { 1, -1, 0, 0 };

            foreach (var e in enemies)
            {
                if (e.UnfreezeTime > DateTime.Now) continue;
                if (map[e.Y, e.X] == 'Z') map[e.Y, e.X] = 'X';

                int bestX = e.X;
                int bestY = e.Y;
                int minDist = int.MaxValue;

                for (int i = 0; i < 4; i++)
                {
                    int nx = e.X + dx[i];
                    int ny = e.Y + dy[i];

                    if (ny >= 0 && ny < map.Height && nx >= 0 && nx < map.Width)
                    {
                        if (dist[ny, nx] != -1 && dist[ny, nx] < minDist && map[ny, nx] == '.' && !enemies.Any(other => other.X == nx && other.Y == ny))
                        {
                            minDist = dist[ny, nx];
                            bestX = nx;
                            bestY = ny;
                        }
                    }
                }

                if (bestX != e.X || bestY != e.Y)
                {
                    map[e.Y, e.X] = '.';
                    e.X = bestX;
                    e.Y = bestY;
                    map[e.Y, e.X] = 'X';
                }
            }
        }

        private static int[,] GetDistanceMap(Map map, int targetX, int targetY, List<Enemy> enemies)
        {
            int[,] distances = new int[map.Height, map.Width];
            for (int y = 0; y < map.Height; y++)
                for (int x = 0; x < map.Width; x++)
                    distances[y, x] = -1;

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
                        if (distances[ny, nx] == -1 && (map[ny, nx] == '.' || map[ny, nx] == '@' || map[ny, nx] == 'Z' || map[ny, nx] == 'X'))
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