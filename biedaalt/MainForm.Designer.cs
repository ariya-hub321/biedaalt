namespace AirTicketBooking
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblFlightsTitle = new System.Windows.Forms.Label();
            this.lblFlightCount = new System.Windows.Forms.Label();
            this.dgvFlights = new System.Windows.Forms.DataGridView();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnFlights = new System.Windows.Forms.Button();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnBookings = new System.Windows.Forms.Button();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(230, 70);
            this.pnlContent.Size = new System.Drawing.Size(920, 610);
            this.pnlContent.Controls.Add(this.lblFlightsTitle);
            this.pnlContent.Controls.Add(this.lblFlightCount);
            this.pnlContent.Controls.Add(this.dgvFlights);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.TabIndex = 0;
            // lblFlightsTitle
            //
            this.lblFlightsTitle.AutoSize = true;
            this.lblFlightsTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblFlightsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblFlightsTitle.Location = new System.Drawing.Point(25, 18);
            this.lblFlightsTitle.Size = new System.Drawing.Size(250, 30);
            this.lblFlightsTitle.Text = "Available Flights";
            this.lblFlightsTitle.Name = "lblFlightsTitle";
            this.lblFlightsTitle.TabIndex = 0;
            // lblFlightCount
            //
            this.lblFlightCount.AutoSize = true;
            this.lblFlightCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFlightCount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFlightCount.Location = new System.Drawing.Point(27, 54);
            this.lblFlightCount.Size = new System.Drawing.Size(100, 19);
            this.lblFlightCount.Text = "Нийт нислэг:";
            this.lblFlightCount.Name = "lblFlightCount";
            this.lblFlightCount.TabIndex = 1;
            // dgvFlights
            //
            this.dgvFlights.AllowUserToAddRows = false;
            this.dgvFlights.AllowUserToDeleteRows = false;
            this.dgvFlights.AllowUserToResizeRows = false;
            this.dgvFlights.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFlights.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFlights.BackgroundColor = System.Drawing.Color.White;
            this.dgvFlights.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFlights.Location = new System.Drawing.Point(25, 85);
            this.dgvFlights.MultiSelect = false;
            this.dgvFlights.ReadOnly = true;
            this.dgvFlights.RowHeadersVisible = false;
            this.dgvFlights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlights.Size = new System.Drawing.Size(870, 500);
            this.dgvFlights.Name = "dgvFlights";
            this.dgvFlights.TabIndex = 2;
            this.dgvFlights.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFlights_CellDoubleClick);
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 70);
            this.pnlSidebar.Size = new System.Drawing.Size(230, 610);
            this.pnlSidebar.Controls.Add(this.btnFlights);
            this.pnlSidebar.Controls.Add(this.btnBook);
            this.pnlSidebar.Controls.Add(this.btnBookings);
            this.pnlSidebar.Controls.Add(this.btnCancelBooking);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.TabIndex = 1;
            // btnFlights
            //
            this.btnFlights.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnFlights.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFlights.FlatAppearance.BorderSize = 0;
            this.btnFlights.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFlights.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFlights.ForeColor = System.Drawing.Color.White;
            this.btnFlights.Location = new System.Drawing.Point(20, 30);
            this.btnFlights.Size = new System.Drawing.Size(190, 46);
            this.btnFlights.Text = "Нислэгийн мэдээлэл";
            this.btnFlights.UseVisualStyleBackColor = false;
            this.btnFlights.Name = "btnFlights";
            this.btnFlights.TabIndex = 0;
            this.btnFlights.Click += new System.EventHandler(this.btnFlights_Click);
            // btnBook
            //
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBook.FlatAppearance.BorderSize = 0;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.Location = new System.Drawing.Point(20, 88);
            this.btnBook.Size = new System.Drawing.Size(190, 46);
            this.btnBook.Text = "Билет захиалах";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Name = "btnBook";
            this.btnBook.TabIndex = 1;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // btnBookings
            //
            this.btnBookings.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnBookings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookings.FlatAppearance.BorderSize = 0;
            this.btnBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBookings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBookings.ForeColor = System.Drawing.Color.White;
            this.btnBookings.Location = new System.Drawing.Point(20, 146);
            this.btnBookings.Size = new System.Drawing.Size(190, 46);
            this.btnBookings.Text = "Захиалгууд харах";
            this.btnBookings.UseVisualStyleBackColor = false;
            this.btnBookings.Name = "btnBookings";
            this.btnBookings.TabIndex = 2;
            this.btnBookings.Click += new System.EventHandler(this.btnBookings_Click);
            // btnCancelBooking
            //
            this.btnCancelBooking.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnCancelBooking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelBooking.FlatAppearance.BorderSize = 0;
            this.btnCancelBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelBooking.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelBooking.ForeColor = System.Drawing.Color.White;
            this.btnCancelBooking.Location = new System.Drawing.Point(20, 204);
            this.btnCancelBooking.Size = new System.Drawing.Size(190, 46);
            this.btnCancelBooking.Text = "Захиалга цуцлах";
            this.btnCancelBooking.UseVisualStyleBackColor = false;
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.TabIndex = 3;
            this.btnCancelBooking.Click += new System.EventHandler(this.btnCancelBooking_Click);
            // btnLogout
            //
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(20, 280);
            this.btnLogout.Size = new System.Drawing.Size(190, 46);
            this.btnLogout.Text = "Гарах";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1150, 70);
            this.pnlHeader.Controls.Add(this.lblSystemName);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 2;
            // lblSystemName
            //
            this.lblSystemName.AutoSize = true;
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.White;
            this.lblSystemName.Location = new System.Drawing.Point(25, 16);
            this.lblSystemName.Size = new System.Drawing.Size(400, 37);
            this.lblSystemName.Text = "AIR TICKET BOOKING SYSTEM";
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.TabIndex = 0;
            // lblUser
            //
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(960, 26);
            this.lblUser.Size = new System.Drawing.Size(90, 19);
            this.lblUser.Text = "Хэрэглэгч:";
            this.lblUser.Name = "lblUser";
            this.lblUser.TabIndex = 1;
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1150, 680);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AIR TICKET BOOKING SYSTEM";
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlContent.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlSidebar.PerformLayout();
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).EndInit();
        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblFlightsTitle;
        private System.Windows.Forms.Label lblFlightCount;
        private System.Windows.Forms.DataGridView dgvFlights;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnFlights;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnBookings;
        private System.Windows.Forms.Button btnCancelBooking;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Label lblUser;
    }
}
