using System;
using System.Data.SQLite;
using System.IO;

namespace HMS
{
    // Connection Class
    internal class DatabaseConnection
    {
        private static string dbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Hotel1.db");

        public static SQLiteConnection con =
            new SQLiteConnection($"Data Source={dbPath};Version=3;");

        public static void CreateTables()
        {
            con.Open();

            string usersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT,
                    Password TEXT,
                    Role TEXT
                );";

            SQLiteCommand cmd = new SQLiteCommand(usersTable, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}