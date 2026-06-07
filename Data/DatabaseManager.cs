using System;
using System.Data;
using System.Data.SqlClient;

namespace DecodeVaultApp.Data
{
    public static class DatabaseManager
    {
        private static readonly string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=DecodeVaultDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            return connection;
        }
    }
}