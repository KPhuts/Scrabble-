using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Leaderboard : Form
    {
        public Leaderboard()
        {
            InitializeComponent();
            DataSet dataSet = new DataSet(); // uses the grid view to display database.
            string databaselocation = Environment.GetEnvironmentVariable("DbGamesPlayed.mdf");
            string connectionString = $"Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog={databaselocation};Integrated Security=True;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            string SelectQuery = "SELECT * FROM PreviousGames";

            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(SelectQuery, sqlConnection);

            sqlDataAdapter.Fill(dataSet, "PreviousGames");
            dataGridView1.DataSource = dataSet.Tables["PreviousGames"];
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtExit_Click(object sender, EventArgs e) // closes the form
        {
            Close();
        }
    }
}
