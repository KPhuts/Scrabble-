using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FmWinner : Form
    {
        Database database = new Database();
        public FmWinner()
        {
            InitializeComponent(); // sets the order of the winners through an array and the functions it has
            int no1 = FmBoard.player1Score;
            int no2 = FmBoard.player2Score;
            int no3 = FmBoard.player3Score;
            int no4 = FmBoard.player4Score;
            int[] order = {no1,no2,no3,no4 };
            string winnername = string.Empty;
            string name2 = string.Empty;
            string name3 = string.Empty;
            string name4 = string.Empty;
            Array.Sort(order);
            Array.Reverse(order);

            if (order[0] == no1)
            {
                winnername = FmPlay.Player1;
            }
            else if (order[0] == no2)
            {
                winnername = FmPlay.Player2;
            }
            else if (order[0] == no3)
            {
                winnername = FmPlay.Player3;
            }
            else if (order[0] == no4)
            {
                winnername = FmPlay.Player4;
            }
            if (order[1] == no1)
            {
                name2 = FmPlay.Player1;
            }
            else if (order[1] == no2)
            {
                name2 = FmPlay.Player2;
            }
            else if (order[1] == no3)
            {
                name2 = FmPlay.Player3;
            }
            else if (order[1] == no4)
            {
                name2 = FmPlay.Player4;
            }
            if (order[2] == no1)
            {
                name3 = FmPlay.Player1;
            }
            else if (order[2] == no2)
            {
                name3 = FmPlay.Player2;
            }
            else if (order[2] == no3)
            {
                name3 = FmPlay.Player3;
            }
            else if (order[2] == no4)
            {
                name3 = FmPlay.Player4;
            }
            if (order[3] == no1)
            {
                name4 = FmPlay.Player1;
            }
            else if (order[3] == no2)
            {
                name4 = FmPlay.Player2;
            }
            else if (order[3] == no3)
            {
                name4 = FmPlay.Player3;
            }
            else if (order[3] == no4)
            {
                name4 = FmPlay.Player4;
            }
            if (FmPlay.Player3 == string.Empty)
            {
                lb3rd.Hide();
            }
            if (FmPlay.Player4 == string.Empty)
            {
                lb4th.Hide();
            }

            lb1st.Text = "Winner : " + winnername; 
            lb2nd.Text = "2nd : " + name2;
            lb3rd.Text = "3rd : " + name3;
            lb4th.Text = "3th : " + name4;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtExit_Click(object sender, EventArgs e) // closes the form and opens the main menu form 
        {
            FmMenu FmMenuend = new FmMenu();
            this.Hide();
            FmMenuend.ShowDialog();
            Close();
        }

        private void btSavescores_Click(object sender, EventArgs e) // saves the stats of the game as well as get new 
        {
            int no1 = FmBoard.player1Score;
            int no2 = FmBoard.player2Score;
            int no3 = FmBoard.player3Score;
            int no4 = FmBoard.player4Score;
            int high = Math.Max(Math.Max(Math.Max(no1, no2), no3), no4);
            string winnername = string.Empty;
            if(high == no1)
            {
                winnername = FmPlay.Player1;
            }
            else if (high == no2)
            {
                winnername = FmPlay.Player2;
            }
            else if (high == no3)
            {
                winnername = FmPlay.Player3;
            }
            else
            {
                winnername = FmPlay.Player4;
            }

            int ID = Autoincrement();
            string newwinnername = "'" + winnername + "'";
            database.ExecuteSql("INSERT INTO PreviousGames VALUES("+ ID + "," + newwinnername +"," + FmPlay.NoOfPlayers + "," + high + ")");
            btSavescores.Enabled = false;
        }

        private void btLeader_Click(object sender, EventArgs e) //  opens up the leaderboard form
        {
            Leaderboard FmLeaderb = new Leaderboard();
            this.Hide();
            FmLeaderb.ShowDialog();
            Close();
        }
        private int Autoincrement()  // counts the number of games played and increments it by one in order to create a unique id 
        {
            int newid = 0;
            PreviousGames Games = new PreviousGames();
            var GamesList = Games.GetGames();
            foreach(var Game in GamesList)
            {
                newid++;
            }
            newid++;

            return newid;
        }
    }
}
