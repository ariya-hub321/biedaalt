namespace AirTicketBooking
{
    partial class BookingForm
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
            this.lblPassengerName = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblDeparture = new System.Windows.Forms.Label();
            this.lblDestination = new System.Windows.Forms.Label();
            this.lblFlight = new System.Windows.Forms.Label();
            this.lblDepDate = new System.Windows.Forms.Label();
            this.lblRetDate = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblTickets = new System.Windows.Forms.Label();
            this.txtPassengerName = new System.Windows.Forms.TextBox();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.cmbDeparture = new System.Windows.Forms.ComboBox();
            this.cmbDestination = new System.Windows.Forms.ComboBox();
            this.cmbFlight = new System.Windows.Forms.ComboBox();
            this.dtpDeparture = new System.Windows.Forms.DateTimePicker();
            this.dtpReturn = new System.Windows.Forms.DateTimePicker();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.numTickets = new System.Windows.Forms.NumericUpDown();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.lblPerTicket = new System.Windows.Forms.Label();
            this.lblSeats = new System.Windows.Forms.Label();
            this.lblMultipliers = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTickets)).BeginInit();
            this.pnlSummary.SuspendLayout();
            this.SuspendLayout();
            // lblPassengerName
            //
            this.lblPassengerName.AutoSize = false;
            this.lblPassengerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPassengerName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPassengerName.Location = new System.Drawing.Point(30, 25);
            this.lblPassengerName.Size = new System.Drawing.Size(150, 28);
            this.lblPassengerName.Text = "Passenger Name";
            this.lblPassengerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassengerName.Name = "lblPassengerName";
            this.lblPassengerName.TabIndex = 0;
            // lblAge
            //
            this.lblAge.AutoSize = false;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAge.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblAge.Location = new System.Drawing.Point(30, 71);
            this.lblAge.Size = new System.Drawing.Size(150, 28);
            this.lblAge.Text = "Passenger Age";
            this.lblAge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAge.Name = "lblAge";
            this.lblAge.TabIndex = 1;
            // lblGender
            //
            this.lblGender.AutoSize = false;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblGender.Location = new System.Drawing.Point(30, 117);
            this.lblGender.Size = new System.Drawing.Size(150, 28);
            this.lblGender.Text = "Gender";
            this.lblGender.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGender.Name = "lblGender";
            this.lblGender.TabIndex = 2;
            // lblPhone
            //
            this.lblPhone.AutoSize = false;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPhone.Location = new System.Drawing.Point(30, 163);
            this.lblPhone.Size = new System.Drawing.Size(150, 28);
            this.lblPhone.Text = "Phone Number";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 3;
            // lblDeparture
            //
            this.lblDeparture.AutoSize = false;
            this.lblDeparture.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDeparture.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblDeparture.Location = new System.Drawing.Point(30, 209);
            this.lblDeparture.Size = new System.Drawing.Size(150, 28);
            this.lblDeparture.Text = "Departure City";
            this.lblDeparture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDeparture.Name = "lblDeparture";
            this.lblDeparture.TabIndex = 4;
            // lblDestination
            //
            this.lblDestination.AutoSize = false;
            this.lblDestination.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDestination.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblDestination.Location = new System.Drawing.Point(30, 255);
            this.lblDestination.Size = new System.Drawing.Size(150, 28);
            this.lblDestination.Text = "Destination City";
            this.lblDestination.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDestination.Name = "lblDestination";
            this.lblDestination.TabIndex = 5;
            // lblFlight
            //
            this.lblFlight.AutoSize = false;
            this.lblFlight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFlight.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblFlight.Location = new System.Drawing.Point(30, 301);
            this.lblFlight.Size = new System.Drawing.Size(150, 28);
            this.lblFlight.Text = "Flight";
            this.lblFlight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFlight.Name = "lblFlight";
            this.lblFlight.TabIndex = 6;
            // lblDepDate
            //
            this.lblDepDate.AutoSize = false;
            this.lblDepDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDepDate.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblDepDate.Location = new System.Drawing.Point(30, 347);
            this.lblDepDate.Size = new System.Drawing.Size(150, 28);
            this.lblDepDate.Text = "Departure Date";
            this.lblDepDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDepDate.Name = "lblDepDate";
            this.lblDepDate.TabIndex = 7;
            // lblRetDate
            //
            this.lblRetDate.AutoSize = false;
            this.lblRetDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRetDate.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblRetDate.Location = new System.Drawing.Point(30, 393);
            this.lblRetDate.Size = new System.Drawing.Size(150, 28);
            this.lblRetDate.Text = "Return Date";
            this.lblRetDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRetDate.Name = "lblRetDate";
            this.lblRetDate.TabIndex = 8;
            // lblClass
            //
            this.lblClass.AutoSize = false;
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblClass.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblClass.Location = new System.Drawing.Point(30, 439);
            this.lblClass.Size = new System.Drawing.Size(150, 28);
            this.lblClass.Text = "Flight Class";
            this.lblClass.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblClass.Name = "lblClass";
            this.lblClass.TabIndex = 9;
            // lblTickets
            //
            this.lblTickets.AutoSize = false;
            this.lblTickets.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTickets.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTickets.Location = new System.Drawing.Point(30, 485);
            this.lblTickets.Size = new System.Drawing.Size(150, 28);
            this.lblTickets.Text = "Number of Tickets";
            this.lblTickets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTickets.Name = "lblTickets";
            this.lblTickets.TabIndex = 10;
            // txtPassengerName
            //
            this.txtPassengerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassengerName.Location = new System.Drawing.Point(185, 25);
            this.txtPassengerName.Size = new System.Drawing.Size(240, 27);
            this.txtPassengerName.MaxLength = 100;
            this.txtPassengerName.Name = "txtPassengerName";
            this.txtPassengerName.TabIndex = 11;
            // numAge
            //
            this.numAge.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numAge.Location = new System.Drawing.Point(185, 71);
            this.numAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.numAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAge.Size = new System.Drawing.Size(240, 27);
            this.numAge.Value = new decimal(new int[] { 18, 0, 0, 0 });
            this.numAge.Name = "numAge";
            this.numAge.TabIndex = 12;
            // cmbGender
            //
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Location = new System.Drawing.Point(185, 117);
            this.cmbGender.Size = new System.Drawing.Size(240, 28);
            this.cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.TabIndex = 13;
            // txtPhone
            //
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(185, 163);
            this.txtPhone.Size = new System.Drawing.Size(240, 27);
            this.txtPhone.MaxLength = 15;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.TabIndex = 14;
            // cmbDeparture
            //
            this.cmbDeparture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeparture.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDeparture.FormattingEnabled = true;
            this.cmbDeparture.Location = new System.Drawing.Point(185, 209);
            this.cmbDeparture.Size = new System.Drawing.Size(240, 28);
            this.cmbDeparture.Name = "cmbDeparture";
            this.cmbDeparture.TabIndex = 15;
            this.cmbDeparture.SelectedIndexChanged += new System.EventHandler(this.RouteChanged);
            // cmbDestination
            //
            this.cmbDestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDestination.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDestination.FormattingEnabled = true;
            this.cmbDestination.Location = new System.Drawing.Point(185, 255);
            this.cmbDestination.Size = new System.Drawing.Size(240, 28);
            this.cmbDestination.Name = "cmbDestination";
            this.cmbDestination.TabIndex = 16;
            this.cmbDestination.SelectedIndexChanged += new System.EventHandler(this.RouteChanged);
            // cmbFlight
            //
            this.cmbFlight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFlight.FormattingEnabled = true;
            this.cmbFlight.Location = new System.Drawing.Point(185, 301);
            this.cmbFlight.Size = new System.Drawing.Size(240, 28);
            this.cmbFlight.DisplayMember = "Display";
            this.cmbFlight.ValueMember = "FlightId";
            this.cmbFlight.Name = "cmbFlight";
            this.cmbFlight.TabIndex = 17;
            this.cmbFlight.SelectedIndexChanged += new System.EventHandler(this.PriceInputChanged);
            // dtpDeparture
            //
            this.dtpDeparture.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeparture.Location = new System.Drawing.Point(185, 347);
            this.dtpDeparture.Size = new System.Drawing.Size(240, 27);
            this.dtpDeparture.Name = "dtpDeparture";
            this.dtpDeparture.TabIndex = 18;
            // dtpReturn
            //
            this.dtpReturn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpReturn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReturn.Location = new System.Drawing.Point(185, 393);
            this.dtpReturn.Size = new System.Drawing.Size(240, 27);
            this.dtpReturn.ShowCheckBox = true;
            this.dtpReturn.Checked = false;
            this.dtpReturn.Name = "dtpReturn";
            this.dtpReturn.TabIndex = 19;
            // cmbClass
            //
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(185, 439);
            this.cmbClass.Size = new System.Drawing.Size(240, 28);
            this.cmbClass.Items.AddRange(new object[] { "Economy", "Business", "First Class" });
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.TabIndex = 20;
            this.cmbClass.SelectedIndexChanged += new System.EventHandler(this.PriceInputChanged);
            // numTickets
            //
            this.numTickets.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numTickets.Location = new System.Drawing.Point(185, 485);
            this.numTickets.Maximum = new decimal(new int[] { 9, 0, 0, 0 });
            this.numTickets.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTickets.Size = new System.Drawing.Size(240, 27);
            this.numTickets.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTickets.Name = "numTickets";
            this.numTickets.TabIndex = 21;
            this.numTickets.ValueChanged += new System.EventHandler(this.PriceInputChanged);
            // pnlSummary
            //
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Location = new System.Drawing.Point(450, 25);
            this.pnlSummary.Size = new System.Drawing.Size(300, 330);
            this.pnlSummary.Controls.Add(this.lblSummaryTitle);
            this.pnlSummary.Controls.Add(this.lblPerTicket);
            this.pnlSummary.Controls.Add(this.lblSeats);
            this.pnlSummary.Controls.Add(this.lblMultipliers);
            this.pnlSummary.Controls.Add(this.lblTotalCaption);
            this.pnlSummary.Controls.Add(this.lblTotal);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.TabIndex = 22;
            // lblSummaryTitle
            //
            this.lblSummaryTitle.AutoSize = false;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblSummaryTitle.Location = new System.Drawing.Point(20, 18);
            this.lblSummaryTitle.Size = new System.Drawing.Size(260, 30);
            this.lblSummaryTitle.Text = "Payment Summary";
            this.lblSummaryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.TabIndex = 0;
            // lblPerTicket
            //
            this.lblPerTicket.AutoSize = false;
            this.lblPerTicket.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPerTicket.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPerTicket.Location = new System.Drawing.Point(20, 65);
            this.lblPerTicket.Size = new System.Drawing.Size(260, 26);
            this.lblPerTicket.Text = "Нэг билетийн үнэ: -";
            this.lblPerTicket.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPerTicket.Name = "lblPerTicket";
            this.lblPerTicket.TabIndex = 1;
            // lblSeats
            //
            this.lblSeats.AutoSize = false;
            this.lblSeats.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSeats.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSeats.Location = new System.Drawing.Point(20, 95);
            this.lblSeats.Size = new System.Drawing.Size(260, 26);
            this.lblSeats.Text = "Үлдсэн суудал: -";
            this.lblSeats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSeats.Name = "lblSeats";
            this.lblSeats.TabIndex = 2;
            // lblMultipliers
            //
            this.lblMultipliers.AutoSize = false;
            this.lblMultipliers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMultipliers.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMultipliers.Location = new System.Drawing.Point(20, 130);
            this.lblMultipliers.Size = new System.Drawing.Size(260, 70);
            this.lblMultipliers.Text = "Ангиллын үржвэр:\r\nEconomy x1.0  |  Business x1.8\r\nFirst Class x2.5";
            this.lblMultipliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMultipliers.Name = "lblMultipliers";
            this.lblMultipliers.TabIndex = 3;
            // lblTotalCaption
            //
            this.lblTotalCaption.AutoSize = false;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalCaption.Location = new System.Drawing.Point(20, 225);
            this.lblTotalCaption.Size = new System.Drawing.Size(260, 24);
            this.lblTotalCaption.Text = "TOTAL PRICE";
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.TabIndex = 4;
            // lblTotal
            //
            this.lblTotal.AutoSize = false;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblTotal.Location = new System.Drawing.Point(20, 250);
            this.lblTotal.Size = new System.Drawing.Size(260, 50);
            this.lblTotal.Text = "$0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 5;
            // btnConfirm
            //
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(450, 375);
            this.btnConfirm.Size = new System.Drawing.Size(300, 48);
            this.btnConfirm.Text = "CONFIRM BOOKING";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.TabIndex = 23;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(450, 433);
            this.btnCancel.Size = new System.Drawing.Size(300, 48);
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 24;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // BookingForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(770, 590);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "BookingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Book Ticket";
            this.AcceptButton = this.btnConfirm;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Controls.Add(this.lblPassengerName);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblDeparture);
            this.Controls.Add(this.lblDestination);
            this.Controls.Add(this.lblFlight);
            this.Controls.Add(this.lblDepDate);
            this.Controls.Add(this.lblRetDate);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.lblTickets);
            this.Controls.Add(this.txtPassengerName);
            this.Controls.Add(this.numAge);
            this.Controls.Add(this.cmbGender);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.cmbDeparture);
            this.Controls.Add(this.cmbDestination);
            this.Controls.Add(this.cmbFlight);
            this.Controls.Add(this.dtpDeparture);
            this.Controls.Add(this.dtpReturn);
            this.Controls.Add(this.cmbClass);
            this.Controls.Add(this.numTickets);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Load += new System.EventHandler(this.BookingForm_Load);
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTickets)).EndInit();
        }

        #endregion

        private System.Windows.Forms.Label lblPassengerName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblDeparture;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.Label lblFlight;
        private System.Windows.Forms.Label lblDepDate;
        private System.Windows.Forms.Label lblRetDate;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblTickets;
        private System.Windows.Forms.TextBox txtPassengerName;
        private System.Windows.Forms.NumericUpDown numAge;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.ComboBox cmbDeparture;
        private System.Windows.Forms.ComboBox cmbDestination;
        private System.Windows.Forms.ComboBox cmbFlight;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.DateTimePicker dtpReturn;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.NumericUpDown numTickets;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Label lblPerTicket;
        private System.Windows.Forms.Label lblSeats;
        private System.Windows.Forms.Label lblMultipliers;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}