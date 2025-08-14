namespace WindowsFormsApp1
{
    partial class FmSettings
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
            this.LbScrabble = new System.Windows.Forms.Label();
            this.BtHowTP = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BtExit
            // 
            this.BtExit.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtExit.Location = new System.Drawing.Point(9, 390);
            this.BtExit.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.BtExit.Name = "BtExit";
            this.BtExit.Size = new System.Drawing.Size(145, 67);
            this.BtExit.TabIndex = 3;
            this.BtExit.Text = "Exit";
            this.BtExit.UseVisualStyleBackColor = true;
            this.BtExit.Click += new System.EventHandler(this.BtExit_Click);
            // 
            // LbScrabble
            // 
            this.LbScrabble.AutoSize = true;
            this.LbScrabble.Font = new System.Drawing.Font("Microsoft Tai Le", 72F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbScrabble.Location = new System.Drawing.Point(261, 41);
            this.LbScrabble.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LbScrabble.Name = "LbScrabble";
            this.LbScrabble.Size = new System.Drawing.Size(492, 152);
            this.LbScrabble.TabIndex = 5;
            this.LbScrabble.Text = "Settings";
            // 
            // BtHowTP
            // 
            this.BtHowTP.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtHowTP.Location = new System.Drawing.Point(310, 151);
            this.BtHowTP.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.BtHowTP.Name = "BtHowTP";
            this.BtHowTP.Size = new System.Drawing.Size(145, 67);
            this.BtHowTP.TabIndex = 6;
            this.BtHowTP.Text = "How to play";
            this.BtHowTP.UseVisualStyleBackColor = true;
            this.BtHowTP.Click += new System.EventHandler(this.BtHowTP_Click);
            // 
            // FmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(764, 465);
            this.Controls.Add(this.BtHowTP);
            this.Controls.Add(this.LbScrabble);
            this.Controls.Add(this.BtExit);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "FmSettings";
            this.Text = "FmSettings";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtExit;
        private System.Windows.Forms.Label LbScrabble;
        private System.Windows.Forms.Button BtHowTP;
    }
}