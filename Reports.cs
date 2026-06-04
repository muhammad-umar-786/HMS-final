using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HMS
{
    public partial class Reports : Form
    {
        // Constructor
        public Reports()
        {
            InitializeComponent();
        }

        // Load all report data
        private void LoadReports()
        {
            try
            {
                // Open database connection
                DatabaseConnection.con.Open();

                // ==========================
                // STATISTICS CARDS
                // ==========================

                // Total Customers (all bookings)
                SQLiteCommand cmd1 = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Bookings",
                    DatabaseConnection.con);

                lblCustomers.Text =
                    cmd1.ExecuteScalar().ToString();

                // Total Available Rooms
                SQLiteCommand cmd2 = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Rooms WHERE Status='Available'",
                    DatabaseConnection.con);

                lblAvailable.Text =
                    cmd2.ExecuteScalar().ToString();

                // Total Occupied Rooms
                SQLiteCommand cmd3 = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Rooms WHERE Status='Occupied'",
                    DatabaseConnection.con);

                lblBooked.Text =
                    cmd3.ExecuteScalar().ToString();

                // ==========================
                // AVAILABLE ROOMS TABLE
                // ==========================

                SQLiteDataAdapter da1 =
                    new SQLiteDataAdapter(
                    "SELECT RoomNo AS [Room No], " +
                    "RoomType AS [Type], " +
                    "Price AS [Price (Rs)] " +
                    "FROM Rooms " +
                    "WHERE Status='Available' " +
                    "ORDER BY RoomNo",
                    DatabaseConnection.con);

                DataTable dt1 = new DataTable();

                da1.Fill(dt1);

                dgvAvailable.DataSource = dt1;

                // ==========================
                // BOOKINGS TABLE
                // ==========================

                SQLiteDataAdapter da2 =
                    new SQLiteDataAdapter(
                    "SELECT RoomNo AS [Room No], " +
                    "CustomerName AS [Customer], " +
                    "CheckInDate AS [Check-In], " +
                    "Status " +
                    "FROM Bookings " +
                    "ORDER BY CheckInDate DESC",
                    DatabaseConnection.con);

                DataTable dt2 = new DataTable();

                da2.Fill(dt2);

                dgvBooked.DataSource = dt2;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading reports:\n" + ex.Message,
                    "Reports Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Always close connection
                if (DatabaseConnection.con.State ==
                    System.Data.ConnectionState.Open)

                    DatabaseConnection.con.Close();
            }
        }

        // Form Load Event
        private void Reports_Load(object sender, EventArgs e)
        {
            // Load reports when form opens
            LoadReports();
        }

        // Refresh Button Event
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Reload latest report data
            LoadReports();
        }

        // Empty Events (Currently Unused)
        private void lblPanelAvailable_Click(object sender, EventArgs e)
        {

        }

        private void lblCustomers_Click(object sender, EventArgs e)
        {

        }
    }
}