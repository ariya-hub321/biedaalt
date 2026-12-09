using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AirTicketBooking
{
    public partial class BookingForm : Form
    {

        private bool _loading = true;
        private readonly string _preselectFlightId;

        public BookingForm(string preselectFlightId = null)
        {
            _preselectFlightId = preselectFlightId;
            InitializeComponent();
            dtpDeparture.MinDate = DateTime.Today;
            cmbGender.SelectedIndex = 0;
            cmbClass.SelectedIndex = 0;
        }

        // ---------- Form ачаалагдахад ----------
        private void BookingForm_Load(object sender, EventArgs e)
        {
            try
            {
                _loading = true;

                DataTable dt = Database.Query(
                    "SELECT DepartureCity AS City FROM dbo.Flight " +
                    "UNION SELECT DestinationCity FROM dbo.Flight ORDER BY City");

                var cities = new List<string>();
                foreach (DataRow r in dt.Rows) cities.Add(r["City"].ToString());

                cmbDeparture.DataSource = new List<string>(cities);
                cmbDestination.DataSource = new List<string>(cities);

                if (cities.Contains("Ulaanbaatar")) cmbDeparture.SelectedItem = "Ulaanbaatar";
                if (cities.Contains("Seoul")) cmbDestination.SelectedItem = "Seoul";

                if (!string.IsNullOrEmpty(_preselectFlightId))
                {
                    DataTable p = Database.Query(
                        "SELECT DepartureCity, DestinationCity FROM dbo.Flight WHERE FlightId=@id",
                        new SqlParameter("@id", _preselectFlightId));
                    if (p.Rows.Count > 0)
                    {
                        cmbDeparture.SelectedItem = p.Rows[0]["DepartureCity"].ToString();
                        cmbDestination.SelectedItem = p.Rows[0]["DestinationCity"].ToString();
                    }
                }

                _loading = false;
                LoadFlightOptions();

                if (!string.IsNullOrEmpty(_preselectFlightId))
                    cmbFlight.SelectedValue = _preselectFlightId;

                UpdateTotal();
            }
            catch (Exception ex)
            {
                _loading = false;
                Theme.Error("Өгөгдөл уншихад алдаа гарлаа:\n" + ex.Message);
            }
        }

        // ---------- Чиглэл солигдоход тохирох нислэгүүдийг гаргах ----------
        private void RouteChanged(object sender, EventArgs e)
        {
            LoadFlightOptions();
        }

        private void LoadFlightOptions()
        {
            if (_loading) return;
            if (cmbDeparture.SelectedItem == null || cmbDestination.SelectedItem == null) return;

            try
            {
                DataTable dt = Database.Query(
                    "SELECT FlightId, AirlineName, DepartureTime, ArrivalTime, BasePrice, AvailableSeats " +
                    "FROM dbo.Flight WHERE DepartureCity=@d AND DestinationCity=@a ORDER BY DepartureTime",
                    new SqlParameter("@d", cmbDeparture.SelectedItem.ToString()),
                    new SqlParameter("@a", cmbDestination.SelectedItem.ToString()));

                dt.Columns.Add("Display", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    row["Display"] = row["FlightId"] + " | " + row["AirlineName"] + " | " +
                                     row["DepartureTime"] + "-" + row["ArrivalTime"] + " | $" +
                                     ((decimal)row["BasePrice"]).ToString("N0");
                }

                cmbFlight.DataSource = dt;
                UpdateTotal();
            }
            catch (Exception ex)
            {
                Theme.Error("Нислэг хайхад алдаа гарлаа:\n" + ex.Message);
            }
        }

        private void PriceInputChanged(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        // ---------- Нийт үнийг автоматаар бодох ----------
        private void UpdateTotal()
        {
            if (lblTotal == null || _loading) return;

            var drv = cmbFlight.SelectedItem as DataRowView;
            if (drv == null)
            {
                lblPerTicket.Text = "Нэг билетийн үнэ: -";
                lblSeats.Text = "Үлдсэн суудал: -";
                lblTotal.Text = "$0.00";
                return;
            }

            decimal basePrice = (decimal)drv["BasePrice"];
            decimal unit = basePrice * Database.GetMultiplier(cmbClass.Text);
            decimal total = unit * numTickets.Value;

            lblPerTicket.Text = "Нэг билетийн үнэ: $" + unit.ToString("N2");
            lblSeats.Text = "Үлдсэн суудал: " + drv["AvailableSeats"];
            lblTotal.Text = "$" + total.ToString("N2");
        }

        // ---------- CONFIRM BOOKING ----------
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // ----- Validation -----
            string name = txtPassengerName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (name.Length < 2 || !Regex.IsMatch(name, @"^[\p{L} .'\-]+$"))
            {
                Theme.Warn("Зорчигчийн нэрийг зөв оруулна уу (зөвхөн үсэг).");
                txtPassengerName.Focus();
                return;
            }

            if (numAge.Value < 1 || numAge.Value > 120)
            {
                Theme.Warn("Нас 1-120 хооронд байх ёстой.");
                numAge.Focus();
                return;
            }

            if (cmbGender.SelectedIndex < 0)
            {
                Theme.Warn("Хүйсээ сонгоно уу.");
                cmbGender.Focus();
                return;
            }

            if (!Regex.IsMatch(phone, @"^\+?[0-9\s\-]{8,15}$"))
            {
                Theme.Warn("Утасны дугаар буруу байна (8-15 орон, зөвхөн тоо).");
                txtPhone.Focus();
                return;
            }

            if (cmbDeparture.SelectedItem == null || cmbDestination.SelectedItem == null)
            {
                Theme.Warn("Хөдлөх болон очих хотыг сонгоно уу.");
                return;
            }

            if (cmbDeparture.SelectedItem.ToString() == cmbDestination.SelectedItem.ToString())
            {
                Theme.Warn("Хөдлөх болон очих хот ижил байж болохгүй.");
                cmbDestination.Focus();
                return;
            }

            var drv = cmbFlight.SelectedItem as DataRowView;
            if (drv == null)
            {
                Theme.Warn("Энэ чиглэлд нислэг олдсонгүй. Өөр хот сонгоно уу.");
                cmbFlight.Focus();
                return;
            }

            if (dtpDeparture.Value.Date < DateTime.Today)
            {
                Theme.Warn("Хөдлөх огноо өнгөрсөн байж болохгүй.");
                dtpDeparture.Focus();
                return;
            }

            DateTime? returnDate = null;
            if (dtpReturn.Checked)
            {
                if (dtpReturn.Value.Date < dtpDeparture.Value.Date)
                {
                    Theme.Warn("Буцах огноо хөдлөх огнооноос өмнө байж болохгүй.");
                    dtpReturn.Focus();
                    return;
                }
                returnDate = dtpReturn.Value.Date;
            }

            int tickets = (int)numTickets.Value;
            int seats = (int)drv["AvailableSeats"];
            if (tickets > seats)
            {
                Theme.Warn("Сонгосон нислэгт зөвхөн " + seats + " суудал үлдсэн байна.");
                numTickets.Focus();
                return;
            }

            if (!Theme.Confirm("Захиалгыг баталгаажуулах уу?\n\nНийт үнэ: " + lblTotal.Text))
                return;

            // ----- Хадгалах -----
            try
            {
                Cursor = Cursors.WaitCursor;
                int bookingId = Database.CreateBooking(
                    name, (int)numAge.Value, cmbGender.Text, phone,
                    drv["FlightId"].ToString(), dtpDeparture.Value.Date, returnDate,
                    cmbClass.Text, tickets);

                Theme.Info("Захиалга амжилттай баталгаажлаа!\n\nBooking ID: " + bookingId +
                           "\nНийт үнэ: " + lblTotal.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                Theme.Warn(ex.Message);
                LoadFlightOptions();
            }
            catch (Exception ex)
            {
                Theme.Error("Захиалга хадгалахад алдаа гарлаа:\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
