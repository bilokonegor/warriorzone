////////using System;
////////using System.Collections.Generic;
////////using System.Linq;
////////using System.Threading;

////////class Enemy
////////{
////////    public int X { get; set; }
////////    public int Y { get; set; }
////////    public DateTime UnfreezeTime { get; set; }// Час, до якого ворог заморожений (якщо зараз заморожений) або мінімальне значення, якщо не заморожений
////////    public Enemy(int x, int y) { X = x; Y = y; UnfreezeTime = DateTime.MinValue; }// Конструктор, який встановлює початкові координати та час розморожування за замовчуванням (не заморожений)
////////}

////////class Map
////////{
////////    private char[,] field;
////////    public int Height { get; }
////////    public int Width { get; }

////////    public Map(int h, int w)
////////    {
////////        Height = h; Width = w;
////////        field = new char[h, w];
////////    }

////////    public char this[int y, int x]
////////    {
////////        get => field[y, x];
////////        set => field[y, x] = value;
////////    }

////////    public void Draw(int currentSpikeLine)
////////    {
////////        Console.SetCursorPosition(0, 6);
////////        for (int y = 0; y < Height; y++)
////////        {
////////            for (int x = 0; x < Width; x++)
////////            {
////////                if (y <= currentSpikeLine && field[y, x] != '#')
////////                {
////////                    Console.ForegroundColor = ConsoleColor.DarkRed;
////////                    Console.Write("& ");
////////                    continue;
////////                }

////////                char displayChar = field[y, x];
////////                if (field[y, x] == 'Z') displayChar = 'X';// Відображає заморожених ворогів як 'X', але з іншим кольором

////////                if (field[y, x] == 'X') Console.ForegroundColor = ConsoleColor.Red;
////////                else if (field[y, x] == 'Z') Console.ForegroundColor = ConsoleColor.Cyan;
////////                else if (field[y, x] == '@') Console.ForegroundColor = ConsoleColor.Blue;
////////                else if (field[y, x] == '#') Console.ForegroundColor = ConsoleColor.Gray;
////////                else if (field[y, x] == '=') Console.ForegroundColor = ConsoleColor.Yellow;
////////                else if (field[y, x] == '^') Console.ForegroundColor = ConsoleColor.Cyan;
////////                else if (field[y, x] == '>') Console.ForegroundColor = ConsoleColor.Magenta;
////////                else Console.ForegroundColor = ConsoleColor.DarkGray;

////////                Console.Write(displayChar + " ");
////////            }
////////            Console.WriteLine();
////////        }
////////    }
////////}

////////class Zone
////////{
////////    private DateTime lastShrink;
////////    public int IntervalSeconds { get; set; }
////////    public int CurrentSpikeLine { get; private set; }

////////    public Zone(int interval)
////////    {
////////        lastShrink = DateTime.Now;
////////        IntervalSeconds = interval;
////////        CurrentSpikeLine = 0;
////////    }

////////    public bool Update(Map map, List<Enemy> enemies)
////////    {
////////        if ((DateTime.Now - lastShrink).TotalSeconds >= IntervalSeconds)
////////        {
////////            CurrentSpikeLine++;
////////            lastShrink = DateTime.Now;

////////            if (CurrentSpikeLine < map.Height - 1)
////////            {
////////                for (int x = 1; x < map.Width - 1; x++)
////////                {
////////                    if (map[CurrentSpikeLine, x] == 'X' || map[CurrentSpikeLine, x] == 'Z')
////////                    {
////////                        return true;
////////                    }
////////                    if (map[CurrentSpikeLine, x] != '#')
////////                        map[CurrentSpikeLine, x] = '&';
////////                }
////////            }
////////        }
////////        return false;
////////    }
////////}

////////class Game
////////{
////////    static bool isGameOver = false;

////////    static void Main(string[] args)
////////    {
////////        Console.CursorVisible = false;

////////        while (true)
////////        {
////////            ShowMainMenu();
////////        }
////////    }

////////    static void ShowMainMenu()
////////    {
////////        string[] menuOptions = { "Play", "How to Play", "Difficulty Info", "Maps Preview", "Exit" };
////////        int choice = 0;

