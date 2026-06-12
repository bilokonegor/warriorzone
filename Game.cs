using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.IO;

abstract class GameObject
{
    public abstract char Symbol { get; }
    public abstract void Draw();
}

class Wall : GameObject { public override char Symbol => '#'; public override void Draw() { Console.ForegroundColor = ConsoleColor.Gray; Console.Write("# "); } }
class BreakableWall : GameObject { public override char Symbol => '='; public override void Draw() { Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("= "); } }
class EnemyObj : GameObject { public override char Symbol => 'X'; public override void Draw() { Console.ForegroundColor = ConsoleColor.Red; Console.Write("X "); } }
class FrozenEnemy : GameObject { public override char Symbol => 'Z'; public override void Draw() { Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("X "); } }
class PlayerObj : GameObject { public override char Symbol => '@'; public override void Draw() { Console.ForegroundColor = ConsoleColor.Blue; Console.Write("@ "); } }
class FreezeAmmo : GameObject { public override char Symbol => '^'; public override void Draw() { Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("^ "); } }
class BoomAmmo : GameObject { public override char Symbol => '>'; public override void Draw() { Console.ForegroundColor = ConsoleColor.Magenta; Console.Write("> "); } }
class SpikeObj : GameObject { public override char Symbol => '&'; public override void Draw() { Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("& "); } }
class BulletObj : GameObject { public override char Symbol => '*'; public override void Draw() { Console.ForegroundColor = ConsoleColor.White; Console.Write("* "); } }
class EmptySpace : GameObject { public override char Symbol => '.'; public override void Draw() { Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write(". "); } }

static class GameObjectFactory
{
    public static GameObject Create(char c)
    {
        switch (c)
        {
            case '#': return new Wall();
            case '=': return new BreakableWall();
            case 'X': return new EnemyObj();
            case 'Z': return new FrozenEnemy();
            case '@': return new PlayerObj();
            case '^': return new FreezeAmmo();
            case '>': return new BoomAmmo();
            case '&': return new SpikeObj();
            case '*': return new BulletObj();
            default: return new EmptySpace();
        }
    }
}

class Map
{
    private GameObject[,] field;
    public int Height { get; }
    public int Width { get; }

    public char this[int y, int x]
    {
        get => field[y, x].Symbol;
        set => field[y, x] = GameObjectFactory.Create(value);
    }

    public Map(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        Height = lines.Length;
        Width = lines[0].Length;
        field = new GameObject[Height, Width];
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                field[y, x] = GameObjectFactory.Create(lines[y][x]);
    }

    public void Draw(int currentSpikeLine)
    {
        Console.SetCursorPosition(0, 6);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (y <= currentSpikeLine && !(field[y, x] is Wall))
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.Write("& ");
                    continue;
                }
                field[y, x].Draw();
            }
            Console.WriteLine();
        }
    }
}
class Zone
{
    private DateTime lastShrink;
    public int IntervalSeconds { get; set; }
    public int CurrentSpikeLine { get; private set; }

    public Zone(int interval)
    {
        lastShrink = DateTime.Now;
        IntervalSeconds = interval;
        CurrentSpikeLine = 0;
    }

    public bool Update(Map map, List<Enemy> enemies)
    {
        if ((DateTime.Now - lastShrink).TotalSeconds >= IntervalSeconds)
        {
            CurrentSpikeLine++;
            lastShrink = DateTime.Now;

            if (CurrentSpikeLine < map.Height - 1)
            {
                for (int x = 1; x < map.Width - 1; x++)
                {
                    if (map[CurrentSpikeLine, x] == 'X' || map[CurrentSpikeLine, x] == 'Z') return true;
                    if (map[CurrentSpikeLine, x] != '#') map[CurrentSpikeLine, x] = '&';
                }
            }
        }
        return false;
    }
}

class Enemy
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
}

class Player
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

            char bullet = map[by, bx];
            map[by, bx] = '*';
            Thread.Sleep(50);
            map.Draw(currentSpikeLine);
            map[by, bx] = bullet;
            bx += DX;
            by += DY;
        }
    }
}

class MainMenu
{
    private Dictionary<string, Func<bool>> menuActions;

    public MainMenu()
    {
        menuActions = new Dictionary<string, Func<bool>>
        {
            { "Play", Game.StartGameMenu },
            { "How to Play", Game.ShowHowToPlay },
            { "Difficulty Info", Game.ShowDifficultyInfo },
            { "Maps Preview", Game.PreviewMaps },
            { "Exit", ExitGame }
        };
    }

    private bool ExitGame()
    {
        Game.HardClear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("See you soon warrior...");
        Console.ResetColor();
        Thread.Sleep(2500);
        return false;
    }

