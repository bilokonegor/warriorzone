using GameEngine;

namespace Gui
{
    public partial class Form1 : Form
    {
        private string selectedMap = "";
        private string selectedDifficulty = "";
        private string playerName = "";
        private bool isPreview = false;
        private Point? activeBulletPos = null;

        private Map gameMap;
        private Player player;
        private List<Enemy> enemies = new List<Enemy>();
        private Zone gameZone;
        private System.Windows.Forms.Timer gameTimer;

        private int zoneSpeed;
        private int boomDurationTarget;
        private int freezeDurationTarget;
        private DateTime lastEnemyMove;
        private string gameMessage = "";

        private AudioManager audio;
        private GameRenderer renderer;
        private Bitmap backgroundCache;

        public delegate void GameStateHandler(string message);
        public event GameStateHandler OnGameOver;
        public event Action OnGameWin;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            InitializeEngine();
            BindButtonEvents(this.Controls);
        }

        private void SetupUI()
        {
            this.WindowState = FormWindowState.Maximized;
            textBoxName.MaxLength = 24;

            panelInfo.Visible = false;
            panelExit.Visible = false;
            panelMap.Visible = false;
            panelDiff.Visible = false;
            pictureBoxGame.Visible = false;
            panelName.Visible = false;
            labelEmpty.Visible = false;
            panelLose.Visible = false;
            panelWin.Visible = false;
            pictureBoxPreview.Visible = false;

            pictureBoxGame.Paint += PictureBoxGame_Paint;
            pictureBoxPreview.Paint += PictureBoxPrewiev_Paint;

            OnGameOver += HandleGameOver;
            OnGameWin += HandleGameWin;
        }

        private void InitializeEngine()
        {
            gameTimer = new System.Windows.Forms.Timer { Interval = 50 };
            gameTimer.Tick += GameTimer_Tick;

            audio = new AudioManager();
            audio.LoadSound("press", "press.wav", 80);
            audio.LoadSound("error", "error.wav", 80);
            audio.LoadSound("exit", "exit.wav", 50);
            audio.LoadSound("main", "main.wav", 35, true);
            audio.LoadSound("game", "game.WAV", 40, true);
            audio.LoadSound("shoot", "shoot.wav", 15);
            audio.LoadSound("die", "die.wav", 20);
            audio.LoadSound("gameover", "gameover.wav", 60);
            audio.LoadSound("victory", "victory.wav", 60);

            audio.Play("main");

            renderer = new GameRenderer();
            renderer.TileSet['.'] = Properties.Resources.floor;
            renderer.TileSet['#'] = Properties.Resources.wall;
            renderer.TileSet['='] = Properties.Resources.break_wall;
            renderer.TileSet['^'] = Properties.Resources.freeze;
            renderer.TileSet['>'] = Properties.Resources.boom;
            renderer.TileSet['X'] = Properties.Resources.enemy;
            renderer.TileSet['Z'] = Properties.Resources.freeze_enemy;
        }

        private void BindButtonEvents(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Click += (s, e) => { if (this.ContainsFocus) audio.Play("press"); };
                }
                if (ctrl.HasChildren) BindButtonEvents(ctrl.Controls);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (panelInfo.Visible)
            {
                panelInfo.Visible = false;
                panelMain.Visible = true;
            }

            if (keyData == Keys.Escape)
            {
                if (panelName.Visible)
                {
                    panelName.Visible = false;
                    panelDiff.Visible = true;
                    labelEmpty.Visible = false;
                    textBoxName.Clear();
                }
                else if (panelDiff.Visible)
                {
                    panelDiff.Visible = false;
                    panelMap.Visible = true;
                }
                else if (pictureBoxPreview.Visible)
                {
                    pictureBoxPreview.Visible = false;
                    panelMap.Visible = true;
                    gameMap = null;
                }
                else if (panelMap.Visible)
                {
                    panelMap.Visible = false;
                    panelMain.Visible = true;
                    isPreview = false;
                }
                else if (panelWin.Visible || panelLose.Visible)
                {
                    panelWin.Visible = false;
                    panelLose.Visible = false;
                    panelMain.Visible = true;
                    audio.StopAll();
                    audio.Play("main");
                }
                else if (pictureBoxGame.Visible)
                {
                    OnGameOver?.Invoke("You gave up!");
                }
                return true;
            }

