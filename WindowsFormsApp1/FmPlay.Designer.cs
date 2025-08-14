namespace WindowsFormsApp1
{
    partial class FmPlay
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.BtExit = new System.Windows.Forms.Button();
            this.btStart = new System.Windows.Forms.Button();
            this.gbGameSettings = new System.Windows.Forms.GroupBox();
            this.lbCurrentSettings = new System.Windows.Forms.Label();
            this.lbCurrentTimeLimit = new System.Windows.Forms.Label();
            this.lbCurrentRoundTimer = new System.Windows.Forms.Label();
            this.lbPlayerName1 = new System.Windows.Forms.Label();
            this.lbPlayerName3 = new System.Windows.Forms.Label();
            this.lbPlayerName2 = new System.Windows.Forms.Label();
            this.lbPlayerName4 = new System.Windows.Forms.Label();
            this.btSaveGameSettings = new System.Windows.Forms.Button();
            this.tbPlayer3Name = new System.Windows.Forms.TextBox();
            this.tbPlayer4Name = new System.Windows.Forms.TextBox();
            this.tbPlayer2Name = new System.Windows.Forms.TextBox();
            this.tbPlayer1Name = new System.Windows.Forms.TextBox();
            this.lbPlayer4 = new System.Windows.Forms.Label();
            this.lbPlayer3 = new System.Windows.Forms.Label();
            this.lbPlayer2 = new System.Windows.Forms.Label();
            this.lbPlayer1 = new System.Windows.Forms.Label();
            this.cbGameTimeLimit = new System.Windows.Forms.ComboBox();
            this.cbRoundTimer = new System.Windows.Forms.ComboBox();
            this.lbGameTimeLimit = new System.Windows.Forms.Label();
            this.lbRounderTimer = new System.Windows.Forms.Label();
            this.lbPlayers = new System.Windows.Forms.Label();
            this.cbNumberofPlayers = new System.Windows.Forms.ComboBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.gbGameSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtExit
            // 
            this.BtExit.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtExit.Location = new System.Drawing.Point(13, 609);
            this.BtExit.Margin = new System.Windows.Forms.Padding(4);
            this.BtExit.Name = "BtExit";
            this.BtExit.Size = new System.Drawing.Size(228, 105);
            this.BtExit.TabIndex = 3;
            this.BtExit.Text = "Exit";
            this.BtExit.UseVisualStyleBackColor = true;
            this.BtExit.Click += new System.EventHandler(this.BtExit_Click);
            // 
            // btStart
            // 
            this.btStart.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btStart.Location = new System.Drawing.Point(959, 609);
            this.btStart.Margin = new System.Windows.Forms.Padding(4);
            this.btStart.Name = "btStart";
            this.btStart.Size = new System.Drawing.Size(228, 105);
            this.btStart.TabIndex = 4;
            this.btStart.Text = "Start Game";
            this.btStart.UseVisualStyleBackColor = true;
            this.btStart.Click += new System.EventHandler(this.btStart_Click);
            // 
            // gbGameSettings
            // 
            this.gbGameSettings.Controls.Add(this.lbCurrentSettings);
            this.gbGameSettings.Controls.Add(this.lbCurrentTimeLimit);
            this.gbGameSettings.Controls.Add(this.lbCurrentRoundTimer);
            this.gbGameSettings.Controls.Add(this.lbPlayerName1);
            this.gbGameSettings.Controls.Add(this.lbPlayerName3);
            this.gbGameSettings.Controls.Add(this.lbPlayerName2);
            this.gbGameSettings.Controls.Add(this.lbPlayerName4);
            this.gbGameSettings.Controls.Add(this.btSaveGameSettings);
            this.gbGameSettings.Controls.Add(this.tbPlayer3Name);
            this.gbGameSettings.Controls.Add(this.tbPlayer4Name);
            this.gbGameSettings.Controls.Add(this.tbPlayer2Name);
            this.gbGameSettings.Controls.Add(this.tbPlayer1Name);
            this.gbGameSettings.Controls.Add(this.lbPlayer4);
            this.gbGameSettings.Controls.Add(this.lbPlayer3);
            this.gbGameSettings.Controls.Add(this.lbPlayer2);
            this.gbGameSettings.Controls.Add(this.lbPlayer1);
            this.gbGameSettings.Controls.Add(this.cbGameTimeLimit);
            this.gbGameSettings.Controls.Add(this.cbRoundTimer);
            this.gbGameSettings.Controls.Add(this.lbGameTimeLimit);
            this.gbGameSettings.Controls.Add(this.lbRounderTimer);
            this.gbGameSettings.Controls.Add(this.lbPlayers);
            this.gbGameSettings.Controls.Add(this.cbNumberofPlayers);
            this.gbGameSettings.Font = new System.Drawing.Font("Microsoft Tai Le", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbGameSettings.Location = new System.Drawing.Point(12, 12);
            this.gbGameSettings.Name = "gbGameSettings";
            this.gbGameSettings.Size = new System.Drawing.Size(1176, 590);
            this.gbGameSettings.TabIndex = 5;
            this.gbGameSettings.TabStop = false;
            this.gbGameSettings.Text = "Game Settings";
            // 
            // lbCurrentSettings
            // 
            this.lbCurrentSettings.AutoSize = true;
            this.lbCurrentSettings.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrentSettings.Location = new System.Drawing.Point(743, 50);
            this.lbCurrentSettings.Name = "lbCurrentSettings";
            this.lbCurrentSettings.Size = new System.Drawing.Size(262, 44);
            this.lbCurrentSettings.TabIndex = 22;
            this.lbCurrentSettings.Text = "Current Settings";
            // 
            // lbCurrentTimeLimit
            // 
            this.lbCurrentTimeLimit.AutoSize = true;
            this.lbCurrentTimeLimit.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrentTimeLimit.Location = new System.Drawing.Point(743, 355);
            this.lbCurrentTimeLimit.Name = "lbCurrentTimeLimit";
            this.lbCurrentTimeLimit.Size = new System.Drawing.Size(277, 44);
            this.lbCurrentTimeLimit.TabIndex = 20;
            this.lbCurrentTimeLimit.Text = "Game Time Limit:";
            // 
            // lbCurrentRoundTimer
            // 
            this.lbCurrentRoundTimer.AutoSize = true;
            this.lbCurrentRoundTimer.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrentRoundTimer.Location = new System.Drawing.Point(743, 301);
            this.lbCurrentRoundTimer.Name = "lbCurrentRoundTimer";
            this.lbCurrentRoundTimer.Size = new System.Drawing.Size(288, 44);
            this.lbCurrentRoundTimer.TabIndex = 19;
            this.lbCurrentRoundTimer.Text = "Round Time Limit:";
            // 
            // lbPlayerName1
            // 
            this.lbPlayerName1.AutoSize = true;
            this.lbPlayerName1.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerName1.Location = new System.Drawing.Point(743, 94);
            this.lbPlayerName1.Name = "lbPlayerName1";
            this.lbPlayerName1.Size = new System.Drawing.Size(143, 44);
            this.lbPlayerName1.TabIndex = 18;
            this.lbPlayerName1.Text = "Player 1:";
            // 
            // lbPlayerName3
            // 
            this.lbPlayerName3.AutoSize = true;
            this.lbPlayerName3.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerName3.Location = new System.Drawing.Point(743, 182);
            this.lbPlayerName3.Name = "lbPlayerName3";
            this.lbPlayerName3.Size = new System.Drawing.Size(143, 44);
            this.lbPlayerName3.TabIndex = 17;
            this.lbPlayerName3.Text = "Player 3:";
            // 
            // lbPlayerName2
            // 
            this.lbPlayerName2.AutoSize = true;
            this.lbPlayerName2.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerName2.Location = new System.Drawing.Point(743, 138);
            this.lbPlayerName2.Name = "lbPlayerName2";
            this.lbPlayerName2.Size = new System.Drawing.Size(143, 44);
            this.lbPlayerName2.TabIndex = 16;
            this.lbPlayerName2.Text = "Player 2:";
            // 
            // lbPlayerName4
            // 
            this.lbPlayerName4.AutoSize = true;
            this.lbPlayerName4.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerName4.Location = new System.Drawing.Point(743, 226);
            this.lbPlayerName4.Name = "lbPlayerName4";
            this.lbPlayerName4.Size = new System.Drawing.Size(143, 44);
            this.lbPlayerName4.TabIndex = 15;
            this.lbPlayerName4.Text = "Player 4:";
            // 
            // btSaveGameSettings
            // 
            this.btSaveGameSettings.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSaveGameSettings.Location = new System.Drawing.Point(897, 467);
            this.btSaveGameSettings.Margin = new System.Windows.Forms.Padding(4);
            this.btSaveGameSettings.Name = "btSaveGameSettings";
            this.btSaveGameSettings.Size = new System.Drawing.Size(228, 105);
            this.btSaveGameSettings.TabIndex = 14;
            this.btSaveGameSettings.Text = "Save Settings";
            this.btSaveGameSettings.UseVisualStyleBackColor = true;
            this.btSaveGameSettings.Click += new System.EventHandler(this.btSaveGameSettings_Click);
            // 
            // tbPlayer3Name
            // 
            this.tbPlayer3Name.Font = new System.Drawing.Font("Microsoft Tai Le", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer3Name.Location = new System.Drawing.Point(417, 394);
            this.tbPlayer3Name.Name = "tbPlayer3Name";
            this.tbPlayer3Name.Size = new System.Drawing.Size(260, 54);
            this.tbPlayer3Name.TabIndex = 13;
            this.tbPlayer3Name.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // tbPlayer4Name
            // 
            this.tbPlayer4Name.Font = new System.Drawing.Font("Microsoft Tai Le", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer4Name.Location = new System.Drawing.Point(417, 528);
            this.tbPlayer4Name.Name = "tbPlayer4Name";
            this.tbPlayer4Name.Size = new System.Drawing.Size(260, 54);
            this.tbPlayer4Name.TabIndex = 12;
            this.tbPlayer4Name.TextChanged += new System.EventHandler(this.tbPlayer4Name_TextChanged);
            // 
            // tbPlayer2Name
            // 
            this.tbPlayer2Name.Font = new System.Drawing.Font("Microsoft Tai Le", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer2Name.Location = new System.Drawing.Point(417, 253);
            this.tbPlayer2Name.Name = "tbPlayer2Name";
            this.tbPlayer2Name.Size = new System.Drawing.Size(260, 54);
            this.tbPlayer2Name.TabIndex = 11;
            this.tbPlayer2Name.TextChanged += new System.EventHandler(this.tbPlayer2Name_TextChanged);
            // 
            // tbPlayer1Name
            // 
            this.tbPlayer1Name.Font = new System.Drawing.Font("Microsoft Tai Le", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer1Name.Location = new System.Drawing.Point(417, 125);
            this.tbPlayer1Name.Name = "tbPlayer1Name";
            this.tbPlayer1Name.Size = new System.Drawing.Size(260, 54);
            this.tbPlayer1Name.TabIndex = 10;
            this.tbPlayer1Name.TextChanged += new System.EventHandler(this.tbPlayer1Name_TextChanged);
            // 
            // lbPlayer4
            // 
            this.lbPlayer4.AutoSize = true;
            this.lbPlayer4.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayer4.Location = new System.Drawing.Point(411, 478);
            this.lbPlayer4.Name = "lbPlayer4";
            this.lbPlayer4.Size = new System.Drawing.Size(275, 44);
            this.lbPlayer4.TabIndex = 9;
            this.lbPlayer4.Text = "Name of player 4";
            // 
            // lbPlayer3
            // 
            this.lbPlayer3.AutoSize = true;
            this.lbPlayer3.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayer3.Location = new System.Drawing.Point(411, 344);
            this.lbPlayer3.Name = "lbPlayer3";
            this.lbPlayer3.Size = new System.Drawing.Size(275, 44);
            this.lbPlayer3.TabIndex = 8;
            this.lbPlayer3.Text = "Name of player 3";
            // 
            // lbPlayer2
            // 
            this.lbPlayer2.AutoSize = true;
            this.lbPlayer2.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayer2.Location = new System.Drawing.Point(411, 208);
            this.lbPlayer2.Name = "lbPlayer2";
            this.lbPlayer2.Size = new System.Drawing.Size(275, 44);
            this.lbPlayer2.TabIndex = 7;
            this.lbPlayer2.Text = "Name of player 2";
            // 
            // lbPlayer1
            // 
            this.lbPlayer1.AutoSize = true;
            this.lbPlayer1.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayer1.Location = new System.Drawing.Point(411, 78);
            this.lbPlayer1.Name = "lbPlayer1";
            this.lbPlayer1.Size = new System.Drawing.Size(275, 44);
            this.lbPlayer1.TabIndex = 6;
            this.lbPlayer1.Text = "Name of player 1";
            // 
            // cbGameTimeLimit
            // 
            this.cbGameTimeLimit.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbGameTimeLimit.FormattingEnabled = true;
            this.cbGameTimeLimit.Items.AddRange(new object[] {
            "off",
            "15 minutes",
            "30 minutes ",
            "1 hour"});
            this.cbGameTimeLimit.Location = new System.Drawing.Point(29, 394);
            this.cbGameTimeLimit.Name = "cbGameTimeLimit";
            this.cbGameTimeLimit.Size = new System.Drawing.Size(260, 52);
            this.cbGameTimeLimit.TabIndex = 5;
            // 
            // cbRoundTimer
            // 
            this.cbRoundTimer.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbRoundTimer.FormattingEnabled = true;
            this.cbRoundTimer.Items.AddRange(new object[] {
            "off",
            "30 seconds",
            "1 minute ",
            "2 minute"});
            this.cbRoundTimer.Location = new System.Drawing.Point(29, 255);
            this.cbRoundTimer.Name = "cbRoundTimer";
            this.cbRoundTimer.Size = new System.Drawing.Size(260, 52);
            this.cbRoundTimer.TabIndex = 4;
            // 
            // lbGameTimeLimit
            // 
            this.lbGameTimeLimit.AutoSize = true;
            this.lbGameTimeLimit.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGameTimeLimit.Location = new System.Drawing.Point(23, 344);
            this.lbGameTimeLimit.Name = "lbGameTimeLimit";
            this.lbGameTimeLimit.Size = new System.Drawing.Size(262, 44);
            this.lbGameTimeLimit.TabIndex = 3;
            this.lbGameTimeLimit.Text = "Game Time limit";
            // 
            // lbRounderTimer
            // 
            this.lbRounderTimer.AutoSize = true;
            this.lbRounderTimer.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRounderTimer.Location = new System.Drawing.Point(23, 208);
            this.lbRounderTimer.Name = "lbRounderTimer";
            this.lbRounderTimer.Size = new System.Drawing.Size(310, 44);
            this.lbRounderTimer.TabIndex = 2;
            this.lbRounderTimer.Text = "Time of each round";
            // 
            // lbPlayers
            // 
            this.lbPlayers.AutoSize = true;
            this.lbPlayers.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayers.Location = new System.Drawing.Point(23, 78);
            this.lbPlayers.Name = "lbPlayers";
            this.lbPlayers.Size = new System.Drawing.Size(305, 44);
            this.lbPlayers.TabIndex = 1;
            this.lbPlayers.Text = "Number of players ";
            this.lbPlayers.Click += new System.EventHandler(this.lbPlayers_Click);
            // 
            // cbNumberofPlayers
            // 
            this.cbNumberofPlayers.Font = new System.Drawing.Font("Microsoft Tai Le", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbNumberofPlayers.FormattingEnabled = true;
            this.cbNumberofPlayers.Items.AddRange(new object[] {
            "2",
            "3",
            "4"});
            this.cbNumberofPlayers.Location = new System.Drawing.Point(29, 125);
            this.cbNumberofPlayers.Name = "cbNumberofPlayers";
            this.cbNumberofPlayers.Size = new System.Drawing.Size(260, 52);
            this.cbNumberofPlayers.TabIndex = 0;
            this.cbNumberofPlayers.SelectedIndexChanged += new System.EventHandler(this.cbNumberofPlayers_SelectedIndexChanged);
            // 
            // FmPlay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1200, 727);
            this.Controls.Add(this.gbGameSettings);
            this.Controls.Add(this.btStart);
            this.Controls.Add(this.BtExit);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FmPlay";
            this.Text = "FmPlay";
            this.gbGameSettings.ResumeLayout(false);
            this.gbGameSettings.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtExit;
        private System.Windows.Forms.Button btStart;
        private System.Windows.Forms.GroupBox gbGameSettings;
        private System.Windows.Forms.Label lbGameTimeLimit;
        private System.Windows.Forms.Label lbRounderTimer;
        private System.Windows.Forms.Label lbPlayers;
        private System.Windows.Forms.ComboBox cbNumberofPlayers;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ComboBox cbGameTimeLimit;
        private System.Windows.Forms.ComboBox cbRoundTimer;
        private System.Windows.Forms.TextBox tbPlayer3Name;
        private System.Windows.Forms.TextBox tbPlayer4Name;
        private System.Windows.Forms.TextBox tbPlayer2Name;
        private System.Windows.Forms.TextBox tbPlayer1Name;
        private System.Windows.Forms.Label lbPlayer4;
        private System.Windows.Forms.Label lbPlayer3;
        private System.Windows.Forms.Label lbPlayer2;
        private System.Windows.Forms.Label lbPlayer1;
        private System.Windows.Forms.Button btSaveGameSettings;
        private System.Windows.Forms.Label lbCurrentSettings;
        private System.Windows.Forms.Label lbCurrentTimeLimit;
        private System.Windows.Forms.Label lbCurrentRoundTimer;
        private System.Windows.Forms.Label lbPlayerName1;
        private System.Windows.Forms.Label lbPlayerName3;
        private System.Windows.Forms.Label lbPlayerName2;
        private System.Windows.Forms.Label lbPlayerName4;
    }
}