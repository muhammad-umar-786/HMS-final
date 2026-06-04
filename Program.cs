using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HMS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            SQLiteConnection con = new SQLiteConnection("Data Source=Hotel1.db;Version=3;");

            con.Open();

            string roomsTable = @"
            CREATE TABLE IF NOT EXISTS Rooms(
                RoomNo TEXT PRIMARY KEY,
                RoomType TEXT,
                Price REAL,
                Status TEXT
            );";

            SQLiteCommand cmd1 = new SQLiteCommand(roomsTable, con);

            cmd1.ExecuteNonQuery();

            string bookingsTable = @"
            CREATE TABLE IF NOT EXISTS Bookings(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerName TEXT,
                CNIC TEXT,
                Phone TEXT,
                RoomNo TEXT,
                CheckInDate TEXT,
                CheckOutDate TEXT,
                StayDays INTEGER,
                TotalBill REAL,
                Status TEXT
            );";

            SQLiteCommand cmd2 = new SQLiteCommand(bookingsTable, con);

            cmd2.ExecuteNonQuery();

            string usersTable = @"
            CREATE TABLE IF NOT EXISTS Users(
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT,
                Password TEXT,
                Role TEXT
            );";

            SQLiteCommand cmd3 = new SQLiteCommand(usersTable, con);

            cmd3.ExecuteNonQuery();

            string insertAdmin = @"
            INSERT INTO Users
            (Username, Password, Role)

            SELECT
            'admin',
            '123',
            'Admin'

            WHERE NOT EXISTS(
                SELECT 1 FROM Users
                WHERE Username='admin'
            );";

            SQLiteCommand cmd4 = new SQLiteCommand(insertAdmin, con);

            cmd4.ExecuteNonQuery();

            string insertWaiter = @"
            INSERT INTO Users (Username, Password, Role)
            SELECT 'waiter', '456', 'Waiter'
            WHERE NOT EXISTS(SELECT 1 FROM Users WHERE Username='waiter');";

            SQLiteCommand cmd5 = new SQLiteCommand(insertWaiter, con);

            cmd5.ExecuteNonQuery();

            string insertUser = @"
            INSERT INTO Users (Username, Password, Role)
            SELECT 'user', '789', 'User'
            WHERE NOT EXISTS(SELECT 1 FROM Users WHERE Username='user1');";
            SQLiteCommand cmd6 = new SQLiteCommand(insertUser, con);

            cmd6.ExecuteNonQuery();

            con.Close();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new LoginForm());
        }
    }
}