using System;
using System.Collections.Generic;

namespace GameEngine
{
    public class Player
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int DX { get; set; } = 0;
        public int DY { get; set; } = -1;
        public DateTime FreezeEndTime { get; set; } = DateTime.MinValue;
        public DateTime BoomEndTime { get; set; } = DateTime.MinValue;

        public Player(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool Move(Map map, int dx, int dy, int freezeDur, int boomDur, out string message, out string deathReason)
        {
            message = "";
            deathReason = "";
            int nextX = X + dx;
            int nextY = Y + dy;
            DX = dx; DY = dy;

            char nextTile = map[nextY, nextX];

            if (nextTile == '&') { deathReason = "YOU RAN INTO THE SPIKES!"; return true; }
            if (nextTile == 'X') { deathReason = "YOU RAN INTO AN ENEMY!"; return true; }

            bool hasFreeze = FreezeEndTime > DateTime.Now;
            bool hasBoom = BoomEndTime > DateTime.Now;

            if (nextTile == '#' || nextTile == '=') return false;
            if (nextTile == '^' && hasBoom) return false;
            if (nextTile == '>' && hasFreeze) return false;

            if (nextTile == '^')
            {
                FreezeEndTime = DateTime.Now.AddSeconds(freezeDur);
                map[nextY, nextX] = '.';
                message = $"Freeze Ammo Acquired ({freezeDur}s)!";
            }
            else if (nextTile == '>')
            {
                BoomEndTime = DateTime.Now.AddSeconds(boomDur);
                map[nextY, nextX] = '.';
                message = $"Boomshoot Ammo Acquired ({boomDur}s)!";
            }

            X = nextX;
            Y = nextY;
            return false;
        }

        public void Shoot(Map map, List<Enemy> enemiesList, int currentSpikeLine, out string message)
        {
            message = "";
            int bx = X + DX;
            int by = Y + DY;
            bool freezeMode = FreezeEndTime > DateTime.Now;
            bool boomMode = BoomEndTime > DateTime.Now;

            while (by >= 0 && by < map.Height && bx >= 0 && bx < map.Width)
            {
                if (map[by, bx] == '#' || map[by, bx] == '&') break;

                if (map[by, bx] == 'X')
                {
                    var enemy = enemiesList.Find(e => e.X == bx && e.Y == by);
                    if (freezeMode)
                    {
                        if (enemy != null) { enemy.UnfreezeTime = DateTime.Now.AddSeconds(5); map[by, bx] = 'Z'; }
                        message = "Enemy frozen!";
                    }
                    else
                    {
                        map[by, bx] = '.';
                        if (enemy != null) enemiesList.Remove(enemy);
                        message = "Enemy destroyed!";
                    }
                    break;
                }
                else if (map[by, bx] == 'Z')
                {
                    map[by, bx] = '.';
                    var enemy = enemiesList.Find(e => e.X == bx && e.Y == by);
                    if (enemy != null) enemiesList.Remove(enemy);
                    message = "Shattered frozen enemy!";
                    break;
                }

                if (map[by, bx] == '=')
                {
                    if (boomMode) { map[by, bx] = '.'; message = "Wall destroyed!"; }
                    break;
                }
                bx += DX;
                by += DY;
            }
        }
    }
}