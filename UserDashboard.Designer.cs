namespace HMS
{
    partial class UserDashboard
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblAccent = new System.Windows.Forms.Label();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.formCard = new System.Windows.Forms.Panel();
            this.cardAccent = new System.Windows.Forms.Label();
            this.lblFormSection = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCNIC = new System.Windows.Forms.Label();
            this.txtCNIC = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.btnBook = new System.Windows.Forms.Button();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.lblGridLine = new System.Windows.Forms.Label();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.formCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.SuspendLayout();

            // ══════════════════════════════════════════
            // panelHeader
            // ══════════════════════════════════════════
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.panelHeader.Controls.Add(this.lblAccent);
            this.panelHeader.Controls.Add(this.lblEyebrow);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(960, 120);
            this.panelHeader.TabIndex = 0;

            // Gold top accent
            this.lblAccent.BackColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.lblAccent.Location = new System.Drawing.Point(0, 0);
            this.lblAccent.Name = "lblAccent";
            this.lblAccent.Size = new System.Drawing.Size(960, 4);
            this.lblAccent.TabIndex = 0;

            // ══════════════════════════════════════════
            // lblEyebrow — Segoe UI Semibold, spaced caps
            // ══════════════════════════════════════════
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(120, 90, 30);
            this.lblEyebrow.Location = new System.Drawing.Point(32, 16);
            this.lblEyebrow.Name = "lblEyebrow";
            this.lblEyebrow.Size = new System.Drawing.Size(300, 18);
            this.lblEyebrow.TabIndex = 1;
            this.lblEyebrow.Text = "G U E S T   P O R T A L";

            // ══════════════════════════════════════════
            // lblTitle — Georgia Bold, commanding
            // ══════════════════════════════════════════
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.lblTitle.Location = new System.Drawing.Point(28, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 50);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Book a Room";

            // ══════════════════════════════════════════
            // lblWelcome — Segoe UI, warm tone
            // ══════════════════════════════════════════
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(160, 135, 90);
            this.lblWelcome.Location = new System.Drawing.Point(32, 88);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(400, 22);
            this.lblWelcome.TabIndex = 3;
            this.lblWelcome.Text = "Welcome!";

            // ══════════════════════════════════════════
            // btnLogout — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(58, 13, 30);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.btnLogout.Location = new System.Drawing.Point(810, 40);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 40);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ══════════════════════════════════════════
            // formCard
            // ══════════════════════════════════════════
            this.formCard.BackColor = System.Drawing.Color.White;
            this.formCard.Controls.Add(this.cardAccent);
            this.formCard.Controls.Add(this.lblFormSection);
            this.formCard.Controls.Add(this.lblName);
            this.formCard.Controls.Add(this.txtName);
            this.formCard.Controls.Add(this.lblCNIC);
            this.formCard.Controls.Add(this.txtCNIC);
            this.formCard.Controls.Add(this.lblPhone);
            this.formCard.Controls.Add(this.txtPhone);
            this.formCard.Controls.Add(this.lblCheckIn);
            this.formCard.Controls.Add(this.dtpCheckIn);
            this.formCard.Controls.Add(this.lblCheckOut);
            this.formCard.Controls.Add(this.dtpCheckOut);
            this.formCard.Controls.Add(this.btnBook);
            this.formCard.Location = new System.Drawing.Point(40, 454);
            this.formCard.Name = "formCard";
            this.formCard.Size = new System.Drawing.Size(880, 470);
            this.formCard.TabIndex = 4;

            // Gold left accent bar
            this.cardAccent.BackColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.cardAccent.Location = new System.Drawing.Point(0, 0);
            this.cardAccent.Name = "cardAccent";
            this.cardAccent.Size = new System.Drawing.Size(4, 470);
            this.cardAccent.TabIndex = 0;

            // ══════════════════════════════════════════
            // lblFormSection — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.lblFormSection.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFormSection.ForeColor = System.Drawing.Color.FromArgb(140, 110, 55);
            this.lblFormSection.Location = new System.Drawing.Point(32, 18);
            this.lblFormSection.Name = "lblFormSection";
            this.lblFormSection.Size = new System.Drawing.Size(300, 18);
            this.lblFormSection.TabIndex = 1;
            this.lblFormSection.Text = "Y O U R   D E T A I L S";

            // ══════════════════════════════════════════
            // lblName — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(140, 110, 55);
            this.lblName.Location = new System.Drawing.Point(32, 48);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(380, 18);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "F U L L   N A M E";

            // txtName — Segoe UI clean input
            this.txtName.BackColor = System.Drawing.Color.FromArgb(248, 246, 242);
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.txtName.Location = new System.Drawing.Point(32, 70);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(380, 37);
            this.txtName.TabIndex = 1;

            // ══════════════════════════════════════════
            // lblCNIC — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.lblCNIC.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCNIC.ForeColor = System.Drawing.Color.FromArgb(140, 110, 55);
            this.lblCNIC.Location = new System.Drawing.Point(460, 48);
            this.lblCNIC.Name = "lblCNIC";
            this.lblCNIC.Size = new System.Drawing.Size(380, 18);
            this.lblCNIC.TabIndex = 3;
            this.lblCNIC.Text = "C N I C";

            // txtCNIC
            this.txtCNIC.BackColor = System.Drawing.Color.FromArgb(248, 246, 242);
            this.txtCNIC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCNIC.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtCNIC.ForeColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.txtCNIC.Location = new System.Drawing.Point(460, 70);
            this.txtCNIC.Name = "txtCNIC";
            this.txtCNIC.Size = new System.Drawing.Size(380, 37);
            this.txtCNIC.TabIndex = 2;

            // ══════════════════════════════════════════
            // lblPhone — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(140, 110, 55);
            this.lblPhone.Location = new System.Drawing.Point(32, 138);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(380, 18);
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "P H O N E   N U M B E R";

            // txtPhone
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(248, 246, 242);
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.txtPhone.Location = new System.Drawing.Point(32, 160);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(380, 37);
            this.txtPhone.TabIndex = 3;

            // ══════════════════════════════════════════
            // lblCheckIn — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.lblCheckIn.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCheckIn.ForeColor = System.Drawing.Color.FromArgb(140, 110, 55);
            this.lblCheckIn.Location = new System.Drawing.Point(32, 228);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(380, 18);
            this.lblCheckIn.TabIndex = 5;
            this.lblCheckIn.Text = "C H E C K - I N   D A T E";

            // dtpCheckIn — Segoe UI
            this.dtpCheckIn.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpCheckIn.Location = new System.Drawing.Point(32, 250);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(380, 37);
            this.dtpCheckIn.TabIndex = 4;

            // ══════════════════════════════════════════
            // lblCheckOut — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.lblCheckOut.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(140, 110, 55);
            this.lblCheckOut.Location = new System.Drawing.Point(460, 228);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(380, 18);
            this.lblCheckOut.TabIndex = 6;
            this.lblCheckOut.Text = "C H E C K - O U T   D A T E";

            // dtpCheckOut — Segoe UI
            this.dtpCheckOut.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpCheckOut.Location = new System.Drawing.Point(460, 250);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(380, 37);
            this.dtpCheckOut.TabIndex = 5;

            // ══════════════════════════════════════════
            // btnBook — Segoe UI Semibold, full width
            // ══════════════════════════════════════════
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.btnBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBook.FlatAppearance.BorderSize = 0;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnBook.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.btnBook.Location = new System.Drawing.Point(32, 360);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(808, 60);
            this.btnBook.TabIndex = 6;
            this.btnBook.Text = "CONFIRM BOOKING";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);

            // ══════════════════════════════════════════
            // lblGridTitle — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(140, 110, 55);
            this.lblGridTitle.Location = new System.Drawing.Point(40, 138);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(600, 18);
            this.lblGridTitle.TabIndex = 1;
            this.lblGridTitle.Text = "A V A I L A B L E   R O O M S   —   Select a room to book";

            // Gold grid line
            this.lblGridLine.BackColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.lblGridLine.Location = new System.Drawing.Point(40, 160);
            this.lblGridLine.Name = "lblGridLine";
            this.lblGridLine.Size = new System.Drawing.Size(880, 2);
            this.lblGridLine.TabIndex = 2;

            // ══════════════════════════════════════════
            // dgvRooms — polished grid styles
            // ══════════════════════════════════════════
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(248, 246, 242);
            this.dgvRooms.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvRooms.BackgroundColor = System.Drawing.Color.White;
            this.dgvRooms.BorderStyle = System.Windows.Forms.BorderStyle.None;

            // Header style — Segoe UI Semibold
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(26, 18, 9);
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            // Row style — Segoe UI Regular
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(26, 18, 9);
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRooms.DefaultCellStyle = dataGridViewCellStyle12;

            this.dgvRooms.EnableHeadersVisualStyles = false;
            this.dgvRooms.GridColor = System.Drawing.Color.FromArgb(230, 220, 200);
            this.dgvRooms.Location = new System.Drawing.Point(40, 166);
            this.dgvRooms.MultiSelect = false;
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowHeadersWidth = 50;
            this.dgvRooms.RowTemplate.Height = 36;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(880, 220);
            this.dgvRooms.TabIndex = 0;

            // ══════════════════════════════════════════
            // btnRefresh — Segoe UI Semibold
            // ══════════════════════════════════════════
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(13, 42, 18);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.btnRefresh.Location = new System.Drawing.Point(40, 398);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(180, 38);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "↻  REFRESH ROOMS";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // ══════════════════════════════════════════
            // UserDashboard Form
            // ══════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 242, 235);
            this.ClientSize = new System.Drawing.Size(960, 1170);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblGridTitle);
            this.Controls.Add(this.lblGridLine);
            this.Controls.Add(this.dgvRooms);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.formCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "UserDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grand Luxe — Guest Portal";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.UserDashboard_Load);
            this.panelHeader.ResumeLayout(false);
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblAccent;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel formCard;
        private System.Windows.Forms.Label cardAccent;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCNIC;
        private System.Windows.Forms.TextBox txtCNIC;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Label lblGridLine;
        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblFormSection;
    }
}