////////        while (true)
////////        {
////////            Console.Clear();
////////            Console.ForegroundColor = ConsoleColor.Cyan;
////////            Console.WriteLine("===============================");
////////            Console.WriteLine("          MAIN MENU            ");
////////            Console.WriteLine("===============================\n");
////////            Console.ResetColor();

////////            for (int i = 0; i < menuOptions.Length; i++)
////////            {
////////                if (i == choice)
////////                {
////////                    Console.BackgroundColor = ConsoleColor.White;
////////                    Console.ForegroundColor = ConsoleColor.Black;
////////                    Console.WriteLine($" > {menuOptions[i]} < ");
////////                    Console.ResetColor();
////////                }
////////                else
////////                {
////////                    Console.WriteLine($"   {menuOptions[i]}   ");
////////                }
////////            }

////////            var key = Console.ReadKey(true).Key;
////////            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) choice = (choice > 0) ? choice - 1 : menuOptions.Length - 1;
////////            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) choice = (choice < menuOptions.Length - 1) ? choice + 1 : 0;
////////            if (key == ConsoleKey.Enter) break;
////////        }

////////        switch (choice)
////////        {
////////            case 0: StartGameMenu(); break;
////////            case 1: ShowHowToPlay(); break;
////////            case 2: ShowDifficultyInfo(); break;
////////            case 3: PreviewMaps(); break;
////////            case 4:
////////                Console.Clear();
////////                Console.ForegroundColor = ConsoleColor.Magenta;
////////                Console.WriteLine("See you soon warrior...");
////////                Console.ResetColor();
////////                Thread.Sleep(2500);
////////                Environment.Exit(0);
////////                break;
////////        }
////////    }

////////    static void ShowHowToPlay()
////////    {
////////        Console.Clear();
////////        Console.ForegroundColor = ConsoleColor.Yellow;
////////        Console.WriteLine("=== HOW TO PLAY ===");
////////        Console.ResetColor();
////////        Console.WriteLine("1. Use W A S D or Arrows to move your character.");
////////        Console.WriteLine("2. Press 'E' to shoot in the direction you last moved (defaults UP).");
////////        Console.WriteLine("3. Spikes descend from the ceiling. If they crush you OR AN ENEMY, you lose!");
////////        Console.WriteLine("4. Pick up (Freeze Ammo) on the map. Your shots freeze enemies for 5s.");
////////        Console.WriteLine("5. Pick up (Boomshoot Ammo) on the map. Your shots destroy breakable walls.");
////////        Console.WriteLine("6. Abilities last for a limited time. You CANNOT pick up an ability if another is active!");
////////        Console.WriteLine("\nPress any key to return to Main Menu...");
////////        Console.ReadKey(true);
////////    }

////////    static void ShowDifficultyInfo()
////////    {
////////        Console.Clear();
////////        Console.ForegroundColor = ConsoleColor.Magenta;
////////        Console.WriteLine("=== DIFFICULTY INFO ===");
////////        Console.ResetColor();
////////        Console.WriteLine("\n[EASY]");
////////        Console.WriteLine("- Spikes drop every 8 seconds.");
////////        Console.WriteLine("- Enemies move every 1.25 seconds.");
////////        Console.WriteLine("- Abilities Duration: Boomshoot 15s | Freeze 10s");

////////        Console.WriteLine("\n[MEDIUM]");
////////        Console.WriteLine("- Spikes drop every 5 seconds.");
////////        Console.WriteLine("- Enemies move every 1.25 seconds.");
////////        Console.WriteLine("- Abilities Duration: Boomshoot 13s | Freeze 7s");

////////        Console.WriteLine("\n[HARD]");
////////        Console.WriteLine("- Spikes drop every 3 seconds.");
////////        Console.WriteLine("- Enemies move every 1.25 seconds.");
////////        Console.WriteLine("- Abilities Duration: Boomshoot 10s | Freeze 5s");

////////        Console.WriteLine("\nPress any key to return to Main Menu...");
////////        Console.ReadKey(true);
////////    }

////////    static void PreviewMaps()
////////    {
////////        string[] maps = { "Wild West", "Ancient Forest", "Castle of Fear" };
////////        int choice = 0;