            if (keyData == Keys.Enter && (panelWin.Visible || panelLose.Visible))
            {
                ClearGameState();
                panelWin.Visible = false;
                panelLose.Visible = false;
                StartActualGame();
                return true;
            }

            if (keyData == Keys.Enter && panelName.Visible)
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text))
                {
                    labelEmpty.Visible = true;
                    audio.Play("error");
                }
                else
                {
                    playerName = textBoxName.Text.Trim();
                    panelName.Visible = false;
                    audio.Stop("error");
                    StartActualGame();
                }
                return true;
            }

            if (gameMap != null && gameTimer.Enabled)
            {
                ProcessGameInput(keyData);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ProcessGameInput(Keys key)
        {
            string moveMsg = "", deathMsg = "";
            bool moved = false;

            if (key == Keys.W || key == Keys.Up) moved = player.Move(gameMap, 0, -1, freezeDurationTarget, boomDurationTarget, out moveMsg, out deathMsg);
            else if (key == Keys.S || key == Keys.Down) moved = player.Move(gameMap, 0, 1, freezeDurationTarget, boomDurationTarget, out moveMsg, out deathMsg);
            else if (key == Keys.A || key == Keys.Left) moved = player.Move(gameMap, -1, 0, freezeDurationTarget, boomDurationTarget, out moveMsg, out deathMsg);
            else if (key == Keys.D || key == Keys.Right) moved = player.Move(gameMap, 1, 0, freezeDurationTarget, boomDurationTarget, out moveMsg, out deathMsg);
            else if (key == Keys.E) FireVisualBullet();

            if (moveMsg != "") gameMessage = moveMsg;
            if (moved) OnGameOver?.Invoke(deathMsg);
        }

        private void StartActualGame()
        {
            panelMain.Visible = false;
            panelMap.Visible = false;
            panelDiff.Visible = false;
            panelInfo.Visible = false;

            if (selectedDifficulty == "Easy")
            {
                zoneSpeed = 8;
                boomDurationTarget = 15;
                freezeDurationTarget = 10;
            }
            else if (selectedDifficulty == "Medium")
            {
                zoneSpeed = 5;
                boomDurationTarget = 13;
                freezeDurationTarget = 7;
            }
            else
            {
                zoneSpeed = 3;
                boomDurationTarget = 10;
                freezeDurationTarget = 5;
            }

            string fileName = $"{selectedMap}_{selectedDifficulty}.txt";
            string fullPath = Path.Combine(Application.StartupPath, "Maps", fileName);

            if (File.Exists(fullPath))
            {
                gameMap = new Map(fileName);
                enemies.Clear();
                player = null;
                gameMessage = "";

                for (int y = 0; y < gameMap.Height; y++)
                {
                    for (int x = 0; x < gameMap.Width; x++)
                    {
                        GameObject tile = gameMap.GetTile(x, y);
                        if (tile is Enemy enemy)
                        {
                            enemy.X = x;
                            enemy.Y = y;
                            enemies.Add(enemy);
                        }
                        else if (tile is Player p)
                        {
                            p.X = x;
                            p.Y = y;
                            player = p;
                            gameMap.SetTile(x, y, new EmptySpace());
                        }
                    }
                }
                if (player == null) player = new Player(1, gameMap.Height - 2);

                gameZone = new Zone(zoneSpeed);
                lastEnemyMove = DateTime.Now;
                pictureBoxGame.Visible = true;
                this.Focus();

                backgroundCache = new Bitmap(pictureBoxGame.Width, pictureBoxGame.Height);
                using (Graphics g = Graphics.FromImage(backgroundCache))
                {
                    g.DrawImage(Properties.Resources.bg_choose, 0, 0, pictureBoxGame.Width, pictureBoxGame.Height);
                }

                gameTimer.Start();
                audio.StopAll();
                audio.Play("game");
            }
            else
            {
                MessageBox.Show($"File '{fileName}' not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                panelMain.Visible = true;
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (gameMap == null) return;

            if (gameZone.Update(gameMap, enemies))
            {
                OnGameOver?.Invoke("SPIKES CRUSHED AN ENEMY! YOU FAILED YOUR MISSION!");
                return;
            }
            if (player.Y <= gameZone.CurrentSpikeLine)
            {
                OnGameOver?.Invoke("YOU WERE CRUSHED BY THE SPIKES!");
                return;
            }

            if (enemies.Any(en => en.X == player.X && en.Y == player.Y && en.UnfreezeTime <= DateTime.Now))
            {
                OnGameOver?.Invoke("AN ENEMY CAUGHT YOU!");
                return;
            }

            if (enemies.Count <= 0)
            {
                OnGameWin?.Invoke();
                return;
            }

            if ((DateTime.Now - lastEnemyMove).TotalMilliseconds > 1250)
            {
                foreach (var en in enemies.ToList())
                {
                    en.MoveEnemy(gameMap, player, enemies);
                }
                lastEnemyMove = DateTime.Now;
            }

            textBoxName.Clear();
            pictureBoxGame.Invalidate();
        }

        private async void FireVisualBullet()
        {
            if (player == null || gameMap == null) return;

            audio.Play("shoot");

            int dx = player.DX, dy = player.DY;
            int targetX = player.X, targetY = player.Y;
            int tempX = player.X + dx, tempY = player.Y + dy;

            while (tempY >= 0 && tempY < gameMap.Height && tempX >= 0 && tempX < gameMap.Width)
            {
                GameObject tile = gameMap.GetTile(tempX, tempY);
                if (tile is Wall || tile is SpikeObj || tile is Enemy || tile is BreakableWall)
                {
                    targetX = tempX; targetY = tempY; break;
                }
                tempX += dx; tempY += dy;
            }

            int enemiesBeforeShoot = enemies.Count;
            player.Shoot(gameMap, enemies, gameZone?.CurrentSpikeLine ?? 0, out gameMessage);

            int currentX = player.X + dx;
            int currentY = player.Y + dy;

            while (gameMap != null && currentY >= 0 && currentY < gameMap.Height && currentX >= 0 && currentX < gameMap.Width)
            {
                activeBulletPos = new Point(currentX, currentY);
                pictureBoxGame.Invalidate();

                await Task.Delay(30);

                if (gameMap == null || player == null || (currentX == targetX && currentY == targetY)) break;
                currentX += dx; currentY += dy;
            }

            if (enemies.Count < enemiesBeforeShoot) audio.Play("die");

            activeBulletPos = null;
            pictureBoxGame.Invalidate();
        }

        private void ClearGameState()
        {
            gameTimer.Stop();
            gameMap = null; player = null; gameZone = null; activeBulletPos = null;
            gameMessage = "";
            pictureBoxGame.Visible = false;
        }

        private void HandleGameOver(string reason)
        {
            audio.StopAll();
            audio.Play("gameover");
            ClearGameState();
            labelLose.Text = reason;
            panelLose.Visible = true;
        }

        private void HandleGameWin()
        {
            audio.StopAll();
            audio.Play("victory");
            ClearGameState();
            panelWin.Visible = true;
        }

        private void CenterGraphics(Graphics g, Control canvas, int mapWidth, int mapHeight)
        {
            int cs = renderer.CellSize;
            int offsetX = Math.Max(0, (canvas.Width - mapWidth * cs) / 2);
            int offsetY = Math.Max(0, (canvas.Height - mapHeight * cs) / 2);
            g.TranslateTransform(offsetX, offsetY);
        }

        private void PictureBoxGame_Paint(object sender, PaintEventArgs e)
        {
            if (gameMap == null) return;
            if (backgroundCache != null) e.Graphics.DrawImage(backgroundCache, 0, 0);

            CenterGraphics(e.Graphics, pictureBoxGame, gameMap.Width, gameMap.Height);

            renderer.Draw(e.Graphics, gameMap, player, isPreview: false);

            DrawPlayer(e.Graphics);
            DrawSpikes(e.Graphics);
            DrawBullet(e.Graphics);

            e.Graphics.ResetTransform();
            DrawUI(e.Graphics);
        }

        private void PictureBoxPrewiev_Paint(object sender, PaintEventArgs e)
        {
            if (gameMap == null) return;

            CenterGraphics(e.Graphics, pictureBoxPreview, gameMap.Width, gameMap.Height);

            renderer.Draw(e.Graphics, gameMap, player, isPreview: true);

            e.Graphics.ResetTransform();

            Font exitFont = new Font("Consolas", 14, FontStyle.Bold);
            string exitText = "Press ESC to return";
            float textY = Math.Max(10, (pictureBoxPreview.Height - e.Graphics.MeasureString(exitText, exitFont).Height) / 2);
            e.Graphics.DrawString(exitText, exitFont, Brushes.White, 250, textY);
        }

        private void DrawPlayer(Graphics g)
        {
            if (player == null) return;
            int cs = renderer.CellSize;
            Image pImg = Properties.Resources.warrior_up;
            if (player.DY == 1) pImg = Properties.Resources.warrior_down;
            else if (player.DX == -1) pImg = Properties.Resources.warrior_left;
            else if (player.DX == 1) pImg = Properties.Resources.warrior_right;
            g.DrawImage(pImg, player.X * cs, player.Y * cs, cs, cs);
        }

        private void DrawSpikes(Graphics g)
        {
            if (gameZone == null) return;
            int cs = renderer.CellSize;
            for (int y = 0; y <= gameZone.CurrentSpikeLine; y++)
                for (int x = 0; x < gameMap.Width; x++)
                    if (!(gameMap.GetTile(x, y) is Wall)) g.DrawImage(Properties.Resources.spikes, x * cs, y * cs, cs, cs);
        }

        private void DrawBullet(Graphics g)
        {
            if (activeBulletPos == null || player == null) return;
            int cs = renderer.CellSize;
            Image bImg = Properties.Resources.bullet_up;
            bool isFrozen = player.FreezeEndTime > DateTime.Now;
            bool isBoom = player.BoomEndTime > DateTime.Now;

            if (isFrozen)
            {
                if (player.DY == -1) bImg = Properties.Resources.fzbull_up;
                else if (player.DY == 1) bImg = Properties.Resources.fzbull_down;
                else if (player.DX == -1) bImg = Properties.Resources.fzbull_left;
                else if (player.DX == 1) bImg = Properties.Resources.fzbull_right;
            }
            else if (isBoom)
            {
                if (player.DY == -1) bImg = Properties.Resources.boomb_up;
                else if (player.DY == 1) bImg = Properties.Resources.boomb_down;
                else if (player.DX == -1) bImg = Properties.Resources.boomb_left;
                else if (player.DX == 1) bImg = Properties.Resources.boomb_right;
            }
            else
            {
                if (player.DY == -1) bImg = Properties.Resources.bullet_up;
                else if (player.DY == 1) bImg = Properties.Resources.bullet_down;
                else if (player.DX == -1) bImg = Properties.Resources.bullet_left;
                else if (player.DX == 1) bImg = Properties.Resources.bullet_right;
            }

            g.DrawImage(bImg, activeBulletPos.Value.X * cs, activeBulletPos.Value.Y * cs, cs, cs);
        }

        private void DrawUI(Graphics g)
        {
            Font uiFont = new Font("Consolas", 14, FontStyle.Bold);
            int spacing = 25;
            int totalTextHeight = spacing * 5;
            int textY = (pictureBoxGame.Height - totalTextHeight) / 2;

            if (player != null)
            {
                string displayName = selectedMap;
                if (selectedMap == "wildwest") displayName = "Wild West";
                else if (selectedMap == "ancientforest") displayName = "Ancient Forest";
                else if (selectedMap == "castleoffear") displayName = "Castle of Fear";

                g.DrawString($"Player: {playerName} | Map: {displayName} | Difficulty: {selectedDifficulty}", uiFont, Brushes.LightGray, 10, textY);
                textY += spacing;

                g.DrawString("WASD/Arrows - Move | E - Shoot", uiFont, Brushes.LightGray, 10, textY);
                textY += spacing;
                g.DrawString("Pick Freeze or Boom on map | ESC - Give Up", uiFont, Brushes.LightGray, 10, textY);
                textY += spacing;

                bool freezeMode = player.FreezeEndTime > DateTime.Now;
                bool boomMode = player.BoomEndTime > DateTime.Now;
                string fStat = freezeMode ? $"{(player.FreezeEndTime - DateTime.Now).TotalSeconds:F1}s" : "---";
                string bStat = boomMode ? $"{(player.BoomEndTime - DateTime.Now).TotalSeconds:F1}s" : "---";

                g.DrawString($"Active Abilities: [Freeze: {fStat}] | [Boom: {bStat}]", uiFont, Brushes.Cyan, 10, textY);
                textY += spacing;

                g.DrawString($"Enemies Remaining: {enemies.Count}", uiFont, Brushes.Orange, 10, textY);
                textY += spacing;
            }

            if (!string.IsNullOrEmpty(gameMessage))
            {
                g.DrawString(gameMessage, uiFont, Brushes.Yellow, 10, textY);
            }
        }


        private void buttonPlay_Click(object sender, EventArgs e) { panelMain.Visible = false; panelMap.Visible = true; }
        private void buttonHow_Click(object sender, EventArgs e) { panelMain.Visible = false; panelInfo.Visible = true; labelDiff.Visible = false; labelHow.Visible = true; }
        private void buttonDiff_Click(object sender, EventArgs e) { panelMain.Visible = false; panelInfo.Visible = true; labelHow.Visible = false; labelDiff.Visible = true; }
        private void buttonPrew_Click(object sender, EventArgs e) { isPreview = true; panelMain.Visible = false; panelMap.Visible = true; }

        private async void buttonExit_Click(object sender, EventArgs e)
        {

            panelMain.Visible = false;
            panelExit.Visible = true;
            audio.StopAll();
            audio.Play("exit");
            await Task.Delay(3000);
            Application.Exit();
        }

        private void SelectMap(string mapName)
        {
            if (isPreview)
            {
                string fileName = $"{mapName}_Easy.txt";
                string fullPath = Path.Combine(Application.StartupPath, "Maps", fileName);
                if (File.Exists(fullPath))
                {
                    gameMap = new Map(fileName);
                    pictureBoxPreview.Visible = true;
                    pictureBoxPreview.Invalidate();
                }
            }
            else
            {
                selectedMap = mapName;
                panelMap.Visible = false;
                panelDiff.Visible = true;
            }
        }

        private void buttonWildwest_Click(object sender, EventArgs e) => SelectMap("wildwest");
        private void buttonAncient_Click(object sender, EventArgs e) => SelectMap("ancientforest");
        private void buttonCastle_Click(object sender, EventArgs e) => SelectMap("castleoffear");

        private void SelectDifficulty(string diff)
        {
            selectedDifficulty = diff;
            panelDiff.Visible = false;
            panelName.Visible = true;
            textBoxName.Focus();
        }

        private void buttonEasy_Click(object sender, EventArgs e) => SelectDifficulty("Easy");
        private void buttonMedium_Click(object sender, EventArgs e) => SelectDifficulty("Medium");
        private void buttonHard_Click(object sender, EventArgs e) => SelectDifficulty("Hard");
        private void textBoxName_TextChanged(object sender, EventArgs e) => labelEmpty.Visible = false;
    }
}
