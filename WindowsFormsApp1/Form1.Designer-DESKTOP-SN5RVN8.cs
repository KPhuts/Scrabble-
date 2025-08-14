namespace WindowsFormsApp1
{
    partial class FmMenu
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
            this.BtPlay = new System.Windows.Forms.Button();
            this.BtSettings = new System.Windows.Forms.Button();
            this.BtExit = new System.Windows.Forms.Button();
            this.BtSign = new System.Windows.Forms.Button();
            this.LbScrabble = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // BtPlay
            // 
            this.BtPlay.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtPlay.Location = new System.Drawing.Point(486, 236);
            this.BtPlay.Margin = new System.Windows.Forms.Padding(4);
            this.BtPlay.Name = "BtPlay";
            this.BtPlay.Size = new System.Drawing.Size(228, 105);
            this.BtPlay.TabIndex = 0;
            this.BtPlay.Text = "Play";
            this.BtPlay.UseVisualStyleBackColor = true;
            this.BtPlay.Click += new System.EventHandler(this.BtPlay_Click);
            // 
            // BtSettings
            // 
            this.BtSettings.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtSettings.Location = new System.Drawing.Point(486, 387);
            this.BtSettings.Margin = new System.Windows.Forms.Padding(4);
            this.BtSettings.Name = "BtSettings";
            this.BtSettings.Size = new System.Drawing.Size(228, 105);
            this.BtSettings.TabIndex = 1;
            this.BtSettings.Text = "Settings";
            this.BtSettings.UseVisualStyleBackColor = true;
            this.BtSettings.Click += new System.EventHandler(this.BtSettings_Click);
            // 
            // BtExit
            // 
            this.BtExit.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtExit.Location = new System.Drawing.Point(13, 610);
            this.BtExit.Margin = new System.Windows.Forms.Padding(4);
            this.BtExit.Name = "BtExit";
            this.BtExit.Size = new System.Drawing.Size(228, 105);
            this.BtExit.TabIndex = 2;
            this.BtExit.Text = "Exit";
            this.BtExit.UseVisualStyleBackColor = true;
            this.BtExit.Click += new System.EventHandler(this.BtExit_Click);
            // 
            // BtSign
            // 
            this.BtSign.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtSign.Location = new System.Drawing.Point(486, 539);
            this.BtSign.Margin = new System.Windows.Forms.Padding(4);
            this.BtSign.Name = "BtSign";
            this.BtSign.Size = new System.Drawing.Size(228, 105);
            this.BtSign.TabIndex = 3;
            this.BtSign.Text = "Sign in";
            this.BtSign.UseVisualStyleBackColor = true;
            this.BtSign.Click += new System.EventHandler(this.BtSign_Click);
            // 
            // LbScrabble
            // 
            this.LbScrabble.AutoSize = true;
            this.LbScrabble.Font = new System.Drawing.Font("Microsoft Tai Le", 72F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbScrabble.Location = new System.Drawing.Point(387, 65);
            this.LbScrabble.Name = "LbScrabble";
            this.LbScrabble.Size = new System.Drawing.Size(520, 152);
            this.LbScrabble.TabIndex = 4;
            this.LbScrabble.Text = "Scrabble";
            this.LbScrabble.Click += new System.EventHandler(this.LbScrabble_Click);
            // 
            // FmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1200, 728);
            this.Controls.Add(this.LbScrabble);
            this.Controls.Add(this.BtSign);
            this.Controls.Add(this.BtExit);
            this.Controls.Add(this.BtSettings);
            this.Controls.Add(this.BtPlay);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FmMenu";
            this.Text = "FmMenu";
            this.Load += new System.EventHandler(this.FmMenu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtPlay;
        private System.Windows.Forms.Button BtSettings;
        private System.Windows.Forms.Button BtExit;
        private System.Windows.Forms.Button BtSign;
        private System.Windows.Forms.Label LbScrabble;
    }
}

