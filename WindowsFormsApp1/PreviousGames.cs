using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    class Previous
    {
        public int GameId { get; set; }
        public string Winner { get; set; }
        public int NoOfPlayers { get; set; }
        public int WinnerScore { get; set; }

    }
    class PreviousGames : Database
    {
        public List<Previous> GetGames() // allows for search queries using the table
        {
            List<Previous> Games = new List<Previous>();
            var cmd = CreateSqlCommand();

            cmd.CommandText = "SELECT * FROM PreviousGames";

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int gameid = reader.GetInt32(0);
                string winner = reader.GetString(1);
                int noofplayers = reader.GetInt32(2);
                int winnerscore = reader.GetInt32(3);
                Previous previous = new Previous();
                previous.GameId = gameid;
                previous.Winner = winner;
                previous.NoOfPlayers = noofplayers;
                previous.WinnerScore = winnerscore;
                Games.Add(previous);
            }

            return Games;
        }

    }
}
