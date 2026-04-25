using System;
using BattleMaps;

class Map
{
    private char[,] field;
    public int Height { get; }
    public int Width { get; }

    public Map(int h, int w)
    {
        Height = h;
        Width = w;
        field = new char[h, w];
    }

    public char this[int y, int x]
    {
        get => field[y, x];
        set => field[y, x] = value;
    }

    public void Draw()
    {
        Console.SetCursorPosition(0, 6);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (field[y, x] == '&' || field[y, x] == 'X')
                    Console.ForegroundColor = ConsoleColor.Red;
                else if (field[y, x] == '@')
                    Console.ForegroundColor = ConsoleColor.Blue;
                else if (field[y, x] == '#')
                    Console.ForegroundColor = ConsoleColor.Gray;
                else if (field[y, x] == '=')
                    Console.ForegroundColor = ConsoleColor.Yellow;
                else
                    Console.ForegroundColor = ConsoleColor.DarkGray;

                Console.Write(field[y, x] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine("".PadRight(10));
    }
}

class Zone
{
    private DateTime lastShrink;
    private int intervalSeconds;
    public int CurrentSpikeLine { get; private set; }

    public Zone(int interval)
    {
        lastShrink = DateTime.Now;
        intervalSeconds = interval;
        CurrentSpikeLine = 0;
    }

    public bool Update(Map map, ref int enemyCount)
    {
        if ((DateTime.Now - lastShrink).TotalSeconds >= intervalSeconds)
        {
            CurrentSpikeLine++;
            lastShrink = DateTime.Now;

            if (CurrentSpikeLine < map.Height - 1)
            {
                bool enemyKilledBySpikes = false;
                for (int x = 1; x < map.Width - 1; x++)
                {
                    if (map[CurrentSpikeLine, x] == 'X')
                    {
                        enemyCount--;
                        enemyKilledBySpikes = true;
                    }
                    map[CurrentSpikeLine, x] = '&';
                }
                return enemyKilledBySpikes;
            }
        }
        return false;
    }
}

class Game
{
    static bool isGameOver = false;

    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            isGameOver = false;
            Console.CursorVisible = false;
            Console.Write("Write your name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Choose map: Wild West, Ancient Forest, Castle of Fear");
            string chosenMap = Console.ReadLine();

            Maps.ChooseMap(chosenMap);

            int h = Maps.Mapdata.GetLength(0);
            int w = Maps.Mapdata.GetLength(1);

            Map map = new Map(h, w);
            Zone zone = new Zone(5);
            Random rnd = new Random();
            int enemyCount = 0;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    char tile = Maps.Mapdata[y, x];
                    if (tile == '.' && y > 3 && rnd.Next(0, 100) < 5)
                    {
                        map[y, x] = 'X';
                        enemyCount++;
                    }
                    else
                    {
                        map[y, x] = tile;
                        if (tile == 'X') enemyCount++;
                    }
                }
            }

            int pX = 1, pY = h - 2;
            int dX = 0, dY = -1;
            string message = "";
            string messremaining = "KILL";

            Console.Clear();

            while (!isGameOver)
            {
                if (zone.Update(map, ref enemyCount))
                {
                    if (GameOver("An enemy was crushed by the spikes!")) break;
                    else return;
                }

                if (pY <= zone.CurrentSpikeLine)
                {
                    if (GameOver("THE SPIKES CRUSHED YOU!")) break;
                    else return;
                }

                Console.SetCursorPosition(0, 0);
                Console.WriteLine($"Hello, {name}!".PadRight(50));
                Console.WriteLine("WASD - move, E - shoot, ESC - exit".PadRight(50));
                Console.WriteLine($"{messremaining}: {enemyCount}".PadRight(50));
                Console.WriteLine(message.PadRight(50));

                char temp = map[pY, pX];
                map[pY, pX] = '@';
                map.Draw();
                map[pY, pX] = temp;

                if (enemyCount <= 0)
                {
                    if (Victory(name)) break;
                    else return;
                }

                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    message = "";
                    switch (key)
                    {
                        case ConsoleKey.W: if (Move(map, ref pX, ref pY, 0, -1, ref dX, ref dY)) { if (GameOver("YOU RAN INTO THE SPIKES!")) isGameOver = true; } break;
                        case ConsoleKey.S: if (Move(map, ref pX, ref pY, 0, 1, ref dX, ref dY)) { if (GameOver("YOU RAN INTO THE SPIKES!")) isGameOver = true; } break;
                        case ConsoleKey.A: if (Move(map, ref pX, ref pY, -1, 0, ref dX, ref dY)) { if (GameOver("YOU RAN INTO THE SPIKES!")) isGameOver = true; } break;
                        case ConsoleKey.D: if (Move(map, ref pX, ref pY, 1, 0, ref dX, ref dY)) { if (GameOver("YOU RAN INTO THE SPIKES!")) isGameOver = true; } break;
                        case ConsoleKey.E: Shoot(map, pX, pY, dX, dY, ref enemyCount, out message, out messremaining); break;
                        case ConsoleKey.Escape: return;
                    }
                    if (isGameOver) break;
                }
                System.Threading.Thread.Sleep(50);
            }
        }
    }
    static bool Move(Map map, ref int x, ref int y, int dx, int dy, ref int curDx, ref int curDy)
    {
        int nextX = x + dx;
        int nextY = y + dy;
        curDx = dx; curDy = dy;

        if (map[nextY, nextX] == '&') return true;

        if (map[nextY, nextX] != '#' && map[nextY, nextX] != '=' && map[nextY, nextX] != 'X')
        {
            x = nextX;
            y = nextY;
        }
        return false;
    }

    static void Shoot(Map map, int x, int y, int dx, int dy, ref int count, out string message, out string remaing)
    {
        message = "";
        remaing = "Remaining";
        int bx = x + dx;
        int by = y + dy;
        


        while (by >= 0 && by < map.Height && bx >= 0 && bx < map.Width)
        {
            if (map[by, bx] == '#' || map[by, bx] == '&' || map[by, bx] == '=') break;

            if (map[by, bx] == 'X')
            {
                map[by, bx] = '.';
                count--;
                message = "Enemy eliminated!";
                break;
            }
            char bullet = map[by, bx];
            map[by, bx] = '*';
            map.Draw();
            System.Threading.Thread.Sleep(30);
            map[by, bx] = bullet;
            bx += dx;
            by += dy;
        }
    }

    static bool GameOver(string reason)
    {
        isGameOver = true;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("=====================================");
        Console.WriteLine("           GAME OVER           ");
        Console.WriteLine(reason);
        Console.WriteLine("=====================================");
        Console.ResetColor();
        Console.WriteLine("[Enter] to Restart | [Esc] to Exit");
        while (true)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Enter) return true;
            if (key == ConsoleKey.Escape) return false;
        }
    }

    static bool Victory(string name)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("===============================");
        Console.WriteLine("VICTORY! ALL ENEMIES DEFEATED! ");
        Console.WriteLine($"Congratulations, {name}!      ");
        Console.WriteLine("===============================");
        Console.ResetColor();
        Console.WriteLine("[Enter] to Restart | [Esc] to Exit");

        while (true)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Enter) return true;
            if (key == ConsoleKey.Escape) return false;
        }
    }
}