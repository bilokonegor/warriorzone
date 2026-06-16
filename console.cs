using GameEngine;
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
                if (i == choice)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($" > {maps[i]} < ");
                    Console.ResetColor();
                }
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

                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Maps", fileName);
                if (File.Exists(fullPath))
                {
                    Map previewMap = new Map(fileName);
                    DrawMap(previewMap, -1, null, true);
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
                if (i == mapChoice)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($" > {mapNames[i]} < ");
                    Console.ResetColor();
                }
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
                if (i == diffChoice)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($" > {diffNames[i]} < ");
                    Console.ResetColor();
                }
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

        string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Maps", fileName);

        if (!File.Exists(fullPath))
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
    static void DrawMap(Map map, int currentSpikeLine, Player player, bool isPreview = false)
    {
        Console.SetCursorPosition(0, 6);
        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                if (!isPreview && player != null && player.X == x && player.Y == y)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("@ ");
                    continue;
                }

                if (!isPreview && y <= currentSpikeLine && !(map.GetTile(x, y) is Wall))
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.Write("& ");
                    continue;
                }

                GameObject tile = map.GetTile(x, y);

                if (isPreview && (tile is Player || tile is Enemy))
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(". ");
                    continue;
                }

                if (tile is Wall) { Console.ForegroundColor = ConsoleColor.Gray; Console.Write("# "); }
                else if (tile is BreakableWall) { Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("= "); }
                else if (tile is FreezeAmmo) { Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("^ "); }
                else if (tile is BoomAmmo) { Console.ForegroundColor = ConsoleColor.Magenta; Console.Write("> "); }
                else if (tile is SpikeObj) { Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("& "); }
                else if (tile is BulletObj) { Console.ForegroundColor = ConsoleColor.White; Console.Write("* "); }
                else if (tile is Enemy enemy)
                {
                    Console.ForegroundColor = enemy.UnfreezeTime > DateTime.Now ? ConsoleColor.Cyan : ConsoleColor.Red;
                    Console.Write("X ");
                }
                else { Console.ForegroundColor = ConsoleColor.DarkGray; Console.Write(". "); }
            }
            Console.WriteLine();
        }
    }
    static void AnimateBullet(Map map, Player player, int currentSpikeLine)
    {
        int dx = player.DX, dy = player.DY;
        int currentX = player.X + dx;
        int currentY = player.Y + dy;

        while (currentY >= 0 && currentY < map.Height && currentX >= 0 && currentX < map.Width)
        {
            GameObject tile = map.GetTile(currentX, currentY);
            if (tile is Wall || tile is SpikeObj || tile is Enemy || tile is BreakableWall) break;

            GameObject original = map.GetTile(currentX, currentY);
            map.SetTile(currentX, currentY, new BulletObj());
            DrawMap(map, currentSpikeLine, player);
            Thread.Sleep(40);
            map.SetTile(currentX, currentY, original);

            currentX += dx; currentY += dy;
        }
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
                if (map.GetTile(x, y) is Enemy enemy)
                {
                    enemy.X = x;
                    enemy.Y = y;
                    enemiesList.Add(enemy);
                }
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
                foreach (var e in enemiesList.ToList())
                {
                    e.MoveEnemy(map, player, enemiesList);
                }
                lastEnemyMove = DateTime.Now;
            }

            DrawUI(playerName, mapTitle, player, enemiesList.Count, message);

            DrawMap(map, zone.CurrentSpikeLine, player);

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
                    AnimateBullet(map, player, zone.CurrentSpikeLine);
                    player.Shoot(map, enemiesList, zone.CurrentSpikeLine, out message);
                }
                else if (key == ConsoleKey.Escape)
                {
                    return false;
                }

                if (moveMessage != "") message = moveMessage;
            }
            Thread.Sleep(20);
        }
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