////////        while (true)
////////        {
////////            Console.Clear();
////////            Console.WriteLine("=== MAP PREVIEW ===\n");
////////            for (int i = 0; i < maps.Length; i++)
////////            {
////////                if (i == choice) { Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black; Console.WriteLine($" > {maps[i]} < "); Console.ResetColor(); }
////////                else Console.WriteLine($"   {maps[i]}   ");
////////            }
////////            Console.WriteLine("\n[Enter] to View | [Esc] to Back");

////////            var key = Console.ReadKey(true).Key;
////////            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) choice = (choice > 0) ? choice - 1 : maps.Length - 1;
////////            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) choice = (choice < maps.Length - 1) ? choice + 1 : 0;
////////            if (key == ConsoleKey.Escape) return;

////////            if (key == ConsoleKey.Enter)
////////            {
////////                Console.Clear();
////////                char[,]? previewData = null;

////////                if (choice == 0) { WildWestMap.ChooseMap("easy1"); previewData = WildWestMap.Mapdiffwest; }
////////                if (choice == 1) { AncientForestMap.ChooseMap("easy2"); previewData = AncientForestMap.Mapdiffancient; }
////////                if (choice == 2) { CastleofFearMap.ChooseMap("easy3"); previewData = CastleofFearMap.Mapdiffcastle; }

////////                if (previewData != null)
////////                {
////////                    for (int y = 0; y < previewData.GetLength(0); y++)
////////                    {
////////                        for (int x = 0; x < previewData.GetLength(1); x++)
////////                        {
////////                            char c = previewData[y, x];
////////                            if (c == 'X' || c == '@') c = '.';

////////                            if (c == '#') Console.ForegroundColor = ConsoleColor.Gray;
////////                            else if (c == '=') Console.ForegroundColor = ConsoleColor.Yellow;
////////                            else if (c == '^') Console.ForegroundColor = ConsoleColor.Cyan;
////////                            else if (c == '>') Console.ForegroundColor = ConsoleColor.Magenta;
////////                            else Console.ForegroundColor = ConsoleColor.DarkGray;

////////                            Console.Write(c + " ");
////////                        }
////////                        Console.WriteLine();
////////                    }
////////                }

////////                Console.ResetColor();
////////                Console.WriteLine("\nPress any key to go back...");
////////                Console.ReadKey(true);
////////            }
////////        }
////////    }

////////    static void StartGameMenu()
////////    {
////////        string[] mapNames = { "Wild West", "Ancient Forest", "Castle of Fear" };
////////        int mapChoice = 0;

////////        while (true)
////////        {
////////            Console.Clear();
////////            Console.WriteLine("=== SELECT MAP ===\n");
////////            for (int i = 0; i < mapNames.Length; i++)
////////            {
////////                if (i == mapChoice) { Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black; Console.WriteLine($" > {mapNames[i]} < "); Console.ResetColor(); }
////////                else Console.WriteLine($"   {mapNames[i]}   ");
////////            }
////////            var key = Console.ReadKey(true).Key;
////////            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) mapChoice = (mapChoice > 0) ? mapChoice - 1 : mapNames.Length - 1;
////////            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) mapChoice = (mapChoice < mapNames.Length - 1) ? mapChoice + 1 : 0;
////////            if (key == ConsoleKey.Enter) break;
////////            if (key == ConsoleKey.Escape) return;
////////        }

////////        string[] diffNames = { "Easy", "Medium", "Hard" };
////////        int diffChoice = 1;

////////        while (true)
////////        {
////////            Console.Clear();
////////            Console.WriteLine("=== SELECT DIFFICULTY ===\n");
////////            for (int i = 0; i < diffNames.Length; i++)
////////            {
////////                if (i == diffChoice) { Console.BackgroundColor = ConsoleColor.White; Console.ForegroundColor = ConsoleColor.Black; Console.WriteLine($" > {diffNames[i]} < "); Console.ResetColor(); }
////////                else Console.WriteLine($"   {diffNames[i]}   ");
////////            }
////////            var key = Console.ReadKey(true).Key;
////////            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) diffChoice = (diffChoice > 0) ? diffChoice - 1 : diffNames.Length - 1;
////////            if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) diffChoice = (diffChoice < diffNames.Length - 1) ? diffChoice + 1 : 0;
////////            if (key == ConsoleKey.Enter) break;
////////            if (key == ConsoleKey.Escape) return;
////////        }

