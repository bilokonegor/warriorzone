class Game
    {
        static void Main(string[] args)
        {
            Console.Write("Write your name: ");
            string name = Console.ReadLine();
            string message = "";
            string messremaining = "KILL"; 
            int height = 10;
            int width = 20;
            int playerX = 1;
            int playerY = 1;
            int dirX = 0;
            int dirY = -1;
            int enemyCount = 0;

        char[,] field = new char[height, width];
            Random blc = new Random();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                if (y == 0 || y == height - 1 || x == 0 || x == width - 1)
                    field[y, x] = '#';
                else if (x == playerX && y == playerY)
                    field[y, x] = '.';
                else if (blc.Next(0, 100) < 15)
                    field[y, x] = '=';
                else if (blc.Next(0, 100) < 5)
                {
                    field[y, x] = 'X';
                    enemyCount++;
                }
                else
                    field[y, x] = '.';
                }
            }
            while (true)
            {
                field[playerY, playerX] = '@';

                Console.Clear();
                Console.WriteLine("Hello, " + name + "!");
                Console.WriteLine("Use WASD to move (Press ESC to exit)");
                Console.WriteLine(messremaining);
                Console.WriteLine(message);

            for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Console.Write(field[y, x] + " ");
                    }
                    Console.WriteLine();
                }

                var key = Console.ReadKey(true).Key;
                message = "";
                field[playerY, playerX] = '.';


            if (key == ConsoleKey.W)
            {
                dirY = -1; dirX = 0; 
                if (field[playerY - 1, playerX] == '.') 
                {
                    playerY--;
                }
            }
            if (key == ConsoleKey.S)
            {
                dirY = 1; dirX = 0;
                if (field[playerY + 1, playerX] == '.')
                {
                    playerY++;
                }
            }
            if (key == ConsoleKey.A)
            {
                dirY = 0; dirX = -1; 
                if (field[playerY, playerX - 1] == '.')
                {
                    playerX--;
                }
            }
            if (key == ConsoleKey.Escape) break;
            if (key == ConsoleKey.D)
            {
                dirY = 0; dirX = 1;
                if (field[playerY, playerX + 1] == '.')
                {
                    playerX++;
                }
            }
            if (enemyCount <= 0)
            {
                Console.Clear();
                Console.WriteLine("===============================");
                Console.WriteLine("VICTORY! ALL ENEMIES DEFEATED!   ");
                Console.WriteLine("Congratulations, " + name + "!   ");
                Console.WriteLine("===============================");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                break;
            }

            if (key == ConsoleKey.E)
            {
                int bulletY = playerY + dirY;
                int bulletX = playerX + dirX;

                while (bulletY >= 0 && bulletY < height && bulletX >= 0 && bulletX < width  )
                {

                    if (field[bulletY, bulletX] =='#')
                    {
                        break;
                    }
                    if (field[bulletY,bulletX] == '=')
                    {
                        break;
                    }

                    if (field[bulletY, bulletX] == 'X')
                    {
                        field[bulletY, bulletX] = '.';
                        enemyCount--;
                        message = "Enemy eliminated!";
                        messremaining = "Remaining:" + enemyCount;
                        break;

                    }

                    char Originalbullet = field[bulletY, bulletX];
                    field[bulletY, bulletX] = '-';
                    Console.Clear();
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            Console.Write(field[y, x] + " ");
                        }
                        Console.WriteLine();
                    }
                    System.Threading.Thread.Sleep(100);

                    field[bulletY, bulletX] = Originalbullet;

                    bulletY += dirY;
                    bulletX += dirX;
                   

                    }
                    }
                }
            }
            }
  