    public bool Show()
    {
        int choice = 0;
        var keys = menuActions.Keys.ToList();
        bool isSelecting = true;

        while (isSelecting)
        {
            Game.HardClear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===============================");
            Console.WriteLine("          MAIN MENU            ");
            Console.WriteLine("===============================\n");
            Console.ResetColor();

            for (int i = 0; i < keys.Count; i++)
            {
                if (i == choice)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($" > {keys[i]} < ");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"   {keys[i]}   ");
                }
            }

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) choice = (choice > 0) ? choice - 1 : keys.Count - 1;
            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) choice = (choice < keys.Count - 1) ? choice + 1 : 0;
            if (key == ConsoleKey.Enter) isSelecting = false;
        }
        return menuActions[keys[choice]].Invoke();
    }
}

class Game
{
    private static readonly Dictionary<ConsoleKey, (int dx, int dy)> movementKeys = new Dictionary<ConsoleKey, (int dx, int dy)>
    {
        { ConsoleKey.W, (0, -1) }, { ConsoleKey.UpArrow, (0, -1) },
        { ConsoleKey.S, (0, 1) },  { ConsoleKey.DownArrow, (0, 1) },
        { ConsoleKey.A, (-1, 0) }, { ConsoleKey.LeftArrow, (-1, 0) },
        { ConsoleKey.D, (1, 0) },  { ConsoleKey.RightArrow, (1, 0) }
    };

    static void Main(string[] args)
    {
        Console.CursorVisible = false;
        MainMenu menu = new MainMenu();
        bool isRunning = true;

        while (isRunning)
        {
            isRunning = menu.Show();
        }
    }

    public static void HardClear()
    {
        Console.Write("\x1b[2J\x1b[3J\x1b[H");
    }

    public static bool ShowHowToPlay()
    {
        HardClear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== HOW TO PLAY ===");
        Console.ResetColor();
        Console.WriteLine("1. Use W A S D or Arrows to move your character.");
        Console.WriteLine("2. Press 'E' to shoot in the direction you last moved (defaults UP).");
        Console.WriteLine("3. Spikes descend from the ceiling. If they crush you OR AN ENEMY, you lose!");
        Console.WriteLine("4. Pick up (Freeze Ammo) on the map. Your shots freeze enemies for 5s.");
        Console.WriteLine("5. Pick up (Boomshoot Ammo) on the map. Your shots destroy breakable walls.");
        Console.WriteLine("6. Abilities last for a limited time. You CANNOT pick up an ability if another is active!");
        Console.WriteLine("\nPress any key to return to Main Menu...");
        Console.ReadKey(true);
        return true;
    }

    public static bool ShowDifficultyInfo()
    {
        HardClear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=== DIFFICULTY INFO ===");
        Console.ResetColor();
        Console.WriteLine("\n[EASY]");
        Console.WriteLine("- Spikes drop every 8 seconds.");
        Console.WriteLine("- Enemies move every 1.25 seconds.");
        Console.WriteLine("- Abilities Duration: Boomshoot 15s | Freeze 10s");

        Console.WriteLine("\n[MEDIUM]");
        Console.WriteLine("- Spikes drop every 5 seconds.");
        Console.WriteLine("- Enemies move every 1.25 seconds.");
        Console.WriteLine("- Abilities Duration: Boomshoot 13s | Freeze 7s");

        Console.WriteLine("\n[HARD]");
        Console.WriteLine("- Spikes drop every 3 seconds.");
        Console.WriteLine("- Enemies move every 1.25 seconds.");
        Console.WriteLine("- Abilities Duration: Boomshoot 10s | Freeze 5s");

        Console.WriteLine("\nPress any key to return to Main Menu...");
        Console.ReadKey(true);
        return true;
    }

    public static bool PreviewMaps()
    {
        string[] maps = { "Wild West", "Ancient Forest", "Castle of Fear" };
        int choice = 0;
        bool isPreviewing = true;

        while (isPreviewing)
        {
            HardClear();
            Console.WriteLine("=== MAP PREVIEW ===\n");
            for (int i = 0; i < maps.Length; i++)
            {
                if (i == choice) { Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black; Console.WriteLine($" > {maps[i]} < "); Console.ResetColor(); }
                else Console.WriteLine($"   {maps[i]}   ");
            }
            Console.WriteLine("\n[Enter] to View | [Esc] to Back");

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) choice = (choice > 0) ? choice - 1 : maps.Length - 1;
            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) choice = (choice < maps.Length - 1) ? choice + 1 : 0;
            if (key == ConsoleKey.Escape) return true;

