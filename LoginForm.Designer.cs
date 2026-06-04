namespace HMS
{
    partial class LoginForm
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
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.btnlogin = new System.Windows.Forms.Button();
            this.btncancel = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.leftAccent = new System.Windows.Forms.Label();
            this.leftOrnament = new System.Windows.Forms.Label();
            this.lblHotelName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblLine = new System.Windows.Forms.Label();
            this.lblQuote = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.subtitleLine = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblAccent = new System.Windows.Forms.Label();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtpassword
            // 
            this.txtpassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.txtpassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtpassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(15)))), ((int)(((byte)(7)))));
            this.txtpassword.Location = new System.Drawing.Point(72, 272);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.Size = new System.Drawing.Size(396, 37);
            this.txtpassword.TabIndex = 1;
            this.txtpassword.UseSystemPasswordChar = true;
            // 
            // btnlogin
            // 
            this.btnlogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(15)))), ((int)(((byte)(7)))));
            this.btnlogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnlogin.FlatAppearance.BorderSize = 0;
            this.btnlogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnlogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnlogin.Location = new System.Drawing.Point(72, 338);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(188, 48);
            this.btnlogin.TabIndex = 2;
            this.btnlogin.Text = "SIGN  IN";
            this.btnlogin.UseVisualStyleBackColor = false;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // btncancel
            // 
            this.btncancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.btncancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btncancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(190)))), ((int)(((byte)(175)))));
            this.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btncancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(143)))), ((int)(((byte)(130)))));
            this.btncancel.Location = new System.Drawing.Point(280, 338);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(188, 48);
            this.btncancel.TabIndex = 3;
            this.btncancel.Text = "CANCEL";
            this.btncancel.UseVisualStyleBackColor = false;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 26F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(15)))), ((int)(((byte)(7)))));
            this.lblTitle.Location = new System.Drawing.Point(68, 54);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 70);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Welcome Back";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(143)))), ((int)(((byte)(130)))));
            this.lblSubtitle.Location = new System.Drawing.Point(72, 121);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(380, 35);
            this.lblSubtitle.TabIndex = 3;
            this.lblSubtitle.Text = "Sign in to continue to your dashboard";
            this.lblSubtitle.Click += new System.EventHandler(this.lblSubtitle_Click);
            // 
            // lblUsername
            // 
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(135)))), ((int)(((byte)(118)))));
            this.lblUsername.Location = new System.Drawing.Point(72, 172);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(160, 18);
            this.lblUsername.TabIndex = 4;
            this.lblUsername.Text = "U S E R N A M E";
            // 
            // lblPassword
            // 
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(135)))), ((int)(((byte)(118)))));
            this.lblPassword.Location = new System.Drawing.Point(72, 250);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(160, 18);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "P A S S W O R D";
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(12)))), ((int)(((byte)(6)))));
            this.panelLeft.Controls.Add(this.leftAccent);
            this.panelLeft.Controls.Add(this.leftOrnament);
            this.panelLeft.Controls.Add(this.lblHotelName);
            this.panelLeft.Controls.Add(this.lblTagline);
            this.panelLeft.Controls.Add(this.lblLine);
            this.panelLeft.Controls.Add(this.lblQuote);
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(360, 520);
            this.panelLeft.TabIndex = 0;
            // 
            // leftAccent
            // 
            this.leftAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.leftAccent.Location = new System.Drawing.Point(0, 0);
            this.leftAccent.Name = "leftAccent";
            this.leftAccent.Size = new System.Drawing.Size(360, 4);
            this.leftAccent.TabIndex = 0;
            // 
            // leftOrnament
            // 
            this.leftOrnament.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(60)))), ((int)(((byte)(15)))));
            this.leftOrnament.Location = new System.Drawing.Point(40, 100);
            this.leftOrnament.Name = "leftOrnament";
            this.leftOrnament.Size = new System.Drawing.Size(1, 320);
            this.leftOrnament.TabIndex = 1;
            // 
            // lblHotelName
            // 
            this.lblHotelName.Font = new System.Drawing.Font("Georgia", 28F, System.Drawing.FontStyle.Bold);
            this.lblHotelName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lblHotelName.Location = new System.Drawing.Point(0, 136);
            this.lblHotelName.Name = "lblHotelName";
            this.lblHotelName.Size = new System.Drawing.Size(360, 58);
            this.lblHotelName.TabIndex = 0;
            this.lblHotelName.Text = "GRAND LUXE";
            this.lblHotelName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTagline
            // 
            this.lblTagline.Font = new System.Drawing.Font("Georgia", 8.5F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(110)))), ((int)(((byte)(40)))));
            this.lblTagline.Location = new System.Drawing.Point(0, 198);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(360, 24);
            this.lblTagline.TabIndex = 1;
            this.lblTagline.Text = "H O T E L   &   R E S I D E N C E S";
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLine
            // 
            this.lblLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(60)))), ((int)(((byte)(15)))));
            this.lblLine.Location = new System.Drawing.Point(100, 244);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(160, 1);
            this.lblLine.TabIndex = 2;
            // 
            // lblQuote
            // 
            this.lblQuote.Font = new System.Drawing.Font("Georgia", 10.5F, System.Drawing.FontStyle.Italic);
            this.lblQuote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(88)))), ((int)(((byte)(35)))));
            this.lblQuote.Location = new System.Drawing.Point(40, 260);
            this.lblQuote.Name = "lblQuote";
            this.lblQuote.Size = new System.Drawing.Size(280, 64);
            this.lblQuote.TabIndex = 3;
            this.lblQuote.Text = "\"Where every arrival\nfeels like a homecoming.\"";
            this.lblQuote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.panelRight.Controls.Add(this.cmbRole);
            this.panelRight.Controls.Add(this.subtitleLine);
            this.panelRight.Controls.Add(this.lblFooter);
            this.panelRight.Controls.Add(this.lblAccent);
            this.panelRight.Controls.Add(this.lblEyebrow);
            this.panelRight.Controls.Add(this.lblTitle);
            this.panelRight.Controls.Add(this.lblSubtitle);
            this.panelRight.Controls.Add(this.lblUsername);
            this.panelRight.Controls.Add(this.lblPassword);
            this.panelRight.Controls.Add(this.txtpassword);
            this.panelRight.Controls.Add(this.btnlogin);
            this.panelRight.Controls.Add(this.btncancel);
            this.panelRight.Location = new System.Drawing.Point(360, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(540, 520);
            this.panelRight.TabIndex = 1;
            this.panelRight.Paint += new System.Windows.Forms.PaintEventHandler(this.panelRight_Paint);
            // 
            // cmbRole
            // 
            this.cmbRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "Admin",
            "User",
            "Waiter"});
            this.cmbRole.Location = new System.Drawing.Point(72, 193);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(396, 38);
            this.cmbRole.TabIndex = 6;
            // 
            // subtitleLine
            // 
            this.subtitleLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(215)))), ((int)(((byte)(205)))));
            this.subtitleLine.Location = new System.Drawing.Point(72, 156);
            this.subtitleLine.Name = "subtitleLine";
            this.subtitleLine.Size = new System.Drawing.Size(396, 1);
            this.subtitleLine.TabIndex = 0;
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(185)))), ((int)(((byte)(172)))));
            this.lblFooter.Location = new System.Drawing.Point(72, 410);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(396, 18);
            this.lblFooter.TabIndex = 1;
            this.lblFooter.Text = "© Grand Luxe Hotel & Residences. All rights reserved.";
            // 
            // lblAccent
            // 
            this.lblAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lblAccent.Location = new System.Drawing.Point(0, 0);
            this.lblAccent.Name = "lblAccent";
            this.lblAccent.Size = new System.Drawing.Size(540, 4);
            this.lblAccent.TabIndex = 0;
            // 
            // lblEyebrow
            // 
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(148)))), ((int)(((byte)(50)))));
            this.lblEyebrow.Location = new System.Drawing.Point(72, 34);
            this.lblEyebrow.Name = "lblEyebrow";
            this.lblEyebrow.Size = new System.Drawing.Size(220, 18);
            this.lblEyebrow.TabIndex = 1;
            this.lblEyebrow.Text = "S T A F F   P O R T A L";
            // 
            // LoginForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(12)))), ((int)(((byte)(6)))));
            this.ClientSize = new System.Drawing.Size(900, 520);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grand Luxe — Hotel Management System";
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblHotelName;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblQuote;
        private System.Windows.Forms.Label lblLine;
        private System.Windows.Forms.Label lblAccent;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label leftAccent;
        private System.Windows.Forms.Label leftOrnament;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label subtitleLine;
        private System.Windows.Forms.Label lblFooter;
    }
}