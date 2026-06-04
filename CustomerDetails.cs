using System;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Windows.Forms;

namespace HMS
{
    public partial class CustomerDetails : Form
    {
        // Constructor
        public CustomerDetails()
        {
            InitializeComponent();
        }

        // Load all customer records from Bookings table
        private void LoadCustomers()
        {
            try
            {
                // Open database connection
                DatabaseConnection.con.Open();

                // SQL query to fetch booking/customer data
                string query = @"
                    SELECT
                        Id,
                        CustomerName,
                        CNIC,
                        Phone,
                        RoomNo,
                        CheckInDate,
                        CheckOutDate,
                        StayDays,
                        TotalBill,
                        Status
                    FROM Bookings";

                // Create DataAdapter
                SQLiteDataAdapter da =
                    new SQLiteDataAdapter(query, DatabaseConnection.con);

                // Create DataTable
                DataTable dt = new DataTable();

                // Fill DataTable with records
                da.Fill(dt);

                // Display data in DataGridView
                dgvCustomers.DataSource = dt;

                // Show total number of customers
                lblTotalCustomers.Text =
                    "👥 Total Customers: " + dt.Rows.Count;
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
        }

        // Form Load Event
        private void CustomerDetails_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        // Search Button Click Event
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseConnection.con.Open();

                // Search by Customer Name or Room Number
                string query = @"
                    SELECT *
                    FROM Bookings
                    WHERE CustomerName LIKE @search
                    OR RoomNo LIKE @search";

                SQLiteCommand cmd =
                    new SQLiteCommand(query, DatabaseConnection.con);

                // Parameterized search
                cmd.Parameters.AddWithValue(
                    "@search",
                    "%" + txtSearch.Text + "%");

                SQLiteDataAdapter da =
                    new SQLiteDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvCustomers.DataSource = dt;

                // Update customer count
                lblTotalCustomers.Text =
                    "👥 Total Customers: " + dt.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                DatabaseConnection.con.Close();
            }
        }

        // Delete Customer Button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure a row is selected
                if (dgvCustomers.CurrentRow == null)
                    return;

                // Get selected booking ID
                int id =
                    Convert.ToInt32(
                        dgvCustomers.CurrentRow.Cells["Id"].Value);

                // Get room number of selected booking
                string roomNo =
                    dgvCustomers.CurrentRow.Cells["RoomNo"]
                    .Value.ToString();

                // Confirmation message
                DialogResult result =
                    MessageBox.Show(
                        "Delete this customer?",
                        "Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    DatabaseConnection.con.Open();

                    // Delete booking record
                    string deleteQuery =
                        "DELETE FROM Bookings WHERE Id=@Id";

                    SQLiteCommand cmd =
                        new SQLiteCommand(deleteQuery,
                        DatabaseConnection.con);

                    cmd.Parameters.AddWithValue("@Id", id);

                    cmd.ExecuteNonQuery();

                    // Make room available again
                    string updateRoom =
                        "UPDATE Rooms SET Status='Available' WHERE RoomNo=@RoomNo";

                    SQLiteCommand cmd2 =
                        new SQLiteCommand(updateRoom,
                        DatabaseConnection.con);

                    cmd2.Parameters.AddWithValue(
                        "@RoomNo",
                        roomNo);

                    cmd2.ExecuteNonQuery();

                    MessageBox.Show("Deleted Successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                DatabaseConnection.con.Close();
            }

            // Refresh records
            LoadCustomers();
        }

        // Edit Customer Button
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                // Check selected cell
                if (dgvCustomers.CurrentCell == null)
                    return;

                // Get customer ID
                int id =
                    Convert.ToInt32(
                        dgvCustomers.CurrentRow.Cells["Id"].Value);

                // Get selected column name
                string column =
                    dgvCustomers.CurrentCell.OwningColumn.Name;

                // Only these columns are editable
                string[] allowed =
                {
                    "CustomerName",
                    "CNIC",
                    "Phone"
                };

                // Prevent editing other columns
                if (!allowed.Contains(column))
                {
                    MessageBox.Show(
                        "Only Name, CNIC and Phone editable!");
                    return;
                }

                // Existing value
                string oldValue =
                    dgvCustomers.CurrentCell.Value.ToString();

                // InputBox for new value
                string newValue =
                    Microsoft.VisualBasic.Interaction.InputBox(
                        "Edit " + column,
                        "Edit",
                        oldValue);

                if (newValue == "")
                    return;

                DatabaseConnection.con.Open();

                // Update query
                string query =
                    "UPDATE Bookings SET " + column +
                    "=@value WHERE Id=@id";

                SQLiteCommand cmd =
                    new SQLiteCommand(query,
                    DatabaseConnection.con);

                cmd.Parameters.AddWithValue(
                    "@value",
                    newValue);

                cmd.Parameters.AddWithValue(
                    "@id",
                    id);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Updated Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                DatabaseConnection.con.Close();
            }

            // Refresh data
            LoadCustomers();
        }

        // Refresh Button
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCustomers();
        }

        // Clear Button
        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear search textbox
            txtSearch.Clear();

            // Remove data from grid
            dgvCustomers.DataSource = null;

            // Reset customer count
            lblTotalCustomers.Text =
                "👥 Total Customers: 0";
        }

        // Close Form Button
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}