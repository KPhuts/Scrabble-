using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FmPlay : Form
    {
        // public variables which will be used in Fmboard
        public static string Player1 = string.Empty;
        public static string Player2 = string.Empty;
        public static string Player3 = string.Empty;
        public static string Player4 = string.Empty;
        public static int NoOfPlayers;
        public static int vRoundTimer = 0;
        public static int vGameTimer = 0;

        public FmPlay()
        {
            InitializeComponent();
            btStart.Hide();
        }

        private void BtExit_Click(object sender, EventArgs e) // closes the form
        {
            Close();
        }

        private void cbNumberofPlayers_SelectedIndexChanged(object sender, EventArgs e) // displays the text boxes depending on the ammount of players displayed
        {
           if (cbNumberofPlayers.SelectedIndex == 2)
           {
                lbPlayer3.Show();
                tbPlayer3Name.Show();
                lbPlayerName3.Show();
                lbPlayer4.Show();
                tbPlayer4Name.Show();
                lbPlayerName4.Show();
                Player3 = "0";
                Player4 = "0";
           } 
           else if (cbNumberofPlayers.SelectedIndex == 1)
           {
                lbPlayer3.Show();
                tbPlayer3Name.Show();
                lbPlayerName3.Show();
                lbPlayer4.Hide();
                tbPlayer4Name.Hide();
                lbPlayerName4.Hide();
                Player4 = "0";
                Player3 = string.Empty;
            }
           else
           {
                lbPlayer3.Hide();
                tbPlayer3Name.Hide();
                lbPlayerName3.Hide();
                lbPlayer4.Hide();
                tbPlayer4Name.Hide();
                lbPlayerName4.Hide();
                Player4 = string.Empty;
                Player3 = string.Empty;


           }
           

            lbPlayerName4.Text = "Player 4: " + cbNumberofPlayers.SelectedIndex;
        }

        private void lbPlayers_Click(object sender, EventArgs e)
        {

        }

        private void tbPlayer1Name_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPlayer2Name_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
 
        }

        private void tbPlayer4Name_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btSaveGameSettings_Click(object sender, EventArgs e)  // saves the settings of the game (number of players and timers also displays the start button if everything is filled out correctly
        {
            if (cbNumberofPlayers.SelectedIndex != -1 && cbGameTimeLimit.SelectedIndex != -1 && cbRoundTimer.SelectedIndex != -1)
            {
                NoOfPlayers = int.Parse(cbNumberofPlayers.SelectedItem.ToString());
                Player1 = tbPlayer1Name.Text;
                lbPlayerName1.Text = "Player 1: " + Player1;
                Player2 = tbPlayer2Name.Text;
                lbPlayerName2.Text = "Player 2: " + Player2;
                Player3 = tbPlayer3Name.Text;
                lbPlayerName3.Text = "Player 3: " + Player3;
                Player4 = tbPlayer4Name.Text;
                lbPlayerName4.Text = "Player 4: " + Player4;
                lbCurrentRoundTimer.Text = "Round Time Limit: " + cbRoundTimer.Text;
                lbCurrentTimeLimit.Text = "Game Time Limit: " + cbGameTimeLimit.Text;
                if( cbGameTimeLimit.SelectedIndex == 0 )
                {
                    vGameTimer = 0;
                }
                else if (cbGameTimeLimit.SelectedIndex == 1)
                {
                    vGameTimer = 15;
                }
                else if (cbGameTimeLimit.SelectedIndex == 2)
                {
                    vGameTimer = 30;
                }
                else if (cbGameTimeLimit.SelectedIndex == 3)
                {
                    vGameTimer = 60;
                }
                if (cbRoundTimer.SelectedIndex == 0)
                {
                    vRoundTimer = 0;
                }
                else if (cbRoundTimer.SelectedIndex == 1)
                {
                    vRoundTimer = 30;
                }
                else if (cbRoundTimer.SelectedIndex == 2)
                {
                    vRoundTimer = 60;
                }
                else if (cbRoundTimer.SelectedIndex == 3)
                {
                    vRoundTimer = 120;
                }

                if (Player1 != string.Empty || Player2 != string.Empty || Player3 != string.Empty || Player4 != string.Empty)
                {
                    btStart.Show();
                }
            }
        }
        private void btStart_Click(object sender, EventArgs e) // starts the game/ opens FmBoard
        {
            FmBoard FmPlayBoard = new FmBoard();
            this.Hide();
            FmPlayBoard.ShowDialog();
            this.Show();
        }
    }
}