////////        string playerName = "";
////////        while (string.IsNullOrWhiteSpace(playerName))
////////        {
////////            Console.Clear();
////////            Console.ForegroundColor = ConsoleColor.Cyan;
////////            Console.Write("Enter your name to start: ");
////////            Console.ResetColor();

////////            playerName = Console.ReadLine() ?? "";

////////            if (string.IsNullOrWhiteSpace(playerName))
////////            {
////////                Console.ForegroundColor = ConsoleColor.Red;
////////                Console.WriteLine("Please enter a full name! (Press Enter to try again)");
////////                Console.ResetColor();
////////                while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
////////            }
////////        }

////////        bool keepPlayingSameLevel = true;// Флаг для визначення, чи хоче гравець перезапустити рівень після поразки або перемоги
////////        while (keepPlayingSameLevel)
////////        {
////////            keepPlayingSameLevel = RunGameLoop(mapChoice, diffChoice, playerName, mapNames[mapChoice]);
////////        }
////////    }

////////    static bool RunGameLoop(int mapChoice, int diffChoice, string playerName, string mapTitle)
////////    {
////////        string diffString = (diffChoice == 0 ? "easy" : diffChoice == 1 ? "medium" : "hard") + (mapChoice + 1);

////////        char[,]? selectedMapData = null;
////////        if (mapChoice == 0) { WildWestMap.ChooseMap(diffString); selectedMapData = WildWestMap.Mapdiffwest; }
////////        if (mapChoice == 1) { AncientForestMap.ChooseMap(diffString); selectedMapData = AncientForestMap.Mapdiffancient; }
////////        if (mapChoice == 2) { CastleofFearMap.ChooseMap(diffString); selectedMapData = CastleofFearMap.Mapdiffcastle; }

////////        if (selectedMapData == null) return false;

////////        int h = selectedMapData.GetLength(0);
////////        int w = selectedMapData.GetLength(1);
////////        Map map = new Map(h, w);

////////        int zoneSpeed = diffChoice == 0 ? 8 : (diffChoice == 1 ? 5 : 3);// Встановлює швидкість опускання шипів в залежності від вибраної складності
////////        int boomDurationTarget = diffChoice == 0 ? 15 : (diffChoice == 1 ? 13 : 10);// Встановлює тривалість ефектів заморозки та бумшоту в залежності від вибраної складності
////////        int freezeDurationTarget = diffChoice == 0 ? 10 : (diffChoice == 1 ? 7 : 5);

////////        Zone zone = new Zone(zoneSpeed);
////////        List<Enemy> enemiesList = new List<Enemy>();

////////        for (int y = 0; y < h; y++)
////////        {
////////            for (int x = 0; x < w; x++)
////////            {
////////                map[y, x] = selectedMapData[y, x];
////////                if (selectedMapData[y, x] == 'X') enemiesList.Add(new Enemy(x, y));
////////            }
////////        }

////////        int pX = 1, pY = h - 2;// Початкові координати гравця (завжди внизу зліва, перед стіною)
////////        int dX = 0, dY = -1; // ВГОРУ за замовчуванням
////////        string message = "";
////////        isGameOver = false;

////////        DateTime freezeEndTime = DateTime.MinValue;// Часи, до яких активні відповідні ефекти (якщо зараз не активні, то мінімальне значення)
////////        DateTime boomEndTime = DateTime.MinValue;
////////        DateTime lastEnemyMove = DateTime.Now;

////////        Console.Clear();

////////        while (!isGameOver)
////////        {
////////            int enemyCount = enemiesList.Count;

////////            if (zone.Update(map, enemiesList))
////////            {
////////                return GameOver("SPIKES CRUSHED AN ENEMY! YOU FAILED YOUR MISSION!");
////////            }

////////            if (pY <= zone.CurrentSpikeLine)
////////            {
////////                return GameOver("YOU WERE CRUSHED BY THE SPIKES!");
////////            }

////////            if ((DateTime.Now - lastEnemyMove).TotalMilliseconds > 1250)
////////            {
////////                MoveEnemies(map, pX, pY, enemiesList);
////////                lastEnemyMove = DateTime.Now;
////////            }

////////            bool freezeMode = freezeEndTime > DateTime.Now;
////////            bool boomMode = boomEndTime > DateTime.Now;

