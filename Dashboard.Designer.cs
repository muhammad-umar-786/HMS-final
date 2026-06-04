namespace HMS
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSlidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.sideTopAccent = new System.Windows.Forms.Label();
            this.sideHotelName = new System.Windows.Forms.Label();
            this.sideTagline = new System.Windows.Forms.Label();
            this.sideDivider = new System.Windows.Forms.Label();
            this.sideActiveBar = new System.Windows.Forms.Label();
            this.sideBottomDivider = new System.Windows.Forms.Label();
            this.lblSideBottom = new System.Windows.Forms.Label();
            this.lblSideRole = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.btnBookRoom = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnCustomerDetails = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderAccent = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.panelSlidebar.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSlidebar
            // 
            this.panelSlidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(18)))), ((int)(((byte)(9)))));
            this.panelSlidebar.Controls.Add(this.btnLogout);
            this.panelSlidebar.Controls.Add(this.sideTopAccent);
            this.panelSlidebar.Controls.Add(this.sideHotelName);
            this.panelSlidebar.Controls.Add(this.sideTagline);
            this.panelSlidebar.Controls.Add(this.sideDivider);
            this.panelSlidebar.Controls.Add(this.sideActiveBar);
            this.panelSlidebar.Controls.Add(this.sideBottomDivider);
            this.panelSlidebar.Controls.Add(this.lblSideBottom);
            this.panelSlidebar.Controls.Add(this.lblSideRole);
            this.panelSlidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSlidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSlidebar.Name = "panelSlidebar";
            this.panelSlidebar.Size = new System.Drawing.Size(280, 1080);
            this.panelSlidebar.TabIndex = 8;
            this.panelSlidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSlidebar_Paint);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(18)))), ((int)(((byte)(9)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(18)))), ((int)(((byte)(9)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(135)))), ((int)(((byte)(90)))));
            this.btnLogout.Location = new System.Drawing.Point(4, 862);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(280, 58);
            this.btnLogout.TabIndex = 14;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // sideTopAccent
            // 
            this.sideTopAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.sideTopAccent.Location = new System.Drawing.Point(0, 0);
            this.sideTopAccent.Name = "sideTopAccent";
            this.sideTopAccent.Size = new System.Drawing.Size(280, 4);
            this.sideTopAccent.TabIndex = 0;
            // 
            // sideHotelName
            // 
            this.sideHotelName.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.sideHotelName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.sideHotelName.Location = new System.Drawing.Point(0, 18);
            this.sideHotelName.Name = "sideHotelName";
            this.sideHotelName.Size = new System.Drawing.Size(280, 44);
            this.sideHotelName.TabIndex = 1;
            this.sideHotelName.Text = "GRAND LUXE";
            this.sideHotelName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sideTagline
            // 
            this.sideTagline.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.sideTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(75)))), ((int)(((byte)(25)))));
            this.sideTagline.Location = new System.Drawing.Point(0, 62);
            this.sideTagline.Name = "sideTagline";
            this.sideTagline.Size = new System.Drawing.Size(280, 20);
            this.sideTagline.TabIndex = 2;
            this.sideTagline.Text = "H O T E L   &   R E S I D E N C E S";
            this.sideTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sideDivider
            // 
            this.sideDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(32)))), ((int)(((byte)(10)))));
            this.sideDivider.Location = new System.Drawing.Point(30, 96);
            this.sideDivider.Name = "sideDivider";
            this.sideDivider.Size = new System.Drawing.Size(220, 1);
            this.sideDivider.TabIndex = 3;
            // 
            // sideActiveBar
            // 
            this.sideActiveBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.sideActiveBar.Location = new System.Drawing.Point(0, 110);
            this.sideActiveBar.Name = "sideActiveBar";
            this.sideActiveBar.Size = new System.Drawing.Size(4, 58);
            this.sideActiveBar.TabIndex = 5;
            // 
            // sideBottomDivider
            // 
            this.sideBottomDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(32)))), ((int)(((byte)(10)))));
            this.sideBottomDivider.Location = new System.Drawing.Point(30, 960);
            this.sideBottomDivider.Name = "sideBottomDivider";
            this.sideBottomDivider.Size = new System.Drawing.Size(220, 1);
            this.sideBottomDivider.TabIndex = 11;
            // 
            // lblSideBottom
            // 
            this.lblSideBottom.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSideBottom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(58)))), ((int)(((byte)(18)))));
            this.lblSideBottom.Location = new System.Drawing.Point(24, 972);
            this.lblSideBottom.Name = "lblSideBottom";
            this.lblSideBottom.Size = new System.Drawing.Size(232, 20);
            this.lblSideBottom.TabIndex = 12;
            this.lblSideBottom.Text = "ADMIN";
            // 
            // lblSideRole
            // 
            this.lblSideRole.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSideRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(110)))), ((int)(((byte)(55)))));
            this.lblSideRole.Location = new System.Drawing.Point(24, 993);
            this.lblSideRole.Name = "lblSideRole";
            this.lblSideRole.Size = new System.Drawing.Size(232, 26);
            this.lblSideRole.TabIndex = 13;
            this.lblSideRole.Text = "Administrator";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Georgia", 26F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(18)))), ((int)(((byte)(9)))));
            this.label1.Location = new System.Drawing.Point(32, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(700, 70);
            this.label1.TabIndex = 1;
            this.label1.Text = "Admin Dashboard";
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(18)))), ((int)(((byte)(9)))));
            this.btnAddRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRoom.FlatAppearance.BorderSize = 0;
            this.btnAddRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRoom.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.btnAddRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnAddRoom.Location = new System.Drawing.Point(320, 178);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(426, 332);
            this.btnAddRoom.TabIndex = 2;
            this.btnAddRoom.Text = "Add Room";
            this.btnAddRoom.UseVisualStyleBackColor = false;
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
            // 
            // btnBookRoom
            // 
            this.btnBookRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(35)))), ((int)(((byte)(64)))));
            this.btnBookRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookRoom.FlatAppearance.BorderSize = 0;
            this.btnBookRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBookRoom.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.btnBookRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnBookRoom.Location = new System.Drawing.Point(776, 178);
            this.btnBookRoom.Name = "btnBookRoom";
            this.btnBookRoom.Size = new System.Drawing.Size(426, 332);
            this.btnBookRoom.TabIndex = 3;
            this.btnBookRoom.Text = "Book Room";
            this.btnBookRoom.UseVisualStyleBackColor = false;
            this.btnBookRoom.Click += new System.EventHandler(this.btnBookRoom_Click);
            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(26)))), ((int)(((byte)(0)))));
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnCheckout.Location = new System.Drawing.Point(320, 540);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(656, 380);
            this.btnCheckout.TabIndex = 5;
            this.btnCheckout.Text = "Checkout";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // btnCustomerDetails
            // 
            this.btnCustomerDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(42)))), ((int)(((byte)(18)))));
            this.btnCustomerDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomerDetails.FlatAppearance.BorderSize = 0;
            this.btnCustomerDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomerDetails.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.btnCustomerDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnCustomerDetails.Location = new System.Drawing.Point(1002, 540);
            this.btnCustomerDetails.Name = "btnCustomerDetails";
            this.btnCustomerDetails.Size = new System.Drawing.Size(656, 380);
            this.btnCustomerDetails.TabIndex = 4;
            this.btnCustomerDetails.Text = "Customer Details";
            this.btnCustomerDetails.UseVisualStyleBackColor = false;
            this.btnCustomerDetails.Click += new System.EventHandler(this.btnCustomerDetails_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(13)))), ((int)(((byte)(30)))));
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnReports.Location = new System.Drawing.Point(1232, 178);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(426, 332);
            this.btnReports.TabIndex = 6;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblHeaderAccent);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.lblHeaderSub);
            this.panelHeader.Location = new System.Drawing.Point(280, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1640, 128);
            this.panelHeader.TabIndex = 7;
            // 
            // lblHeaderAccent
            // 
            this.lblHeaderAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lblHeaderAccent.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderAccent.Name = "lblHeaderAccent";
            this.lblHeaderAccent.Size = new System.Drawing.Size(1640, 4);
            this.lblHeaderAccent.TabIndex = 0;
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(150)))), ((int)(((byte)(90)))));
            this.lblHeaderSub.Location = new System.Drawing.Point(36, 91);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(537, 20);
            this.lblHeaderSub.TabIndex = 2;
            this.lblHeaderSub.Text = "G R A N D   L U X E   H O T E L   M A N A G E M E N T   S Y S T E M";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(242)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.Controls.Add(this.btnCustomerDetails);
            this.Controls.Add(this.btnCheckout);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnBookRoom);
            this.Controls.Add(this.btnAddRoom);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSlidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Dashboard";
            this.Text = "Grand Luxe — Hotel Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.panelSlidebar.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSlidebar;
        private System.Windows.Forms.Label lblSideBottom;
        private System.Windows.Forms.Label lblSideRole;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblHeaderAccent;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Button btnAddRoom;
        private System.Windows.Forms.Button btnBookRoom;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnCustomerDetails;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Label sideTopAccent;
        private System.Windows.Forms.Label sideHotelName;
        private System.Windows.Forms.Label sideTagline;
        private System.Windows.Forms.Label sideDivider;
        private System.Windows.Forms.Label sideActiveBar;
        private System.Windows.Forms.Label sideBottomDivider;
        private System.Windows.Forms.Button btnLogout;
    }
}