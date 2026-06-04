using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HMS
{
    public partial class Checkout : Form
    {
        // Constructor Added
        public Checkout()
        {
            InitializeComponent();
        }

        // Checkout Button Click Event
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            // Validate Room Number input
            if (string.IsNullOrWhiteSpace(txtRoomNo.Text))
            {
                MessageBox.Show("Enter Room Number!");
                return;
            }

            try
            {
                // Open database connection
                DatabaseConnection.con.Open();

                // Check whether room exists in the system
                SQLiteCommand roomExistCmd = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Rooms WHERE RoomNo=@r",
                    DatabaseConnection.con);

                roomExistCmd.Parameters.AddWithValue(
                    "@r",
                    txtRoomNo.Text.Trim());

                int roomExists =
                    Convert.ToInt32(roomExistCmd.ExecuteScalar());

                // If room does not exist
                if (roomExists == 0)
                {
                    MessageBox.Show(
                        "This room number does not exist in the system!",
                        "Room Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // Get active booking details
                string getBooking = @"
                    SELECT Id, CheckOutDate, StayDays, TotalBill
                    FROM Bookings
                    WHERE RoomNo=@RoomNo
                    AND Status='Active'
                    ORDER BY Id DESC
                    LIMIT 1";

                SQLiteCommand cmd =
                    new SQLiteCommand(getBooking,
                    DatabaseConnection.con);

                cmd.Parameters.AddWithValue(
                    "@RoomNo",
                    txtRoomNo.Text.Trim());

                SQLiteDataReader reader =
                    cmd.ExecuteReader();

                // Check if active booking exists
                if (!reader.Read())
                {
                    MessageBox.Show(
                        "No active booking found for this room!");

                    reader.Close();
                    return;
                }

                // Get booking details
                int bookingId =
                    Convert.ToInt32(reader["Id"]);

                int days =
                    Convert.ToInt32(reader["StayDays"]);

                double bill =
                    Convert.ToDouble(reader["TotalBill"]);

                reader.Close();

                // Display booking information
                lblDays.Text = days.ToString();
                lblTotalBill.Text = bill.ToString();

                // Update booking status to Completed
                string update =
                    @"UPDATE Bookings
                      SET Status='Completed'
                      WHERE Id=@id";

                SQLiteCommand up =
                    new SQLiteCommand(update,
                    DatabaseConnection.con);

                up.Parameters.AddWithValue(
                    "@id",
                    bookingId);

                up.ExecuteNonQuery();

                // Make room available again
                string roomUpdate =
                    "UPDATE Rooms SET Status='Available' WHERE RoomNo=@r";

                SQLiteCommand roomCmd =
                    new SQLiteCommand(roomUpdate,
                    DatabaseConnection.con);

                roomCmd.Parameters.AddWithValue(
                    "@r",
                    txtRoomNo.Text.Trim());

                roomCmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Checkout Done Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Close database connection
                if (DatabaseConnection.con.State ==
                    ConnectionState.Open)

                    DatabaseConnection.con.Close();
            }
        }

        // Form Load Event
        private void Checkout_Load(object sender, EventArgs e)
        {
        }
    }
}