////////            string fStat = freezeMode ? $"{(freezeEndTime - DateTime.Now).TotalSeconds:F1}s" : "---";
////////            string bStat = boomMode ? $"{(boomEndTime - DateTime.Now).TotalSeconds:F1}s" : "---";

////////            Console.SetCursorPosition(0, 0);
////////            Console.WriteLine($"Player: {playerName} | Map: {mapTitle}".PadRight(70));
////////            Console.WriteLine("WASD/Arrows - Move | E - Shoot | Pick Freeze or Boom on map | ESC - Give Up".PadRight(80));
////////            Console.WriteLine($"Active Abilities: [Freeze: {fStat}] | [Boom: {bStat}]".PadRight(70));
////////            Console.WriteLine($"Enemies Remaining: {enemyCount}".PadRight(70));
////////            Console.WriteLine($"{message}".PadRight(70));

////////            char temp = map[pY, pX];
////////            map[pY, pX] = '@';
////////            map.Draw(zone.CurrentSpikeLine);
////////            map[pY, pX] = temp;

////////            if (enemyCount <= 0)
////////            {
////////                return Victory(playerName);
////////            }

////////            if (enemiesList.Any(e => e.X == pX && e.Y == pY && e.UnfreezeTime <= DateTime.Now))
////////            {
////////                return GameOver("AN ENEMY CAUGHT YOU!");
////////            }

////////            if (Console.KeyAvailable)
////////            {
////////                var key = Console.ReadKey(true).Key;
////////                message = "";
////////                string moveMessage = "";
////////                string deathReason = "";

////////                switch (key)
////////                {
////////                    case ConsoleKey.W: case ConsoleKey.UpArrow: if (Move(map, ref pX, ref pY, 0, -1, ref dX, ref dY, ref freezeEndTime, ref boomEndTime, freezeDurationTarget, boomDurationTarget, out moveMessage, out deathReason)) isGameOver = true; break;
////////                    case ConsoleKey.S: case ConsoleKey.DownArrow: if (Move(map, ref pX, ref pY, 0, 1, ref dX, ref dY, ref freezeEndTime, ref boomEndTime, freezeDurationTarget, boomDurationTarget, out moveMessage, out deathReason)) isGameOver = true; break;
////////                    case ConsoleKey.A: case ConsoleKey.LeftArrow: if (Move(map, ref pX, ref pY, -1, 0, ref dX, ref dY, ref freezeEndTime, ref boomEndTime, freezeDurationTarget, boomDurationTarget, out moveMessage, out deathReason)) isGameOver = true; break;
////////                    case ConsoleKey.D: case ConsoleKey.RightArrow: if (Move(map, ref pX, ref pY, 1, 0, ref dX, ref dY, ref freezeEndTime, ref boomEndTime, freezeDurationTarget, boomDurationTarget, out moveMessage, out deathReason)) isGameOver = true; break;

////////                    case ConsoleKey.E:
////////                        Shoot(map, pX, pY, dX, dY, enemiesList, freezeMode, boomMode, zone.CurrentSpikeLine, out message);
////////                        break;

////////                    case ConsoleKey.Escape: return false; // Вихід у головне меню з матчу за допомогою ESC
////////                }

////////                if (moveMessage != "") message = moveMessage;// Якщо було повідомлення від руху (збирання предмета або інше), то показуємо його замість стандартного повідомлення

////////                if (isGameOver)
////////                {
////////                    return GameOver(deathReason);
////////                }
////////            }
////////            Thread.Sleep(50);
////////        }
////////        return false;
////////    }

////////    static bool Move(Map map, ref int x, ref int y, int dx, int dy, ref int curDx, ref int curDy, ref DateTime freezeTime, ref DateTime boomTime, int freezeDur, int boomDur, out string message, out string deathReason)
////////    {
////////        message = "";
////////        deathReason = "";
////////        int nextX = x + dx;
////////        int nextY = y + dy;
////////        curDx = dx; curDy = dy;

////////        char nextTile = map[nextY, nextX];

////////        if (nextTile == '&')
////////        {
////////            deathReason = "YOU RAN INTO THE SPIKES!";
////////            return true;
////////        }
////////        if (nextTile == 'X')
////////        {
////////            deathReason = "YOU RAN INTO AN ENEMY!";
////////            return true;
////////        }

