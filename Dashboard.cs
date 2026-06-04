using System;
using System.Windows.Forms;

namespace HMS
{
    public partial class Dashboard : Form
    {
        // Variable to store logged-in user's role
        string userRole;

        // Constructor receives role from Login Form
        public Dashboard(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        // Dashboard Load event
        private void Dashboard_Load(object sender, EventArgs e)
        {
            // Display role on dashboard labels
            lblSideRole.Text = userRole;
            lblSideBottom.Text = userRole.ToUpper();
            label1.Text = userRole + " Dashboard";

            // Restrict access for Waiter role
            if (userRole == "Waiter")
            {
                btnAddRoom.Visible = false;   // Hide Add Room button
                btnReports.Visible = false;   // Hide Reports button
            }
        }

        // Open Add Room Form
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            AddRoom ar = new AddRoom();
            ar.Show();
        }

        // Open Room Booking Form
        private void btnBookRoom_Click(object sender, EventArgs e)
        {
            BookingForm bf = new BookingForm();
            bf.Show();
        }

        // Open Checkout Form
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            Checkout c = new Checkout();
            c.Show();
        }

        // Open Customer Details Form
        private void btnCustomerDetails_Click(object sender, EventArgs e)
        {
            CustomerDetails cd = new CustomerDetails();
            cd.Show();
        }

        // Open Reports Form
        private void btnReports_Click(object sender, EventArgs e)
        {
            Reports r = new Reports();
            r.Show();
        }

        // Logout button click event
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Open Login Form
            LoginForm login = new LoginForm();
            login.Show();

            // Close current Dashboard
            this.Close();
        }

        // Empty Paint Event (currently not used)
        private void panelSlidebar_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
    }
}