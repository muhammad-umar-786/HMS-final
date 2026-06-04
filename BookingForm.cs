using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HMS
{
    public partial class BookingForm : Form
    {
        // Constructor
        public BookingForm()
        {
            InitializeComponent();
        }

        // Load all booking records into DataGridView
        private void LoadBookings()
        {
            DatabaseConnection.con.Open();

            SQLiteDataAdapter da = new SQLiteDataAdapter(
                "SELECT * FROM Bookings",
                DatabaseConnection.con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvBookings.DataSource = dt;

            DatabaseConnection.con.Close();
        }

        // Load only available room numbers into ComboBox
        private void LoadRooms()
        {
            cmbRoomNo.Items.Clear();

            DatabaseConnection.con.Open();

            SQLiteCommand cmd = new SQLiteCommand(
                "SELECT RoomNo FROM Rooms WHERE Status='Available'",
                DatabaseConnection.con);

            SQLiteDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
                cmbRoomNo.Items.Add(dr["RoomNo"].ToString());

            dr.Close();
            DatabaseConnection.con.Close();
        }

        // Form Load Event
        private void BookingForm_Load(object sender, EventArgs e)
        {
            DatabaseConnection.con.Open();

            // Create Rooms table if it does not exist
            new SQLiteCommand(@"
                CREATE TABLE IF NOT EXISTS Rooms(
                RoomNo TEXT PRIMARY KEY,
                RoomType TEXT,
                Price REAL,
                Status TEXT
            );", DatabaseConnection.con).ExecuteNonQuery();

            // Create Bookings table if it does not exist
            new SQLiteCommand(@"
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
            );", DatabaseConnection.con).ExecuteNonQuery();

            DatabaseConnection.con.Close();

            // Load data
            LoadRooms();
            LoadBookings();
        }

        // Book Room Button Click Event
        private void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseConnection.con.Open();

                // Get selected room number
                string selectedRoom = cmbRoomNo.Text.Trim();

                // Check if room exists and is available
                SQLiteCommand existCmd = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Rooms WHERE RoomNo=@r AND Status='Available'",
                    DatabaseConnection.con);

                existCmd.Parameters.AddWithValue("@r", selectedRoom);

                int roomExists =
                    Convert.ToInt32(existCmd.ExecuteScalar());

                if (roomExists == 0)
                {
                    MessageBox.Show(
                        "This room is not available or does not exist in the system! Please select another room.",
                        "Room Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    DatabaseConnection.con.Close();
                    LoadRooms();
                    return;
                }

                // Get check-in and check-out dates
                DateTime inDate = dtpCheckIn.Value.Date;
                DateTime outDate = dtpCheckOut.Value.Date;

                // Validate dates
                if (outDate <= inDate)
                {
                    MessageBox.Show("Check-out must be after check-in!");
                    DatabaseConnection.con.Close();
                    return;
                }

                // Check for overlapping bookings (Double Booking Prevention)
                SQLiteCommand overlapCmd = new SQLiteCommand(@"
                    SELECT COUNT(*) FROM Bookings
                    WHERE RoomNo      = @r
                    AND Status        = 'Active'
                    AND CheckInDate   < @out
                    AND CheckOutDate  > @in",
                    DatabaseConnection.con);

                overlapCmd.Parameters.AddWithValue("@r", selectedRoom);
                overlapCmd.Parameters.AddWithValue("@in",
                    inDate.ToString("yyyy-MM-dd"));
                overlapCmd.Parameters.AddWithValue("@out",
                    outDate.ToString("yyyy-MM-dd"));

                int conflict =
                    Convert.ToInt32(overlapCmd.ExecuteScalar());

                // If booking conflict exists
                if (conflict > 0)
                {
                    MessageBox.Show(
                        "This room is already booked for the selected dates! Please choose different dates or a different room.",
                        "Double Booking Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    DatabaseConnection.con.Close();
                    return;
                }

                // Fetch room price
                string priceQ =
                    "SELECT Price FROM Rooms WHERE RoomNo=@RoomNo";

                SQLiteCommand pCmd =
                    new SQLiteCommand(priceQ, DatabaseConnection.con);

                pCmd.Parameters.AddWithValue("@RoomNo", selectedRoom);

                double price =
                    Convert.ToDouble(pCmd.ExecuteScalar());

                // Calculate stay days and bill
                int days = (outDate - inDate).Days;
                double bill = days * price;

                // Insert booking record
                string insert = @"INSERT INTO Bookings
                (CustomerName,CNIC,Phone,RoomNo,
                 CheckInDate,CheckOutDate,
                 StayDays,TotalBill,Status)
                VALUES
                (@n,@c,@p,@r,@in,@out,@d,@b,'Active')";

                SQLiteCommand cmd =
                    new SQLiteCommand(insert, DatabaseConnection.con);

                cmd.Parameters.AddWithValue("@n", txtCustomerName.Text);
                cmd.Parameters.AddWithValue("@c", txtCNIC.Text);
                cmd.Parameters.AddWithValue("@p", txtPhone.Text);
                cmd.Parameters.AddWithValue("@r", selectedRoom);
                cmd.Parameters.AddWithValue("@in",
                    inDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@out",
                    outDate.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@d", days);
                cmd.Parameters.AddWithValue("@b", bill);

                // Execute INSERT query
                cmd.ExecuteNonQuery();

                // Update room status to Occupied
                new SQLiteCommand(
                    "UPDATE Rooms SET Status='Occupied' WHERE RoomNo=@r",
                    DatabaseConnection.con)
                {
                    Parameters =
                    {
                        new SQLiteParameter("@r", selectedRoom)
                    }
                }.ExecuteNonQuery();

                DatabaseConnection.con.Close();

                MessageBox.Show("Booked Successfully!");

                // Refresh controls
                LoadBookings();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (DatabaseConnection.con.State == ConnectionState.Open)
                    DatabaseConnection.con.Close();
            }
        }
    }
}