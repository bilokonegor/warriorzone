namespace Gui
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            labelName = new Label();
            buttonPlay = new Button();
            buttonHow = new Button();
            buttonDiff = new Button();
            buttonPrev = new Button();
            buttonExit = new Button();
            panelInfo = new Panel();
            labelPress = new Label();
            labelDiff = new Label();
            labelHow = new Label();
            panelExit = new Panel();
            labelExit = new Label();
            panelMap = new Panel();
            buttonCastle = new Button();
            buttonWildwest = new Button();
            buttonAncient = new Button();
            labelSelect = new Label();
            panelMain = new Panel();
            panelDiff = new Panel();
            buttonHard = new Button();
            buttonEasy = new Button();
            buttonMedium = new Button();
            labelMapDiff = new Label();
            pictureBoxGame = new PictureBox();
            panelName = new Panel();
            labelEmpty = new Label();
            textBoxName = new TextBox();
            labelChooseName = new Label();
            pictureBoxPreview = new PictureBox();
            panelWin = new Panel();
            labelExWin = new Label();
            labelWin = new Label();
            panelLose = new Panel();
            labelExLose = new Label();
            labelLose = new Label();
            labelOver = new Label();
            panelInfo.SuspendLayout();
            panelExit.SuspendLayout();
            panelMap.SuspendLayout();
            panelMain.SuspendLayout();
            panelDiff.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGame).BeginInit();
            panelName.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).BeginInit();
            panelWin.SuspendLayout();
            panelLose.SuspendLayout();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.Anchor = AnchorStyles.None;
            labelName.BackColor = Color.Transparent;
            labelName.Font = new Font("ROG Fonts", 40F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelName.ForeColor = Color.Yellow;
            labelName.Location = new Point(0, 0);
            labelName.Name = "labelName";
            labelName.Size = new Size(1464, 123);
            labelName.TabIndex = 0;
            labelName.Text = "WARRIOR ZONE";
            labelName.TextAlign = ContentAlignment.BottomCenter;
            // 
            // buttonPlay
            // 
            buttonPlay.Anchor = AnchorStyles.None;
            buttonPlay.BackColor = Color.Teal;
            buttonPlay.BackgroundImageLayout = ImageLayout.Stretch;
            buttonPlay.FlatStyle = FlatStyle.Flat;
            buttonPlay.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonPlay.Location = new Point(501, 224);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new Size(460, 70);
            buttonPlay.TabIndex = 1;
            buttonPlay.Text = "PLAY";
            buttonPlay.UseVisualStyleBackColor = false;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // buttonHow
            // 
            buttonHow.Anchor = AnchorStyles.None;
            buttonHow.BackColor = Color.Teal;
            buttonHow.BackgroundImageLayout = ImageLayout.Stretch;
            buttonHow.FlatStyle = FlatStyle.Flat;
            buttonHow.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonHow.Location = new Point(501, 320);
            buttonHow.Name = "buttonHow";
            buttonHow.Size = new Size(460, 74);
            buttonHow.TabIndex = 2;
            buttonHow.Text = "How to Play";
            buttonHow.UseVisualStyleBackColor = false;
            buttonHow.Click += buttonHow_Click;
            // 
            // buttonDiff
            // 
            buttonDiff.Anchor = AnchorStyles.None;
            buttonDiff.BackColor = Color.Teal;
            buttonDiff.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDiff.FlatStyle = FlatStyle.Flat;
            buttonDiff.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonDiff.Location = new Point(501, 421);
            buttonDiff.Name = "buttonDiff";
            buttonDiff.Size = new Size(460, 70);
            buttonDiff.TabIndex = 3;
            buttonDiff.Text = "Difficulty Info";
            buttonDiff.UseVisualStyleBackColor = false;
            buttonDiff.Click += buttonDiff_Click;
            // 
            // buttonPrev
            // 
            buttonPrev.Anchor = AnchorStyles.None;
            buttonPrev.BackColor = Color.Teal;
            buttonPrev.BackgroundImageLayout = ImageLayout.Stretch;
            buttonPrev.FlatStyle = FlatStyle.Flat;
            buttonPrev.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonPrev.Location = new Point(501, 521);
            buttonPrev.Name = "buttonPrev";
            buttonPrev.Size = new Size(460, 70);
            buttonPrev.TabIndex = 4;
            buttonPrev.Text = "Maps Preview";
            buttonPrev.UseVisualStyleBackColor = false;
            buttonPrev.Click += buttonPrew_Click;
            // 
            // buttonExit
            // 
            buttonExit.Anchor = AnchorStyles.None;
            buttonExit.BackColor = Color.Teal;
            buttonExit.BackgroundImageLayout = ImageLayout.Stretch;
            buttonExit.FlatStyle = FlatStyle.Flat;
            buttonExit.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonExit.Location = new Point(501, 622);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(460, 70);
            buttonExit.TabIndex = 5;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = false;
            buttonExit.Click += buttonExit_Click;
            // 
            // panelInfo
            // 
            panelInfo.BackgroundImage = (Image)resources.GetObject("panelInfo.BackgroundImage");
            panelInfo.BackgroundImageLayout = ImageLayout.Stretch;
            panelInfo.Controls.Add(labelPress);
            panelInfo.Controls.Add(labelDiff);
            panelInfo.Controls.Add(labelHow);
            panelInfo.Dock = DockStyle.Fill;
            panelInfo.Location = new Point(0, 0);
            panelInfo.Name = "panelInfo";
            panelInfo.Size = new Size(1464, 844);
            panelInfo.TabIndex = 6;
            // 
            // labelPress
            // 
            labelPress.Anchor = AnchorStyles.None;
            labelPress.AutoSize = true;
            labelPress.BackColor = Color.Transparent;
            labelPress.Font = new Font("ROG Fonts", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPress.ForeColor = Color.DarkTurquoise;
            labelPress.Location = new Point(545, 667);
            labelPress.Name = "labelPress";
            labelPress.Size = new Size(406, 25);
            labelPress.TabIndex = 4;
            labelPress.Text = "PRESS ANY KEY TO RETURN...";
            labelPress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelDiff
            // 
            labelDiff.Anchor = AnchorStyles.None;
            labelDiff.AutoSize = true;
            labelDiff.BackColor = Color.Transparent;
            labelDiff.Font = new Font("ROG Fonts", 20.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDiff.ForeColor = Color.LimeGreen;
            labelDiff.Location = new Point(284, 86);
            labelDiff.Name = "labelDiff";
            labelDiff.Size = new Size(914, 512);
            labelDiff.TabIndex = 2;
            labelDiff.Text = resources.GetString("labelDiff.Text");
            labelDiff.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelHow
            // 
            labelHow.Anchor = AnchorStyles.None;
            labelHow.AutoSize = true;
            labelHow.BackColor = Color.Transparent;
            labelHow.Font = new Font("ROG Fonts", 20.2499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelHow.ForeColor = Color.LimeGreen;
            labelHow.Location = new Point(255, 166);
            labelHow.Name = "labelHow";
            labelHow.Size = new Size(960, 352);
            labelHow.TabIndex = 0;
            labelHow.Text = resources.GetString("labelHow.Text");
            labelHow.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelExit
            // 
            panelExit.BackgroundImage = (Image)resources.GetObject("panelExit.BackgroundImage");
            panelExit.BackgroundImageLayout = ImageLayout.Stretch;
            panelExit.Controls.Add(labelExit);
            panelExit.Dock = DockStyle.Fill;
            panelExit.Location = new Point(0, 0);
            panelExit.Name = "panelExit";
            panelExit.Size = new Size(1464, 844);
            panelExit.TabIndex = 7;
            // 
            // labelExit
            // 
            labelExit.Anchor = AnchorStyles.None;
            labelExit.AutoSize = true;
            labelExit.BackColor = Color.Transparent;
            labelExit.Font = new Font("ROG Fonts", 27.7499962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelExit.ForeColor = Color.DarkTurquoise;
            labelExit.Location = new Point(421, 393);
            labelExit.Name = "labelExit";
            labelExit.Size = new Size(624, 44);
            labelExit.TabIndex = 1;
            labelExit.Text = "See you soon warrior...";
            labelExit.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMap
            // 
            panelMap.BackColor = SystemColors.Control;
            panelMap.BackgroundImage = (Image)resources.GetObject("panelMap.BackgroundImage");
            panelMap.BackgroundImageLayout = ImageLayout.Stretch;
            panelMap.Controls.Add(buttonCastle);
            panelMap.Controls.Add(buttonWildwest);
            panelMap.Controls.Add(buttonAncient);
            panelMap.Controls.Add(labelSelect);
            panelMap.Dock = DockStyle.Fill;
            panelMap.Location = new Point(0, 0);
            panelMap.Name = "panelMap";
            panelMap.Size = new Size(1464, 844);
            panelMap.TabIndex = 3;
            // 
            // buttonCastle
            // 
            buttonCastle.Anchor = AnchorStyles.None;
            buttonCastle.BackColor = Color.Teal;
            buttonCastle.FlatStyle = FlatStyle.Flat;
            buttonCastle.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonCastle.ForeColor = SystemColors.ControlText;
            buttonCastle.Location = new Point(501, 581);
            buttonCastle.Name = "buttonCastle";
            buttonCastle.Size = new Size(460, 70);
            buttonCastle.TabIndex = 5;
            buttonCastle.Text = "Castle of Fear";
            buttonCastle.UseVisualStyleBackColor = false;
            buttonCastle.Click += buttonCastle_Click;
            // 
            // buttonWildwest
            // 
            buttonWildwest.Anchor = AnchorStyles.None;
            buttonWildwest.BackColor = Color.Teal;
            buttonWildwest.FlatStyle = FlatStyle.Flat;
            buttonWildwest.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonWildwest.ForeColor = SystemColors.ControlText;
            buttonWildwest.Location = new Point(501, 294);
            buttonWildwest.Name = "buttonWildwest";
            buttonWildwest.Size = new Size(460, 70);
            buttonWildwest.TabIndex = 3;
            buttonWildwest.Text = "Wild West";
            buttonWildwest.UseVisualStyleBackColor = false;
            buttonWildwest.Click += buttonWildwest_Click;
            // 
            // buttonAncient
            // 
            buttonAncient.Anchor = AnchorStyles.None;
            buttonAncient.BackColor = Color.Teal;
            buttonAncient.FlatStyle = FlatStyle.Flat;
            buttonAncient.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonAncient.ForeColor = SystemColors.ControlText;
            buttonAncient.Location = new Point(501, 440);
            buttonAncient.Name = "buttonAncient";
            buttonAncient.Size = new Size(460, 70);
            buttonAncient.TabIndex = 4;
            buttonAncient.Text = "Ancient Forest";
            buttonAncient.UseVisualStyleBackColor = false;
            buttonAncient.Click += buttonAncient_Click;
            // 
            // labelSelect
            // 
            labelSelect.Anchor = AnchorStyles.None;
            labelSelect.AutoSize = true;
            labelSelect.BackColor = Color.Transparent;
            labelSelect.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelSelect.ForeColor = Color.LimeGreen;
            labelSelect.Location = new Point(501, 183);
            labelSelect.Name = "labelSelect";
            labelSelect.Size = new Size(442, 38);
            labelSelect.TabIndex = 2;
            labelSelect.Text = " === SELECT MAP ===";
            // 
            // panelMain
            // 
            panelMain.BackgroundImage = (Image)resources.GetObject("panelMain.BackgroundImage");
            panelMain.BackgroundImageLayout = ImageLayout.Stretch;
            panelMain.Controls.Add(labelName);
            panelMain.Controls.Add(buttonPlay);
            panelMain.Controls.Add(buttonHow);
            panelMain.Controls.Add(buttonDiff);
            panelMain.Controls.Add(buttonPrev);
            panelMain.Controls.Add(buttonExit);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1464, 844);
            panelMain.TabIndex = 3;
            // 
            // panelDiff
            // 
            panelDiff.BackgroundImage = (Image)resources.GetObject("panelDiff.BackgroundImage");
            panelDiff.BackgroundImageLayout = ImageLayout.Stretch;
            panelDiff.Controls.Add(buttonHard);
            panelDiff.Controls.Add(buttonEasy);
            panelDiff.Controls.Add(buttonMedium);
            panelDiff.Controls.Add(labelMapDiff);
            panelDiff.Dock = DockStyle.Fill;
            panelDiff.Location = new Point(0, 0);
            panelDiff.Name = "panelDiff";
            panelDiff.Size = new Size(1464, 844);
            panelDiff.TabIndex = 6;
            // 
            // buttonHard
            // 
            buttonHard.Anchor = AnchorStyles.None;
            buttonHard.BackColor = Color.Teal;
            buttonHard.FlatStyle = FlatStyle.Flat;
            buttonHard.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonHard.ForeColor = SystemColors.ControlText;
            buttonHard.Location = new Point(502, 586);
            buttonHard.Name = "buttonHard";
            buttonHard.Size = new Size(460, 70);
            buttonHard.TabIndex = 9;
            buttonHard.Text = "Hard";
            buttonHard.UseVisualStyleBackColor = false;
            buttonHard.Click += buttonHard_Click;
            // 
            // buttonEasy
            // 
            buttonEasy.Anchor = AnchorStyles.None;
            buttonEasy.BackColor = Color.Teal;
            buttonEasy.FlatStyle = FlatStyle.Flat;
            buttonEasy.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonEasy.ForeColor = SystemColors.ControlText;
            buttonEasy.Location = new Point(502, 299);
            buttonEasy.Name = "buttonEasy";
            buttonEasy.Size = new Size(460, 70);
            buttonEasy.TabIndex = 7;
            buttonEasy.Text = "Easy";
            buttonEasy.UseVisualStyleBackColor = false;
            buttonEasy.Click += buttonEasy_Click;
            // 
            // buttonMedium
            // 
            buttonMedium.Anchor = AnchorStyles.None;
            buttonMedium.BackColor = Color.Teal;
            buttonMedium.FlatStyle = FlatStyle.Flat;
            buttonMedium.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Bold);
            buttonMedium.ForeColor = SystemColors.ControlText;
            buttonMedium.Location = new Point(502, 445);
            buttonMedium.Name = "buttonMedium";
            buttonMedium.Size = new Size(460, 70);
            buttonMedium.TabIndex = 8;
            buttonMedium.Text = "Medium";
            buttonMedium.UseVisualStyleBackColor = false;
            buttonMedium.Click += buttonMedium_Click;
            // 
            // labelMapDiff
            // 
            labelMapDiff.Anchor = AnchorStyles.None;
            labelMapDiff.AutoSize = true;
            labelMapDiff.BackColor = Color.Transparent;
            labelMapDiff.Font = new Font("ROG Fonts", 23.9999962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMapDiff.ForeColor = Color.LimeGreen;
            labelMapDiff.Location = new Point(421, 183);
            labelMapDiff.Name = "labelMapDiff";
            labelMapDiff.Size = new Size(593, 38);
            labelMapDiff.TabIndex = 6;
            labelMapDiff.Text = " === SELECT Difficulty ===";
            // 
            // pictureBoxGame
            // 
            pictureBoxGame.BackColor = SystemColors.Highlight;
            pictureBoxGame.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxGame.Dock = DockStyle.Fill;
            pictureBoxGame.Location = new Point(0, 0);
            pictureBoxGame.Name = "pictureBoxGame";
            pictureBoxGame.Size = new Size(1464, 844);
            pictureBoxGame.TabIndex = 10;
            pictureBoxGame.TabStop = false;
            // 
            // panelName
            // 
            panelName.BackgroundImage = (Image)resources.GetObject("panelName.BackgroundImage");
            panelName.BackgroundImageLayout = ImageLayout.Stretch;
            panelName.Controls.Add(labelEmpty);
            panelName.Controls.Add(textBoxName);
            panelName.Controls.Add(labelChooseName);
            panelName.Dock = DockStyle.Fill;
            panelName.Font = new Font("ROG Fonts", 23.9999962F);
            panelName.ForeColor = Color.LimeGreen;
            panelName.Location = new Point(0, 0);
            panelName.Name = "panelName";
            panelName.Size = new Size(1464, 844);
            panelName.TabIndex = 6;
            // 
            // labelEmpty
            // 
            labelEmpty.Anchor = AnchorStyles.None;
            labelEmpty.AutoSize = true;
            labelEmpty.BackColor = Color.Transparent;
            labelEmpty.Font = new Font("ROG Fonts", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmpty.ForeColor = Color.Red;
            labelEmpty.Location = new Point(545, 667);
            labelEmpty.Name = "labelEmpty";
            labelEmpty.Size = new Size(349, 25);
            labelEmpty.TabIndex = 5;
            labelEmpty.Text = "Name cannot be empty!\r\n";
            labelEmpty.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxName
            // 
            textBoxName.Anchor = AnchorStyles.None;
            textBoxName.BackColor = SystemColors.ActiveCaption;
            textBoxName.BorderStyle = BorderStyle.FixedSingle;
            textBoxName.Font = new Font("Franklin Gothic Medium", 26.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            textBoxName.ForeColor = SystemColors.ControlText;
            textBoxName.Location = new Point(421, 375);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(593, 47);
            textBoxName.TabIndex = 1;
            textBoxName.TextChanged += textBoxName_TextChanged;
            // 
            // labelChooseName
            // 
            labelChooseName.Anchor = AnchorStyles.None;
            labelChooseName.AutoSize = true;
            labelChooseName.BackColor = Color.Transparent;
            labelChooseName.Location = new Point(411, 183);
            labelChooseName.Name = "labelChooseName";
            labelChooseName.Size = new Size(623, 38);
            labelChooseName.TabIndex = 0;
            labelChooseName.Text = "Enter your name to start";
            labelChooseName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBoxPreview
            // 
            pictureBoxPreview.BackgroundImage = Properties.Resources.bg_choose;
            pictureBoxPreview.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxPreview.Dock = DockStyle.Fill;
            pictureBoxPreview.Location = new Point(0, 0);
            pictureBoxPreview.Name = "pictureBoxPreview";
            pictureBoxPreview.Size = new Size(1464, 844);
            pictureBoxPreview.TabIndex = 6;
            pictureBoxPreview.TabStop = false;
            // 
            // panelWin
            // 
            panelWin.BackgroundImage = Properties.Resources.bg_win;
            panelWin.BackgroundImageLayout = ImageLayout.Stretch;
            panelWin.Controls.Add(labelExWin);
            panelWin.Controls.Add(labelWin);
            panelWin.Dock = DockStyle.Fill;
            panelWin.Location = new Point(0, 0);
            panelWin.Name = "panelWin";
            panelWin.Size = new Size(1464, 844);
            panelWin.TabIndex = 2;
            // 
            // labelExWin
            // 
            labelExWin.Anchor = AnchorStyles.None;
            labelExWin.AutoSize = true;
            labelExWin.BackColor = Color.Transparent;
            labelExWin.Font = new Font("ROG Fonts", 15.7499981F);
            labelExWin.ForeColor = Color.DarkTurquoise;
            labelExWin.Location = new Point(439, 692);
            labelExWin.Name = "labelExWin";
            labelExWin.Size = new Size(617, 25);
            labelExWin.TabIndex = 3;
            labelExWin.Text = "Press ESC to return | ENTER to restart\r\n";
            // 
            // labelWin
            // 
            labelWin.Anchor = AnchorStyles.None;
            labelWin.AutoSize = true;
            labelWin.BackColor = Color.Transparent;
            labelWin.Font = new Font("ROG Fonts", 27.7499962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelWin.ForeColor = Color.Gold;
            labelWin.Location = new Point(460, 320);
            labelWin.Name = "labelWin";
            labelWin.Size = new Size(596, 88);
            labelWin.TabIndex = 0;
            labelWin.Text = "VICTORY! \r\nALL ENEMIES DEFEATED!";
            labelWin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelLose
            // 
            panelLose.BackgroundImage = Properties.Resources.bg_lose;
            panelLose.BackgroundImageLayout = ImageLayout.Stretch;
            panelLose.Controls.Add(labelExLose);
            panelLose.Controls.Add(labelLose);
            panelLose.Controls.Add(labelOver);
            panelLose.Dock = DockStyle.Fill;
            panelLose.Location = new Point(0, 0);
            panelLose.Name = "panelLose";
            panelLose.Size = new Size(1464, 844);
            panelLose.TabIndex = 1;
            // 
            // labelExLose
            // 
            labelExLose.Anchor = AnchorStyles.None;
            labelExLose.AutoSize = true;
            labelExLose.BackColor = Color.Transparent;
            labelExLose.Font = new Font("ROG Fonts", 15.7499981F);
            labelExLose.ForeColor = Color.DarkTurquoise;
            labelExLose.Location = new Point(417, 692);
            labelExLose.Name = "labelExLose";
            labelExLose.Size = new Size(617, 25);
            labelExLose.TabIndex = 2;
            labelExLose.Text = "Press ESC to return | ENTER to restart\r\n";
            // 
            // labelLose
            // 
            labelLose.Anchor = AnchorStyles.None;
            labelLose.BackColor = Color.Transparent;
            labelLose.Font = new Font("ROG Fonts", 27.7499962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLose.ForeColor = Color.Red;
            labelLose.Location = new Point(417, 342);
            labelLose.Name = "labelLose";
            labelLose.Size = new Size(617, 44);
            labelLose.TabIndex = 1;
            labelLose.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelOver
            // 
            labelOver.Anchor = AnchorStyles.None;
            labelOver.AutoSize = true;
            labelOver.BackColor = Color.Transparent;
            labelOver.Font = new Font("ROG Fonts", 27.7499962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelOver.ForeColor = Color.Red;
            labelOver.Location = new Point(576, 201);
            labelOver.Name = "labelOver";
            labelOver.Size = new Size(303, 44);
            labelOver.TabIndex = 0;
            labelOver.Text = "Game over!";
            labelOver.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1464, 844);
            Controls.Add(panelMain);
            Controls.Add(panelName);
            Controls.Add(pictureBoxPreview);
            Controls.Add(panelLose);
            Controls.Add(panelWin);
            Controls.Add(pictureBoxGame);
            Controls.Add(panelInfo);
            Controls.Add(panelDiff);
            Controls.Add(panelMap);
            Controls.Add(panelExit);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "Form1";
            Text = "Warriorzone";
            panelInfo.ResumeLayout(false);
            panelInfo.PerformLayout();
            panelExit.ResumeLayout(false);
            panelExit.PerformLayout();
            panelMap.ResumeLayout(false);
            panelMap.PerformLayout();
            panelMain.ResumeLayout(false);
            panelDiff.ResumeLayout(false);
            panelDiff.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGame).EndInit();
            panelName.ResumeLayout(false);
            panelName.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPreview).EndInit();
            panelWin.ResumeLayout(false);
            panelWin.PerformLayout();
            panelLose.ResumeLayout(false);
            panelLose.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label labelName;
        private Button buttonPlay;
        private Button buttonHow;
        private Button buttonDiff;
        private Button buttonPrev;
        private Button buttonExit;
        private Panel panelInfo;
        private Label labelHow;
        private Label labelDiff;
        private Label labelPress;
        private Panel panelExit;
        private Label labelExit;
        private Panel panelMap;
        private Panel panelMain;
        private Button buttonCastle;
        private Button buttonWildwest;
        private Button buttonAncient;
        private Label labelSelect;
        private Panel panelDiff;
        private Button buttonHard;
        private Button buttonEasy;
        private Button buttonMedium;
        private Label labelMapDiff;
        private PictureBox pictureBoxGame;
        private Panel panelName;
        private Label labelChooseName;
        private TextBox textBoxName;
        private Panel panelWin;
        private Label labelWin;
        private Panel panelLose;
        private Label labelOver;
        private Label labelLose;
        private Label labelExLose;
        private Label labelExWin;
        private Label labelEmpty;
        private PictureBox pictureBoxPreview;
    }
}
