namespace HMS
{
    partial class Checkout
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblDays = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTotalBill = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // ================= PANEL TOP =================
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(671, 90);
            this.panelTop.TabIndex = 0;

            // small subtitle
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 21);
            this.label1.Text = "Checkout Processing";

            // title
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Palatino Linotype", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(671, 90);
            this.lblTitle.Text = "CHECKOUT";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ================= LABEL ROOM =================
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.label2.Location = new System.Drawing.Point(80, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 25);
            this.label2.Text = "Room Number:";

            // textbox
            this.txtRoomNo.BackColor = System.Drawing.Color.FromArgb(248, 246, 242);
            this.txtRoomNo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtRoomNo.Location = new System.Drawing.Point(240, 135);
            this.txtRoomNo.Size = new System.Drawing.Size(350, 37);
            this.txtRoomNo.Name = "txtRoomNo";

            // days
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(80, 220);
            this.label5.Text = "Days (Stay):";

            this.lblDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDays.Location = new System.Drawing.Point(240, 220);
            this.lblDays.Text = "-";

            // bill
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(80, 260);
            this.label4.Text = "Total Bill:";

            this.lblTotalBill.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalBill.Location = new System.Drawing.Point(240, 260);
            this.lblTotalBill.Text = "-";

            // button
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(26, 18, 9);
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.Location = new System.Drawing.Point(240, 320);
            this.btnCheckout.Size = new System.Drawing.Size(200, 45);
            this.btnCheckout.Text = "CHECKOUT";
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            // ================= FORM =================
            this.BackColor = System.Drawing.Color.FromArgb(245, 242, 235);
            this.ClientSize = new System.Drawing.Size(671, 396);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtRoomNo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblDays);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblTotalBill);
            this.Controls.Add(this.btnCheckout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grand Luxe — Checkout";

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRoomNo;

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblTotalBill;

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDays;

        private System.Windows.Forms.Button btnCheckout;
    }
}