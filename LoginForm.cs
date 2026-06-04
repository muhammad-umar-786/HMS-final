using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace HMS
{
    public partial class LoginForm : Form
    {
        // Constructor - runs when form is created
        public LoginForm()
        {
            InitializeComponent();
        }

        // Login button click event
        private void btnlogin_Click(object sender, EventArgs e)
        {
            // Check if Role or Password fields are empty
            if (string.IsNullOrWhiteSpace(cmbRole.Text) ||
                string.IsNullOrWhiteSpace(txtpassword.Text))
            {
                MessageBox.Show("Please enter username and password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get database connection object
                SQLiteConnection con = DatabaseConnection.con;
                con.Open();

                // SQL query to check matching role and password
                string query = "SELECT * FROM Users WHERE Role=@role AND Password=@pass";

                // Create command object
                SQLiteCommand cmd = new SQLiteCommand(query, con);

                // Add parameters to prevent SQL Injection
                cmd.Parameters.AddWithValue("@role", cmbRole.Text);
                cmd.Parameters.AddWithValue("@pass", txtpassword.Text);

                // Execute query and get result
                SQLiteDataReader dr = cmd.ExecuteReader();

                // If matching record found
                if (dr.Read())
                {
                    // Retrieve role from database
                    string role = dr["Role"].ToString();

                    // Close reader and connection
                    dr.Close();
                    con.Close();

                    MessageBox.Show("Login Successful!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open User Dashboard if role is User
                    if (role == "User")
                    {
                        UserDashboard ud = new UserDashboard(role);
                        ud.Show();
                    }
                    // Otherwise open Admin Dashboard
                    else
                    {
                        Dashboard db = new Dashboard(role);
                        db.Show();
                    }

                    // Hide login form
                    this.Hide();
                }
                else
                {
                    // No matching record found
                    dr.Close();
                    con.Close();

                    MessageBox.Show("Invalid Username or Password",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Display error message
                MessageBox.Show("Error: " + ex.Message);

                // Ensure connection is closed if an exception occurs
                if (DatabaseConnection.con.State == ConnectionState.Open)
                    DatabaseConnection.con.Close();
            }
        }

        // Cancel button click event
        private void btncancel_Click(object sender, EventArgs e)
        {
            // Close application
            Application.Exit();
        }

        // Form Load event
        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Create database tables if they don't exist
            DatabaseConnection.CreateTables();
        }

        // Empty event handlers (currently not used)
        private void txtusername_TextChanged(object sender, EventArgs e) { }

        private void lblSubtitle_Click(object sender, EventArgs e) { }

        private void panelRight_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
    }
}