using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace WindowsFormsApp1
{
    class Database
    {
        private SqlConnection sqlConnection = null;

        public Database() // creates and opens a connection string 
        {
            string databaselocation = Environment.GetEnvironmentVariable("DbGamesPlayed.mdf");
            string connectionString = $"Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog={databaselocation};Integrated Security=True;";
            sqlConnection = new SqlConnection(connectionString); 

            sqlConnection.Open();
        }


        public void ExecuteSql(string sql) // function that allows for quick access to sql queries
        {
            var cmd = CreateSqlCommand();
            cmd.Connection = sqlConnection;
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        public SqlCommand CreateSqlCommand() 
        {
            return sqlConnection.CreateCommand();
        }

    
    }

}