////////        bool hasFreeze = freezeTime > DateTime.Now;// Перевіряє, чи активний ефект заморозки
////////        bool hasBoom = boomTime > DateTime.Now;// Перевіряє, чи активний ефект бумшоту

////////        if (nextTile == '#' || nextTile == '=') return false;

////////        if (nextTile == '^' && hasBoom) return false;
////////        if (nextTile == '>' && hasFreeze) return false;// Не дозволяє підібрати бумшот, якщо вже активний ефект заморозки, і навпаки

////////        if (nextTile == '^')
////////        {
////////            freezeTime = DateTime.Now.AddSeconds(freezeDur);
////////            map[nextY, nextX] = '.';
////////            message = $"Freeze Ammo Acquired ({freezeDur}s)!";
////////        }
////////        else if (nextTile == '>')
////////        {
////////            boomTime = DateTime.Now.AddSeconds(boomDur);
////////            map[nextY, nextX] = '.';
////////            message = $"Boomshoot Ammo Acquired ({boomDur}s)!";
////////        }

////////        x = nextX;
////////        y = nextY;
////////        return false;
////////    }

////////    static void Shoot(Map map, int x, int y, int dx, int dy, List<Enemy> enemiesList, bool freezeMode, bool boomMode, int currentSpikeLine, out string message)
////////    {
////////        message = "";
////////        int bx = x + dx;// Початкові координати кулі (один крок в напрямку стрільби від гравця)
////////        int by = y + dy;

////////        while (by >= 0 && by < map.Height && bx >= 0 && bx < map.Width)
////////        {
////////            if (map[by, bx] == '#' || map[by, bx] == '&')
////////            {
////////                break;
////////            }

////////            if (map[by, bx] == 'X')
////////            {
////////                if (freezeMode)
////////                {
////////                    var enemy = enemiesList.Find(e => e.X == bx && e.Y == by);
////////                    if (enemy != null)
////////                    {
////////                        enemy.UnfreezeTime = DateTime.Now.AddSeconds(5);
////////                        map[by, bx] = 'Z';
////////                    }
////////                    message = "Enemy frozen!";
////////                }
////////                else
////////                {
////////                    map[by, bx] = '.';
////////                    var enemy = enemiesList.Find(e => e.X == bx && e.Y == by);
////////                    if (enemy != null) enemiesList.Remove(enemy);
////////                    message = "Enemy destroyed!";
////////                }
////////                break;
////////            }
////////            else if (map[by, bx] == 'Z')
////////            {
////////                map[by, bx] = '.';
////////                var enemy = enemiesList.Find(e => e.X == bx && e.Y == by);
////////                if (enemy != null) enemiesList.Remove(enemy);
////////                message = "Shattered frozen enemy!";
////////                break;
////////            }

////////            if (map[by, bx] == '=')
////////            {
////////                if (boomMode)
////////                {
////////                    map[by, bx] = '.';
////////                    message = "Wall destroyed!";
////////                }
////////                break;
////////            }

////////            char bullet = map[by, bx];
////////            map[by, bx] = '*';

////////            map.Draw(currentSpikeLine);
////////            Thread.Sleep(30);

////////            map[by, bx] = bullet;
////////            bx += dx;// Рухає кулю в напрямку стрільби
////////            by += dy;
////////        }
////////    }

////////    static void MoveEnemies(Map map, int pX, int pY, List<Enemy> enemies)
////////    {
////////        int[,] dist = GetDistanceMap(map, pX, pY);// Отримує карту відстаней від кожної клітинки до гравця
////////        int[] dx = { 0, 0, 1, -1 };
////////        int[] dy = { 1, -1, 0, 0 };

////////        foreach (var e in enemies)
////////        {
////////            if (e.UnfreezeTime > DateTime.Now)
////////            {
////////                continue;
////////            }

////////            if (map[e.Y, e.X] == 'Z') map[e.Y, e.X] = 'X';// Якщо ворог був заморожений, але час заморозки вже минув, повертаємо його до нормального стану

////////            int bestX = e.X;
////////            int bestY = e.Y;
////////            int minDist = int.MaxValue;

////////            for (int i = 0; i < 4; i++)// Перевіряє всі 4 напрямки навколо ворога
////////            {
////////                int nx = e.X + dx[i];
////////                int ny = e.Y + dy[i];

