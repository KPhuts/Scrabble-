namespace WindowsFormsApp1
{
    partial class FmBoard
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
            this.components = new System.ComponentModel.Container();
            this.BtEndRound = new System.Windows.Forms.Button();
            this.GbPlayer1 = new System.Windows.Forms.GroupBox();
            this.BtP17 = new System.Windows.Forms.Button();
            this.BtP16 = new System.Windows.Forms.Button();
            this.BtP15 = new System.Windows.Forms.Button();
            this.BtP14 = new System.Windows.Forms.Button();
            this.BtP13 = new System.Windows.Forms.Button();
            this.BtP12 = new System.Windows.Forms.Button();
            this.BtP11 = new System.Windows.Forms.Button();
            this.LbScore1 = new System.Windows.Forms.Label();
            this.GbPlayer2 = new System.Windows.Forms.GroupBox();
            this.BtP27 = new System.Windows.Forms.Button();
            this.BtP26 = new System.Windows.Forms.Button();
            this.BtP25 = new System.Windows.Forms.Button();
            this.BtP24 = new System.Windows.Forms.Button();
            this.BtP23 = new System.Windows.Forms.Button();
            this.BtP22 = new System.Windows.Forms.Button();
            this.BtP21 = new System.Windows.Forms.Button();
            this.LbScore2 = new System.Windows.Forms.Label();
            this.GbPlayer3 = new System.Windows.Forms.GroupBox();
            this.BtP37 = new System.Windows.Forms.Button();
            this.BtP36 = new System.Windows.Forms.Button();
            this.BtP35 = new System.Windows.Forms.Button();
            this.BtP34 = new System.Windows.Forms.Button();
            this.BtP33 = new System.Windows.Forms.Button();
            this.BtP32 = new System.Windows.Forms.Button();
            this.BtP31 = new System.Windows.Forms.Button();
            this.LbScore3 = new System.Windows.Forms.Label();
            this.GbPlayer4 = new System.Windows.Forms.GroupBox();
            this.BtP47 = new System.Windows.Forms.Button();
            this.BtP46 = new System.Windows.Forms.Button();
            this.BtP45 = new System.Windows.Forms.Button();
            this.BtP44 = new System.Windows.Forms.Button();
            this.BtP43 = new System.Windows.Forms.Button();
            this.BtP42 = new System.Windows.Forms.Button();
            this.BtP41 = new System.Windows.Forms.Button();
            this.LbScore4 = new System.Windows.Forms.Label();
            this.lbTryAgain = new System.Windows.Forms.Label();
            this.PlBoard = new System.Windows.Forms.Panel();
            this.tbDefinitions = new System.Windows.Forms.RichTextBox();
            this.btEndGame = new System.Windows.Forms.Button();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.RoundTimer = new System.Windows.Forms.Timer(this.components);
            this.lbRoundTimer = new System.Windows.Forms.Label();
            this.lbGameTimer = new System.Windows.Forms.Label();
            this.Seconds = new System.Windows.Forms.Timer(this.components);
            this.GbPlayer1.SuspendLayout();
            this.GbPlayer2.SuspendLayout();
            this.GbPlayer3.SuspendLayout();
            this.GbPlayer4.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtEndRound
            // 
            this.BtEndRound.Location = new System.Drawing.Point(769, 508);
            this.BtEndRound.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtEndRound.Name = "BtEndRound";
            this.BtEndRound.Size = new System.Drawing.Size(154, 67);
            this.BtEndRound.TabIndex = 226;
            this.BtEndRound.Text = "End Round";
            this.BtEndRound.UseVisualStyleBackColor = true;
            this.BtEndRound.Click += new System.EventHandler(this.BtEndRound_Click);
            // 
            // GbPlayer1
            // 
            this.GbPlayer1.Controls.Add(this.BtP17);
            this.GbPlayer1.Controls.Add(this.BtP16);
            this.GbPlayer1.Controls.Add(this.BtP15);
            this.GbPlayer1.Controls.Add(this.BtP14);
            this.GbPlayer1.Controls.Add(this.BtP13);
            this.GbPlayer1.Controls.Add(this.BtP12);
            this.GbPlayer1.Controls.Add(this.BtP11);
            this.GbPlayer1.Controls.Add(this.LbScore1);
            this.GbPlayer1.Location = new System.Drawing.Point(526, 8);
            this.GbPlayer1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer1.Name = "GbPlayer1";
            this.GbPlayer1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer1.Size = new System.Drawing.Size(382, 115);
            this.GbPlayer1.TabIndex = 228;
            this.GbPlayer1.TabStop = false;
            this.GbPlayer1.Text = "Player 1";
            // 
            // BtP17
            // 
            this.BtP17.Location = new System.Drawing.Point(323, 51);
            this.BtP17.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP17.Name = "BtP17";
            this.BtP17.Size = new System.Drawing.Size(48, 48);
            this.BtP17.TabIndex = 234;
            this.BtP17.UseVisualStyleBackColor = true;
            this.BtP17.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP16
            // 
            this.BtP16.Location = new System.Drawing.Point(272, 51);
            this.BtP16.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP16.Name = "BtP16";
            this.BtP16.Size = new System.Drawing.Size(48, 48);
            this.BtP16.TabIndex = 234;
            this.BtP16.UseVisualStyleBackColor = true;
            this.BtP16.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP15
            // 
            this.BtP15.Location = new System.Drawing.Point(220, 51);
            this.BtP15.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP15.Name = "BtP15";
            this.BtP15.Size = new System.Drawing.Size(48, 48);
            this.BtP15.TabIndex = 3;
            this.BtP15.UseVisualStyleBackColor = true;
            this.BtP15.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP14
            // 
            this.BtP14.Location = new System.Drawing.Point(169, 51);
            this.BtP14.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP14.Name = "BtP14";
            this.BtP14.Size = new System.Drawing.Size(48, 48);
            this.BtP14.TabIndex = 4;
            this.BtP14.UseVisualStyleBackColor = true;
            this.BtP14.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP13
            // 
            this.BtP13.Location = new System.Drawing.Point(117, 51);
            this.BtP13.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP13.Name = "BtP13";
            this.BtP13.Size = new System.Drawing.Size(48, 48);
            this.BtP13.TabIndex = 3;
            this.BtP13.UseVisualStyleBackColor = true;
            this.BtP13.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP12
            // 
            this.BtP12.Location = new System.Drawing.Point(66, 50);
            this.BtP12.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP12.Name = "BtP12";
            this.BtP12.Size = new System.Drawing.Size(48, 48);
            this.BtP12.TabIndex = 2;
            this.BtP12.UseVisualStyleBackColor = true;
            this.BtP12.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP11
            // 
            this.BtP11.Location = new System.Drawing.Point(14, 51);
            this.BtP11.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP11.Name = "BtP11";
            this.BtP11.Size = new System.Drawing.Size(48, 48);
            this.BtP11.TabIndex = 1;
            this.BtP11.UseVisualStyleBackColor = true;
            this.BtP11.Click += new System.EventHandler(this.SelectedTile);
            // 
            // LbScore1
            // 
            this.LbScore1.AutoSize = true;
            this.LbScore1.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbScore1.Location = new System.Drawing.Point(277, 15);
            this.LbScore1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LbScore1.Name = "LbScore1";
            this.LbScore1.Size = new System.Drawing.Size(86, 34);
            this.LbScore1.TabIndex = 0;
            this.LbScore1.Text = "Score:";
            // 
            // GbPlayer2
            // 
            this.GbPlayer2.Controls.Add(this.BtP27);
            this.GbPlayer2.Controls.Add(this.BtP26);
            this.GbPlayer2.Controls.Add(this.BtP25);
            this.GbPlayer2.Controls.Add(this.BtP24);
            this.GbPlayer2.Controls.Add(this.BtP23);
            this.GbPlayer2.Controls.Add(this.BtP22);
            this.GbPlayer2.Controls.Add(this.BtP21);
            this.GbPlayer2.Controls.Add(this.LbScore2);
            this.GbPlayer2.Location = new System.Drawing.Point(526, 127);
            this.GbPlayer2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer2.Name = "GbPlayer2";
            this.GbPlayer2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer2.Size = new System.Drawing.Size(382, 115);
            this.GbPlayer2.TabIndex = 229;
            this.GbPlayer2.TabStop = false;
            this.GbPlayer2.Text = "Player 2";
            // 
            // BtP27
            // 
            this.BtP27.Location = new System.Drawing.Point(322, 34);
            this.BtP27.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP27.Name = "BtP27";
            this.BtP27.Size = new System.Drawing.Size(48, 48);
            this.BtP27.TabIndex = 240;
            this.BtP27.UseVisualStyleBackColor = true;
            this.BtP27.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP26
            // 
            this.BtP26.Location = new System.Drawing.Point(270, 34);
            this.BtP26.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP26.Name = "BtP26";
            this.BtP26.Size = new System.Drawing.Size(48, 48);
            this.BtP26.TabIndex = 241;
            this.BtP26.UseVisualStyleBackColor = true;
            this.BtP26.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP25
            // 
            this.BtP25.Location = new System.Drawing.Point(219, 34);
            this.BtP25.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP25.Name = "BtP25";
            this.BtP25.Size = new System.Drawing.Size(48, 48);
            this.BtP25.TabIndex = 237;
            this.BtP25.UseVisualStyleBackColor = true;
            this.BtP25.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP24
            // 
            this.BtP24.Location = new System.Drawing.Point(167, 34);
            this.BtP24.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP24.Name = "BtP24";
            this.BtP24.Size = new System.Drawing.Size(48, 48);
            this.BtP24.TabIndex = 239;
            this.BtP24.UseVisualStyleBackColor = true;
            this.BtP24.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP23
            // 
            this.BtP23.Location = new System.Drawing.Point(116, 34);
            this.BtP23.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP23.Name = "BtP23";
            this.BtP23.Size = new System.Drawing.Size(48, 48);
            this.BtP23.TabIndex = 238;
            this.BtP23.UseVisualStyleBackColor = true;
            this.BtP23.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP22
            // 
            this.BtP22.Location = new System.Drawing.Point(64, 34);
            this.BtP22.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP22.Name = "BtP22";
            this.BtP22.Size = new System.Drawing.Size(48, 48);
            this.BtP22.TabIndex = 236;
            this.BtP22.UseVisualStyleBackColor = true;
            this.BtP22.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP21
            // 
            this.BtP21.Location = new System.Drawing.Point(13, 34);
            this.BtP21.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP21.Name = "BtP21";
            this.BtP21.Size = new System.Drawing.Size(48, 48);
            this.BtP21.TabIndex = 235;
            this.BtP21.UseVisualStyleBackColor = true;
            this.BtP21.Click += new System.EventHandler(this.SelectedTile);
            // 
            // LbScore2
            // 
            this.LbScore2.AutoSize = true;
            this.LbScore2.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbScore2.Location = new System.Drawing.Point(277, 15);
            this.LbScore2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LbScore2.Name = "LbScore2";
            this.LbScore2.Size = new System.Drawing.Size(86, 34);
            this.LbScore2.TabIndex = 1;
            this.LbScore2.Text = "Score:";
            // 
            // GbPlayer3
            // 
            this.GbPlayer3.Controls.Add(this.BtP37);
            this.GbPlayer3.Controls.Add(this.BtP36);
            this.GbPlayer3.Controls.Add(this.BtP35);
            this.GbPlayer3.Controls.Add(this.BtP34);
            this.GbPlayer3.Controls.Add(this.BtP33);
            this.GbPlayer3.Controls.Add(this.BtP32);
            this.GbPlayer3.Controls.Add(this.BtP31);
            this.GbPlayer3.Controls.Add(this.LbScore3);
            this.GbPlayer3.Location = new System.Drawing.Point(526, 246);
            this.GbPlayer3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer3.Name = "GbPlayer3";
            this.GbPlayer3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer3.Size = new System.Drawing.Size(382, 115);
            this.GbPlayer3.TabIndex = 230;
            this.GbPlayer3.TabStop = false;
            this.GbPlayer3.Text = "Player 3";
            // 
            // BtP37
            // 
            this.BtP37.Location = new System.Drawing.Point(322, 34);
            this.BtP37.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP37.Name = "BtP37";
            this.BtP37.Size = new System.Drawing.Size(48, 48);
            this.BtP37.TabIndex = 240;
            this.BtP37.UseVisualStyleBackColor = true;
            this.BtP37.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP36
            // 
            this.BtP36.Location = new System.Drawing.Point(270, 34);
            this.BtP36.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP36.Name = "BtP36";
            this.BtP36.Size = new System.Drawing.Size(48, 48);
            this.BtP36.TabIndex = 241;
            this.BtP36.UseVisualStyleBackColor = true;
            this.BtP36.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP35
            // 
            this.BtP35.Location = new System.Drawing.Point(219, 34);
            this.BtP35.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP35.Name = "BtP35";
            this.BtP35.Size = new System.Drawing.Size(48, 48);
            this.BtP35.TabIndex = 237;
            this.BtP35.UseVisualStyleBackColor = true;
            this.BtP35.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP34
            // 
            this.BtP34.Location = new System.Drawing.Point(167, 34);
            this.BtP34.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP34.Name = "BtP34";
            this.BtP34.Size = new System.Drawing.Size(48, 48);
            this.BtP34.TabIndex = 239;
            this.BtP34.UseVisualStyleBackColor = true;
            this.BtP34.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP33
            // 
            this.BtP33.Location = new System.Drawing.Point(116, 34);
            this.BtP33.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP33.Name = "BtP33";
            this.BtP33.Size = new System.Drawing.Size(48, 48);
            this.BtP33.TabIndex = 238;
            this.BtP33.UseVisualStyleBackColor = true;
            this.BtP33.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP32
            // 
            this.BtP32.Location = new System.Drawing.Point(64, 34);
            this.BtP32.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP32.Name = "BtP32";
            this.BtP32.Size = new System.Drawing.Size(48, 48);
            this.BtP32.TabIndex = 236;
            this.BtP32.UseVisualStyleBackColor = true;
            this.BtP32.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP31
            // 
            this.BtP31.Location = new System.Drawing.Point(13, 34);
            this.BtP31.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP31.Name = "BtP31";
            this.BtP31.Size = new System.Drawing.Size(48, 48);
            this.BtP31.TabIndex = 235;
            this.BtP31.UseVisualStyleBackColor = true;
            this.BtP31.Click += new System.EventHandler(this.SelectedTile);
            // 
            // LbScore3
            // 
            this.LbScore3.AutoSize = true;
            this.LbScore3.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbScore3.Location = new System.Drawing.Point(277, 15);
            this.LbScore3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LbScore3.Name = "LbScore3";
            this.LbScore3.Size = new System.Drawing.Size(86, 34);
            this.LbScore3.TabIndex = 1;
            this.LbScore3.Text = "Score:";
            // 
            // GbPlayer4
            // 
            this.GbPlayer4.Controls.Add(this.BtP47);
            this.GbPlayer4.Controls.Add(this.BtP46);
            this.GbPlayer4.Controls.Add(this.BtP45);
            this.GbPlayer4.Controls.Add(this.BtP44);
            this.GbPlayer4.Controls.Add(this.BtP43);
            this.GbPlayer4.Controls.Add(this.BtP42);
            this.GbPlayer4.Controls.Add(this.BtP41);
            this.GbPlayer4.Controls.Add(this.LbScore4);
            this.GbPlayer4.Location = new System.Drawing.Point(526, 365);
            this.GbPlayer4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer4.Name = "GbPlayer4";
            this.GbPlayer4.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GbPlayer4.Size = new System.Drawing.Size(382, 115);
            this.GbPlayer4.TabIndex = 231;
            this.GbPlayer4.TabStop = false;
            this.GbPlayer4.Text = "Player 4";
            // 
            // BtP47
            // 
            this.BtP47.Location = new System.Drawing.Point(323, 47);
            this.BtP47.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP47.Name = "BtP47";
            this.BtP47.Size = new System.Drawing.Size(48, 48);
            this.BtP47.TabIndex = 240;
            this.BtP47.UseVisualStyleBackColor = true;
            this.BtP47.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP46
            // 
            this.BtP46.Location = new System.Drawing.Point(272, 47);
            this.BtP46.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP46.Name = "BtP46";
            this.BtP46.Size = new System.Drawing.Size(48, 48);
            this.BtP46.TabIndex = 241;
            this.BtP46.UseVisualStyleBackColor = true;
            this.BtP46.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP45
            // 
            this.BtP45.Location = new System.Drawing.Point(220, 47);
            this.BtP45.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP45.Name = "BtP45";
            this.BtP45.Size = new System.Drawing.Size(48, 48);
            this.BtP45.TabIndex = 237;
            this.BtP45.UseVisualStyleBackColor = true;
            this.BtP45.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP44
            // 
            this.BtP44.Location = new System.Drawing.Point(169, 47);
            this.BtP44.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP44.Name = "BtP44";
            this.BtP44.Size = new System.Drawing.Size(48, 48);
            this.BtP44.TabIndex = 239;
            this.BtP44.UseVisualStyleBackColor = true;
            this.BtP44.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP43
            // 
            this.BtP43.Location = new System.Drawing.Point(117, 47);
            this.BtP43.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP43.Name = "BtP43";
            this.BtP43.Size = new System.Drawing.Size(48, 48);
            this.BtP43.TabIndex = 238;
            this.BtP43.UseVisualStyleBackColor = true;
            this.BtP43.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP42
            // 
            this.BtP42.Location = new System.Drawing.Point(66, 47);
            this.BtP42.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP42.Name = "BtP42";
            this.BtP42.Size = new System.Drawing.Size(48, 48);
            this.BtP42.TabIndex = 236;
            this.BtP42.UseVisualStyleBackColor = true;
            this.BtP42.Click += new System.EventHandler(this.SelectedTile);
            // 
            // BtP41
            // 
            this.BtP41.Location = new System.Drawing.Point(14, 47);
            this.BtP41.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BtP41.Name = "BtP41";
            this.BtP41.Size = new System.Drawing.Size(48, 48);
            this.BtP41.TabIndex = 235;
            this.BtP41.UseVisualStyleBackColor = true;
            this.BtP41.Click += new System.EventHandler(this.SelectedTile);
            // 
            // LbScore4
            // 
            this.LbScore4.AutoSize = true;
            this.LbScore4.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbScore4.Location = new System.Drawing.Point(277, 15);
            this.LbScore4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LbScore4.Name = "LbScore4";
            this.LbScore4.Size = new System.Drawing.Size(86, 34);
            this.LbScore4.TabIndex = 1;
            this.LbScore4.Text = "Score:";
            // 
            // lbTryAgain
            // 
            this.lbTryAgain.AutoSize = true;
            this.lbTryAgain.Font = new System.Drawing.Font("Microsoft Tai Le", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTryAgain.Location = new System.Drawing.Point(803, 486);
            this.lbTryAgain.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbTryAgain.Name = "lbTryAgain";
            this.lbTryAgain.Size = new System.Drawing.Size(133, 36);
            this.lbTryAgain.TabIndex = 232;
            this.lbTryAgain.Text = "Try Again";
            // 
            // PlBoard
            // 
            this.PlBoard.Location = new System.Drawing.Point(21, 25);
            this.PlBoard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.PlBoard.Name = "PlBoard";
            this.PlBoard.Size = new System.Drawing.Size(477, 480);
            this.PlBoard.TabIndex = 233;
            // 
            // tbDefinitions
            // 
            this.tbDefinitions.Location = new System.Drawing.Point(8, 518);
            this.tbDefinitions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbDefinitions.Name = "tbDefinitions";
            this.tbDefinitions.ReadOnly = true;
            this.tbDefinitions.Size = new System.Drawing.Size(479, 53);
            this.tbDefinitions.TabIndex = 234;
            this.tbDefinitions.Text = "";
            // 
            // btEndGame
            // 
            this.btEndGame.Location = new System.Drawing.Point(611, 508);
            this.btEndGame.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btEndGame.Name = "btEndGame";
            this.btEndGame.Size = new System.Drawing.Size(154, 67);
            this.btEndGame.TabIndex = 235;
            this.btEndGame.Text = "End Game";
            this.btEndGame.UseVisualStyleBackColor = true;
            this.btEndGame.Click += new System.EventHandler(this.btEndGame_Click);
            // 
            // GameTimer
            // 
            this.GameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);
            // 
            // RoundTimer
            // 
            this.RoundTimer.Tick += new System.EventHandler(this.RoundTimer_Tick);
            // 
            // lbRoundTimer
            // 
            this.lbRoundTimer.AutoSize = true;
            this.lbRoundTimer.Location = new System.Drawing.Point(489, 518);
            this.lbRoundTimer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbRoundTimer.Name = "lbRoundTimer";
            this.lbRoundTimer.Size = new System.Drawing.Size(110, 16);
            this.lbRoundTimer.TabIndex = 236;
            this.lbRoundTimer.Text = "Round Time left : ";
            // 
            // lbGameTimer
            // 
            this.lbGameTimer.AutoSize = true;
            this.lbGameTimer.Location = new System.Drawing.Point(489, 543);
            this.lbGameTimer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbGameTimer.Name = "lbGameTimer";
            this.lbGameTimer.Size = new System.Drawing.Size(102, 16);
            this.lbGameTimer.TabIndex = 237;
            this.lbGameTimer.Text = "Game Time left :";
            // 
            // Seconds
            // 
            this.Seconds.Tick += new System.EventHandler(this.Seconds_Tick);
            // 
            // FmBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(930, 577);
            this.Controls.Add(this.lbGameTimer);
            this.Controls.Add(this.lbRoundTimer);
            this.Controls.Add(this.btEndGame);
            this.Controls.Add(this.tbDefinitions);
            this.Controls.Add(this.PlBoard);
            this.Controls.Add(this.lbTryAgain);
            this.Controls.Add(this.GbPlayer4);
            this.Controls.Add(this.GbPlayer3);
            this.Controls.Add(this.GbPlayer2);
            this.Controls.Add(this.GbPlayer1);
            this.Controls.Add(this.BtEndRound);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "FmBoard";
            this.Text = "FmBoard";
            this.GbPlayer1.ResumeLayout(false);
            this.GbPlayer1.PerformLayout();
            this.GbPlayer2.ResumeLayout(false);
            this.GbPlayer2.PerformLayout();
            this.GbPlayer3.ResumeLayout(false);
            this.GbPlayer3.PerformLayout();
            this.GbPlayer4.ResumeLayout(false);
            this.GbPlayer4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button BtEndRound;
        private System.Windows.Forms.GroupBox GbPlayer1;
        private System.Windows.Forms.GroupBox GbPlayer2;
        private System.Windows.Forms.GroupBox GbPlayer3;
        private System.Windows.Forms.GroupBox GbPlayer4;
        private System.Windows.Forms.Label LbScore1;
        private System.Windows.Forms.Label LbScore2;
        private System.Windows.Forms.Label LbScore3;
        private System.Windows.Forms.Label LbScore4;
        private System.Windows.Forms.Label lbTryAgain;
        private System.Windows.Forms.Panel PlBoard;
        private System.Windows.Forms.Button BtP17;
        private System.Windows.Forms.Button BtP16;
        private System.Windows.Forms.Button BtP15;
        private System.Windows.Forms.Button BtP14;
        private System.Windows.Forms.Button BtP13;
        private System.Windows.Forms.Button BtP12;
        private System.Windows.Forms.Button BtP11;
        private System.Windows.Forms.Button BtP27;
        private System.Windows.Forms.Button BtP26;
        private System.Windows.Forms.Button BtP25;
        private System.Windows.Forms.Button BtP24;
        private System.Windows.Forms.Button BtP23;
        private System.Windows.Forms.Button BtP22;
        private System.Windows.Forms.Button BtP21;
        private System.Windows.Forms.Button BtP37;
        private System.Windows.Forms.Button BtP36;
        private System.Windows.Forms.Button BtP35;
        private System.Windows.Forms.Button BtP34;
        private System.Windows.Forms.Button BtP33;
        private System.Windows.Forms.Button BtP32;
        private System.Windows.Forms.Button BtP31;
        private System.Windows.Forms.Button BtP47;
        private System.Windows.Forms.Button BtP46;
        private System.Windows.Forms.Button BtP45;
        private System.Windows.Forms.Button BtP44;
        private System.Windows.Forms.Button BtP43;
        private System.Windows.Forms.Button BtP42;
        private System.Windows.Forms.Button BtP41;
        private System.Windows.Forms.RichTextBox tbDefinitions;
        private System.Windows.Forms.Button btEndGame;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Timer RoundTimer;
        private System.Windows.Forms.Label lbRoundTimer;
        private System.Windows.Forms.Label lbGameTimer;
        private System.Windows.Forms.Timer Seconds;
    }
}