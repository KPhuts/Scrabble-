namespace WindowsFormsApp1
{
    partial class FmWinner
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
            this.lbWinner = new System.Windows.Forms.Label();
            this.lb1st = new System.Windows.Forms.Label();
            this.lb2nd = new System.Windows.Forms.Label();
            this.lb3rd = new System.Windows.Forms.Label();
            this.lb4th = new System.Windows.Forms.Label();
            this.BtExit = new System.Windows.Forms.Button();
            this.btSavescores = new System.Windows.Forms.Button();
            this.btLeader = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbWinner
            // 
            this.lbWinner.AutoSize = true;
            this.lbWinner.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWinner.Location = new System.Drawing.Point(511, 93);
            this.lbWinner.Name = "lbWinner";
            this.lbWinner.Size = new System.Drawing.Size(323, 51);
            this.lbWinner.TabIndex = 0;
            this.lbWinner.Text = "I found a winner ";
            this.lbWinner.Click += new System.EventHandler(this.label1_Click);
            // 
            // lb1st
            // 
            this.lb1st.AutoSize = true;
            this.lb1st.Location = new System.Drawing.Point(152, 233);
            this.lb1st.Name = "lb1st";
            this.lb1st.Size = new System.Drawing.Size(84, 25);
            this.lb1st.TabIndex = 1;
            this.lb1st.Text = "Winner :";
            // 
            // lb2nd
            // 
            this.lb2nd.AutoSize = true;
            this.lb2nd.Location = new System.Drawing.Point(152, 313);
            this.lb2nd.Name = "lb2nd";
            this.lb2nd.Size = new System.Drawing.Size(55, 25);
            this.lb2nd.TabIndex = 2;
            this.lb2nd.Text = "2nd :";
            // 
            // lb3rd
            // 
            this.lb3rd.AutoSize = true;
            this.lb3rd.Location = new System.Drawing.Point(152, 410);
            this.lb3rd.Name = "lb3rd";
            this.lb3rd.Size = new System.Drawing.Size(56, 25);
            this.lb3rd.TabIndex = 3;
            this.lb3rd.Text = "3rd : ";
            // 
            // lb4th
            // 
            this.lb4th.AutoSize = true;
            this.lb4th.Location = new System.Drawing.Point(152, 489);
            this.lb4th.Name = "lb4th";
            this.lb4th.Size = new System.Drawing.Size(50, 25);
            this.lb4th.TabIndex = 4;
            this.lb4th.Text = "4th :";
            // 
            // BtExit
            // 
            this.BtExit.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtExit.Location = new System.Drawing.Point(959, 609);
            this.BtExit.Margin = new System.Windows.Forms.Padding(4);
            this.BtExit.Name = "BtExit";
            this.BtExit.Size = new System.Drawing.Size(228, 105);
            this.BtExit.TabIndex = 6;
            this.BtExit.Text = "Exit";
            this.BtExit.UseVisualStyleBackColor = true;
            this.BtExit.Click += new System.EventHandler(this.BtExit_Click);
            // 
            // btSavescores
            // 
            this.btSavescores.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSavescores.Location = new System.Drawing.Point(959, 496);
            this.btSavescores.Margin = new System.Windows.Forms.Padding(4);
            this.btSavescores.Name = "btSavescores";
            this.btSavescores.Size = new System.Drawing.Size(228, 105);
            this.btSavescores.TabIndex = 7;
            this.btSavescores.Text = "Save Scores";
            this.btSavescores.UseVisualStyleBackColor = true;
            this.btSavescores.Click += new System.EventHandler(this.btSavescores_Click);
            // 
            // btLeader
            // 
            this.btLeader.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btLeader.Location = new System.Drawing.Point(959, 383);
            this.btLeader.Margin = new System.Windows.Forms.Padding(4);
            this.btLeader.Name = "btLeader";
            this.btLeader.Size = new System.Drawing.Size(228, 105);
            this.btLeader.TabIndex = 8;
            this.btLeader.Text = "Leaderboard";
            this.btLeader.UseVisualStyleBackColor = true;
            this.btLeader.Click += new System.EventHandler(this.btLeader_Click);
            // 
            // FmWinner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1200, 727);
            this.Controls.Add(this.btLeader);
            this.Controls.Add(this.btSavescores);
            this.Controls.Add(this.BtExit);
            this.Controls.Add(this.lb4th);
            this.Controls.Add(this.lb3rd);
            this.Controls.Add(this.lb2nd);
            this.Controls.Add(this.lb1st);
            this.Controls.Add(this.lbWinner);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FmWinner";
            this.Text = "FmWinner";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbWinner;
        private System.Windows.Forms.Label lb1st;
        private System.Windows.Forms.Label lb2nd;
        private System.Windows.Forms.Label lb3rd;
        private System.Windows.Forms.Label lb4th;
        private System.Windows.Forms.Button BtExit;
        private System.Windows.Forms.Button btSavescores;
        private System.Windows.Forms.Button btLeader;
    }
}