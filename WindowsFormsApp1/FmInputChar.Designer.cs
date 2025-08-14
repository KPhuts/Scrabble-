namespace WindowsFormsApp1
{
    partial class FmInputChar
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
            this.tbLetterInput = new System.Windows.Forms.TextBox();
            this.btConfirm = new System.Windows.Forms.Button();
            this.lbLetter = new System.Windows.Forms.Label();
            this.lbTryAgain = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tbLetterInput
            // 
            this.tbLetterInput.Font = new System.Drawing.Font("Microsoft Tai Le", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLetterInput.Location = new System.Drawing.Point(50, 105);
            this.tbLetterInput.Name = "tbLetterInput";
            this.tbLetterInput.Size = new System.Drawing.Size(276, 58);
            this.tbLetterInput.TabIndex = 0;
            // 
            // btConfirm
            // 
            this.btConfirm.Location = new System.Drawing.Point(213, 182);
            this.btConfirm.Name = "btConfirm";
            this.btConfirm.Size = new System.Drawing.Size(138, 60);
            this.btConfirm.TabIndex = 1;
            this.btConfirm.Text = "Confirm";
            this.btConfirm.UseVisualStyleBackColor = true;
            this.btConfirm.Click += new System.EventHandler(this.btConfirm_Click);
            // 
            // lbLetter
            // 
            this.lbLetter.AutoSize = true;
            this.lbLetter.Font = new System.Drawing.Font("Microsoft Tai Le", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLetter.Location = new System.Drawing.Point(43, 30);
            this.lbLetter.Name = "lbLetter";
            this.lbLetter.Size = new System.Drawing.Size(361, 47);
            this.lbLetter.TabIndex = 2;
            this.lbLetter.Text = "Please enter a letter :";
            // 
            // lbTryAgain
            // 
            this.lbTryAgain.AutoSize = true;
            this.lbTryAgain.Font = new System.Drawing.Font("Microsoft Tai Le", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTryAgain.Location = new System.Drawing.Point(28, 198);
            this.lbTryAgain.Name = "lbTryAgain";
            this.lbTryAgain.Size = new System.Drawing.Size(127, 34);
            this.lbTryAgain.TabIndex = 3;
            this.lbTryAgain.Text = "Try Again";
            // 
            // FmInputChar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(410, 254);
            this.Controls.Add(this.lbTryAgain);
            this.Controls.Add(this.lbLetter);
            this.Controls.Add(this.btConfirm);
            this.Controls.Add(this.tbLetterInput);
            this.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FmInputChar";
            this.Text = "FmInputChar";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbLetterInput;
        private System.Windows.Forms.Button btConfirm;
        private System.Windows.Forms.Label lbLetter;
        private System.Windows.Forms.Label lbTryAgain;
    }
}