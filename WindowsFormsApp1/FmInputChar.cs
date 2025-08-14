using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FmInputChar : Form
    {
        public FmInputChar()
        {
            InitializeComponent();
            lbTryAgain.Hide();
        }
        public static string BlankLetter; // creates a public variable for use in FmBoard

        private void btConfirm_Click(object sender, EventArgs e) // validates the users input to check if it is a character and is A-Z
        {
           if(tbLetterInput.Text.Length == 1 && Regex.IsMatch(tbLetterInput.Text, @"^[a-zA-Z]+$"))
           {
                BlankLetter = tbLetterInput.Text.ToUpper();
                Close();
           }
           else // if it not a character Try again is displayed 
           {
                lbTryAgain.Show();
           }

        }
    }
}
