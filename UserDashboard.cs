using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HMS
{
    public partial class UserDashboard : Form
    {
        // Stores the logged-in user's name
        private string _username;

        // Constructor receives username from Login Form
        public UserDashboard(string username)
        {
            InitializeComponent();
            _username = username;
        }

        // Form Load event
        private void UserDashboard_Load(object sender, EventArgs e)
        {
            // Display welcome message
            lblWelcome.Text = "Welcome, " + _username + "!";

            // Load available rooms into DataGridView
            LoadAvailableRooms();
        }

        // Loads all available rooms from database
        private void LoadAvailableRooms()
        {
            try
            {
                // Open database connection
                DatabaseConnection.con.Open();

                // Select only available rooms
                string query = "SELECT RoomNo, RoomType, Price FROM Rooms WHERE Status='Available'";

                // Execute query and fill DataTable
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, DatabaseConnection.con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Bind DataTable to DataGridView
                dgvRooms.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);
            }
            finally
            {
                // Always close connection
                DatabaseConnection.con.Close();
            }
        }

        // Book Room button click event
        private void btnBook_Click(object sender, EventArgs e)
        {
            // Check if a room is selected
            if (dgvRooms.CurrentRow == null)
            {
                MessageBox.Show("Please select a room first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate personal details
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCNIC.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please fill in all personal details.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected room number and price
            string roomNo = dgvRooms.CurrentRow.Cells["RoomNo"].Value.ToString();
            double price = Convert.ToDouble(dgvRooms.CurrentRow.Cells["Price"].Value);

            // Get check-in and check-out dates
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = dtpCheckOut.Value.Date;

            // Validate dates
            if (checkOut <= checkIn)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calculate stay days and bill
            int days = (checkOut - checkIn).Days;
            double bill = days * price;

            // Ask user for confirmation
            DialogResult confirm = MessageBox.Show(
                string.Format("Room: {0}\nDays: {1}\nTotal Bill: Rs {2}\n\nConfirm booking?",
                    roomNo, days, bill),
                "Confirm Booking",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Stop if user clicks No
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                // Open database connection
                DatabaseConnection.con.Open();

                // Insert booking record
                string insert = @"INSERT INTO Bookings
                    (CustomerName, CNIC, Phone, RoomNo, CheckInDate,
                     CheckOutDate, StayDays, TotalBill, Status)
                    VALUES (@n, @c, @p, @r, @in, @out, @d, @b, 'Active')";

                SQLiteCommand cmd = new SQLiteCommand(insert, DatabaseConnection.con);

                // Add parameters
                cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@c", txtCNIC.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@r", roomNo);
                cmd.Parameters.AddWithValue("@in", checkIn.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@out", checkOut.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@d", days);
                cmd.Parameters.AddWithValue("@b", bill);

                // Execute INSERT query
                cmd.ExecuteNonQuery();

                // Update room status to Occupied
                SQLiteCommand upd = new SQLiteCommand(
                    "UPDATE Rooms SET Status='Occupied' WHERE RoomNo=@r",
                    DatabaseConnection.con);

                upd.Parameters.AddWithValue("@r", roomNo);

                // Execute UPDATE query
                upd.ExecuteNonQuery();

                // Show success message
                MessageBox.Show("Booking confirmed! Total Bill: Rs " + bill,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Clear input fields
                txtName.Clear();
                txtCNIC.Clear();
                txtPhone.Clear();

                // Refresh room list
                LoadAvailableRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Booking failed: " + ex.Message);
            }
            finally
            {
                // Close database connection
                DatabaseConnection.con.Close();
            }
        }

        // Refresh button click event
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Reload available rooms
            LoadAvailableRooms();
        }

        // Logout button click event
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Open Login Form
            LoginForm login = new LoginForm();
            login.Show();

            // Close current dashboard
            this.Close();
        }
    }
}