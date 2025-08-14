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
    public partial class FmMenu : Form
    {
        public FmMenu()
        {
            InitializeComponent();

        }

        private void BtExit_Click(object sender, EventArgs e) // closes the app
        {
            Close();
        }

        private void BtPlay_Click(object sender, EventArgs e) // opens FmPlay form
        {
            FmPlay FmPlayMenu = new FmPlay();
            this.Hide();
            FmPlayMenu.ShowDialog();
            this.Show();
        }

        private void BtSign_Click(object sender, EventArgs e) // opens the leaderboard form
        {
            Leaderboard FmLeaderb = new Leaderboard();
            this.Hide();
            FmLeaderb.ShowDialog();
            this.Show();
        }

        private void BtSettings_Click(object sender, EventArgs e) // opens the settings form
        {
            FmSettings FmSettingscreen = new FmSettings();
            this.Hide();
            FmSettingscreen.ShowDialog();
            this.Show();
        }

        private void FmMenu_Load(object sender, EventArgs e) // creates a database
        {
            Database database = new Database();
            try // creates a database if not already created
            {
                database.ExecuteSql("CREATE TABLE PreviousGames(GameId INTEGER, Winner VARCHAR(MAX), NoOfPlayers INTEGER, WinnerScore INTEGER, Primary key(GameId))");
            }
            catch // if the database is already created. 
            {

            }
            

        }

        private void LbScrabble_Click(object sender, EventArgs e)
        {

        }
    }
}