            if (key == ConsoleKey.Enter)
            {
                HardClear();

                string fileName = "";
                if (choice == 0) fileName = "wildwest_easy.txt";
                if (choice == 1) fileName = "ancientforest_easy.txt";
                if (choice == 2) fileName = "castleoffear_easy.txt";

                if (File.Exists(fileName))
                {
                    Map previewMap = new Map(fileName);
                    for (int y = 0; y < previewMap.Height; y++)
                    {
                        for (int x = 0; x < previewMap.Width; x++)
                        {
                            if (previewMap[y, x] == 'X' || previewMap[y, x] == '@')
                                previewMap[y, x] = '.';
                        }
                    }
                    previewMap.Draw(-1);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"File '{fileName}' not found!");
                }

                Console.ResetColor();
                Console.WriteLine("\nPress any key to go back...");
                Console.ReadKey(true);
            }
        }
        return true;
    }

    public static bool StartGameMenu()
    {
        string[] mapNames = { "Wild West", "Ancient Forest", "Castle of Fear" };
        int mapChoice = 0;
        bool isMapSelecting = true;

        while (isMapSelecting)
        {
            HardClear();
            Console.WriteLine("=== SELECT MAP ===\n");
            for (int i = 0; i < mapNames.Length; i++)
            {
                if (i == mapChoice) { Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black; Console.WriteLine($" > {mapNames[i]} < "); Console.ResetColor(); }
                else Console.WriteLine($"   {mapNames[i]}   ");
            }
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) mapChoice = (mapChoice > 0) ? mapChoice - 1 : mapNames.Length - 1;
            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) mapChoice = (mapChoice < mapNames.Length - 1) ? mapChoice + 1 : 0;
            if (key == ConsoleKey.Enter) isMapSelecting = false;
            if (key == ConsoleKey.Escape) return true;
        }

        string[] diffNames = { "Easy", "Medium", "Hard" };
        int diffChoice = 0;
        bool isDiffSelecting = true;

        while (isDiffSelecting)
        {
            HardClear();
            Console.WriteLine("=== SELECT DIFFICULTY ===\n");
            for (int i = 0; i < diffNames.Length; i++)
            {
                if (i == diffChoice) { Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black; Console.WriteLine($" > {diffNames[i]} < "); Console.ResetColor(); }
                else Console.WriteLine($"   {diffNames[i]}   ");
            }
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) diffChoice = (diffChoice > 0) ? diffChoice - 1 : diffNames.Length - 1;
            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) diffChoice = (diffChoice < diffNames.Length - 1) ? diffChoice + 1 : 0;
            if (key == ConsoleKey.Enter) isDiffSelecting = false;
            if (key == ConsoleKey.Escape) return true;
        }

        string playerName = "";
        bool isNaming = true;
        while (isNaming)
        {
            HardClear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Enter your name to start: ");
            Console.ResetColor();

            playerName = Console.ReadLine() ?? "warrior";

            if (string.IsNullOrWhiteSpace(playerName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter a full name! (Press Enter to try again)");
                Console.ResetColor();
                while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
            }
            else
            {
                isNaming = false;
            }
        }

        bool keepPlayingSameLevel = true;
        while (keepPlayingSameLevel)
        {
            keepPlayingSameLevel = RunGameLoop(mapChoice, diffChoice, playerName, mapNames[mapChoice]);
        }
        return true;
    }
    static Map LoadMapFile(int mapChoice, int diffChoice)
    {
        string difficulty = diffChoice == 0 ? "easy" : (diffChoice == 1 ? "medium" : "hard");
        string fileName = "";
        if (mapChoice == 0) fileName = $"wildwest_{difficulty}.txt";
        if (mapChoice == 1) fileName = $"ancientforest_{difficulty}.txt";
        if (mapChoice == 2) fileName = $"castleoffear_{difficulty}.txt";

        if (!File.Exists(fileName))
        {
            HardClear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: File '{fileName}' not found!");
            Console.ResetColor();
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey(true);
            return null;
        }
        return new Map(fileName);
    }

    static void DrawUI(string playerName, string mapTitle, Player player, int enemyCount, string message)
    {
        bool freezeMode = player.FreezeEndTime > DateTime.Now;
        bool boomMode = player.BoomEndTime > DateTime.Now;

        string fStat = freezeMode ? $"{(player.FreezeEndTime - DateTime.Now).TotalSeconds:F1}s" : "---";
        string bStat = boomMode ? $"{(player.BoomEndTime - DateTime.Now).TotalSeconds:F1}s" : "---";

        Console.SetCursorPosition(0, 0);
        Console.WriteLine($"Player: {playerName} | Map: {mapTitle}".PadRight(70));
        Console.WriteLine("WASD/Arrows - Move | E - Shoot | Pick Freeze or Boom on map | ESC - Give Up".PadRight(80));
        Console.WriteLine($"Active Abilities: [Freeze: {fStat}] | [Boom: {bStat}]".PadRight(70));
        Console.WriteLine($"Enemies Remaining: {enemyCount}".PadRight(70));
        Console.WriteLine($"{message}".PadRight(70));
    }

    static bool RunGameLoop(int mapChoice, int diffChoice, string playerName, string mapTitle)
    {
        Map map = LoadMapFile(mapChoice, diffChoice);
        if (map == null) return false;

        int zoneSpeed = diffChoice == 0 ? 8 : (diffChoice == 1 ? 5 : 3);
        int boomDurationTarget = diffChoice == 0 ? 15 : (diffChoice == 1 ? 13 : 10);
        int freezeDurationTarget = diffChoice == 0 ? 10 : (diffChoice == 1 ? 7 : 5);

        Zone zone = new Zone(zoneSpeed);
        List<Enemy> enemiesList = new List<Enemy>();

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                if (map[y, x] == 'X') enemiesList.Add(new Enemy(x, y));
            }
        }

        Player player = new Player(1, map.Height - 2);
        string message = "";
        DateTime lastEnemyMove = DateTime.Now;

        HardClear();

        while (true)
        {
            if (zone.Update(map, enemiesList)) return GameOver("SPIKES CRUSHED AN ENEMY! YOU FAILED YOUR MISSION!");
            if (player.Y <= zone.CurrentSpikeLine) return GameOver("YOU WERE CRUSHED BY THE SPIKES!");
            if (enemiesList.Count <= 0) return Victory(playerName);
            if (enemiesList.Any(e => e.X == player.X && e.Y == player.Y && e.UnfreezeTime <= DateTime.Now)) return GameOver("AN ENEMY CAUGHT YOU!");

            if ((DateTime.Now - lastEnemyMove).TotalMilliseconds > 1250)
            {
                MoveEnemies(map, player.X, player.Y, enemiesList);
                lastEnemyMove = DateTime.Now;
            }

            DrawUI(playerName, mapTitle, player, enemiesList.Count, message);
            char temp = map[player.Y, player.X];
            map[player.Y, player.X] = '@';
            map.Draw(zone.CurrentSpikeLine);
            map[player.Y, player.X] = temp;

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                message = "";
                string moveMessage = "";
                string deathReason = "";

                if (movementKeys.ContainsKey(key))
                {
                    var dir = movementKeys[key];
                    if (player.Move(map, dir.dx, dir.dy, freezeDurationTarget, boomDurationTarget, out moveMessage, out deathReason))
                    {
                        return GameOver(deathReason);
                    }
                }
                else if (key == ConsoleKey.E)
                {
                    player.Shoot(map, enemiesList, zone.CurrentSpikeLine, out message);
                }
                else if (key == ConsoleKey.Escape)
                {
                    return false;
                }

                if (moveMessage != "") message = moveMessage;
            }
        }
    }

    static void MoveEnemies(Map map, int pX, int pY, List<Enemy> enemies)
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

    static int[,] GetDistanceMap(Map map, int targetX, int targetY, List<Enemy> enemies)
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
    static void PrintCenteredInBox(string text)
    {
        int boxWidth = 55;
        if (text.Length < boxWidth)
        {
            int spaces = (boxWidth - text.Length) / 2;
            Console.WriteLine(new string(' ', spaces) + text);
        }
        else Console.WriteLine(text);
    }

    static bool ShowEndScreen(string title, string message, string promptAction, ConsoleColor color)
    {
        HardClear();
        Console.ForegroundColor = color;
        Console.WriteLine("=======================================================");
        PrintCenteredInBox(title);
        PrintCenteredInBox(message);
        Console.WriteLine("=======================================================");
        Console.ResetColor();
        Console.WriteLine();
        PrintCenteredInBox($"{promptAction}  |  [Esc] to Main Menu");

        bool isWaiting = true;
        while (isWaiting)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.Enter) return true;
                if (key == ConsoleKey.Escape) return false;
            }
            Thread.Sleep(50);
        }
        return false;
    }

    static bool GameOver(string reason)
    {
        return ShowEndScreen("GAME OVER", reason, "[Enter] to Restart Level", ConsoleColor.Red);
    }

    static bool Victory(string name)
    {
        return ShowEndScreen("VICTORY! ALL ENEMIES DEFEATED!", $"Excellent job, {name}!", "[Enter] to Play Again", ConsoleColor.Yellow);
    }
}