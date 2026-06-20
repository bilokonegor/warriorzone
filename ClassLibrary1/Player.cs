namespace GameEngine
{
    public class Player : GameObject
    {
        public override char Symbol => '@';
        public override void Draw() { }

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
            GameObject nextTile = map.GetTile(nextX, nextY);

            if (nextTile is SpikeObj) { deathReason = "YOU RAN INTO THE SPIKES!"; return true; }
            if (nextTile is Enemy enemy)
            {
                if (enemy.UnfreezeTime <= DateTime.Now)
                {
                    deathReason = "YOU RAN INTO AN ENEMY!";
                    return true;
                }
            }

            bool hasFreeze = FreezeEndTime > DateTime.Now;
            bool hasBoom = BoomEndTime > DateTime.Now;

            if (nextTile is Wall || nextTile is BreakableWall) return false;
            if (nextTile is FreezeAmmo && hasBoom) return false;
            if (nextTile is BoomAmmo && hasFreeze) return false;

            if (nextTile is FreezeAmmo)
            {
                FreezeEndTime = DateTime.Now.AddSeconds(freezeDur);
                map.SetTile(nextX, nextY, new EmptySpace());
                message = $"Freeze Ammo Acquired ({freezeDur}s)!";
            }
            else if (nextTile is BoomAmmo)
            {
                BoomEndTime = DateTime.Now.AddSeconds(boomDur);
                map.SetTile(nextX, nextY, new EmptySpace());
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
                GameObject tile = map.GetTile(bx, by);

                if (tile is Wall || tile is SpikeObj) break;

                if (tile is Enemy enemy)
                {
                    if (enemy.UnfreezeTime > DateTime.Now)
                    {
                        map.SetTile(bx, by, new EmptySpace());
                        enemiesList.Remove(enemy);
                        message = "Shattered frozen enemy!";
                    }
                    else if (freezeMode)
                    {
                        enemy.UnfreezeTime = DateTime.Now.AddSeconds(5);
                        message = "Enemy frozen!";
                    }
                    else
                    {
                        map.SetTile(bx, by, new EmptySpace());
                        enemiesList.Remove(enemy);
                        message = "Enemy destroyed!";
                    }
                    break;
                }

                if (tile is BreakableWall)
                {
                    if (boomMode)
                    {
                        map.SetTile(bx, by, new EmptySpace());
                        message = "Wall destroyed!";
                    }
                    break;
                }
                bx += DX;
                by += DY;
            }
        }
    }
}