////////                if (ny >= 0 && ny < map.Height && nx >= 0 && nx < map.Width)
////////                {
////////                    if (dist[ny, nx] != -1 && dist[ny, nx] < minDist && map[ny, nx] == '.' && !enemies.Any(other => other.X == nx && other.Y == ny))
////////                    {
////////                        minDist = dist[ny, nx];
////////                        bestX = nx;
////////                        bestY = ny;
////////                    }
////////                }
////////            }

////////            if (bestX != e.X || bestY != e.Y)
////////            {
////////                map[e.Y, e.X] = '.';
////////                e.X = bestX;
////////                e.Y = bestY;
////////                map[e.Y, e.X] = 'X';
////////            }
////////        }
////////    }

////////    static int[,] GetDistanceMap(Map map, int targetX, int targetY)
////////    {
////////        int[,] distances = new int[map.Height, map.Width];
////////        for (int y = 0; y < map.Height; y++)
////////            for (int x = 0; x < map.Width; x++)
////////                distances[y, x] = -1;

////////        Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
////////        distances[targetY, targetX] = 0;
////////        queue.Enqueue((targetX, targetY));

////////        int[] dx = { 0, 0, 1, -1 };
////////        int[] dy = { 1, -1, 0, 0 };

////////        while (queue.Count > 0)
////////        {
////////            var current = queue.Dequeue();
////////            for (int i = 0; i < 4; i++)
////////            {
////////                int nx = current.x + dx[i];
////////                int ny = current.y + dy[i];

////////                if (ny >= 0 && ny < map.Height && nx >= 0 && nx < map.Width)
////////                {
////////                    if (distances[ny, nx] == -1 && (map[ny, nx] == '.' || map[ny, nx] == '@' || map[ny, nx] == 'Z'))
////////                    {
////////                        distances[ny, nx] = distances[current.y, current.x] + 1;
////////                        queue.Enqueue((nx, ny));
////////                    }
////////                }
////////            }
////////        }
////////        return distances;
////////    }

////////    static void PrintCenteredInBox(string text)
////////    {
////////        int boxWidth = 55;
////////        if (text.Length < boxWidth)
////////        {
////////            int spaces = (boxWidth - text.Length) / 2;
////////            Console.WriteLine(new string(' ', spaces) + text);
////////        }
////////        else
////////        {
////////            Console.WriteLine(text);
////////        }
////////    }

////////    static bool GameOver(string reason)
////////    {
////////        Console.Clear();
////////        Console.ForegroundColor = ConsoleColor.Red;
////////        Console.WriteLine("=======================================================");
////////        PrintCenteredInBox("GAME OVER");
////////        PrintCenteredInBox(reason);
////////        Console.WriteLine("=======================================================");
////////        Console.ResetColor();
////////        Console.WriteLine();
////////        PrintCenteredInBox("[Enter] to Restart Level  |  [Esc] to Main Menu");

////////        while (true)
////////        {
////////            if (Console.KeyAvailable)
////////            {
////////                var key = Console.ReadKey(true).Key;
////////                if (key == ConsoleKey.Enter) return true;   // Буде перезапуск
////////                if (key == ConsoleKey.Escape) return false; // Повернення в меню
////////            }
////////            Thread.Sleep(50);
////////        }
////////    }

////////    static bool Victory(string name)
////////    {
////////        Console.Clear();
////////        Console.ForegroundColor = ConsoleColor.Yellow;
////////        Console.WriteLine("=======================================================");
////////        PrintCenteredInBox("VICTORY! ALL ENEMIES DEFEATED!");
////////        PrintCenteredInBox($"Excellent job, {name}!");
////////        Console.WriteLine("=======================================================");
////////        Console.ResetColor();
////////        Console.WriteLine();
////////        PrintCenteredInBox("[Enter] to Play Again  |  [Esc] to Main Menu");

////////        while (true)
////////        {
////////            if (Console.KeyAvailable)
////////            {
////////                var key = Console.ReadKey(true).Key;
////////                if (key == ConsoleKey.Enter) return true;   // Буде перезапуск
////////                if (key == ConsoleKey.Escape) return false; // Повернення в меню
////////            }
////////            Thread.Sleep(50);
////////        }
////////    }
////////}
