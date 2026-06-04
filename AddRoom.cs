using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HMS
{
    public partial class AddRoom : Form
    {
        // Constructor
        public AddRoom()
        {
            InitializeComponent();
        }

        // Method to load all rooms into DataGridView
        private void LoadRooms()
        {
            try
            {
                // Open database connection
                DatabaseConnection.con.Open();

                // SQL query to fetch all rooms
                string query = "SELECT * FROM Rooms";

                // DataAdapter executes query and fills DataTable
                SQLiteDataAdapter da = new SQLiteDataAdapter(query, DatabaseConnection.con);

                DataTable dt = new DataTable();

                // Fill DataTable with records
                da.Fill(dt);

                // Bind DataTable to DataGridView
                dgvRooms.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Always close connection
                DatabaseConnection.con.Close();
            }
        }

        // Form Load Event
        private void AddRoom_Load(object sender, EventArgs e)
        {
            // Load room data when form opens
            LoadRooms();
        }

        // Add Room Button Click Event
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            // Validate input fields
            if (txtRoomNo.Text == "" || cmbRoomType.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            try
            {
                // Open database connection
                DatabaseConnection.con.Open();

                // Check whether room already exists
                string checkQuery = "SELECT COUNT(*) FROM Rooms WHERE RoomNo=@RoomNo";

                SQLiteCommand checkCmd = new SQLiteCommand(checkQuery, DatabaseConnection.con);

                checkCmd.Parameters.AddWithValue("@RoomNo", txtRoomNo.Text.Trim());

                // ExecuteScalar returns a single value
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                // If room exists, stop insertion
                if (count > 0)
                {
                    MessageBox.Show("Room already exists!");
                    return;
                }

                // Insert new room record
                string query = @"INSERT INTO Rooms
                                (RoomNo, RoomType, Price, Status)
                                VALUES
                                (@RoomNo, @RoomType, @Price, @Status)";

                SQLiteCommand cmd = new SQLiteCommand(query, DatabaseConnection.con);

                // Add parameter values
                cmd.Parameters.AddWithValue("@RoomNo", txtRoomNo.Text.Trim());
                cmd.Parameters.AddWithValue("@RoomType", cmbRoomType.Text);
                cmd.Parameters.AddWithValue("@Price", Convert.ToDouble(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Status", "Available");

                // Execute INSERT query
                cmd.ExecuteNonQuery();

                MessageBox.Show("Room Added Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Close database connection
                DatabaseConnection.con.Close();
            }

            // Refresh DataGridView
            LoadRooms();

            // Clear input controls
            txtRoomNo.Clear();
            txtPrice.Clear();
            cmbRoomType.SelectedIndex = -1;
        }
    }
}