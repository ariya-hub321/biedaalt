using System;
using System.Drawing;
using System.Windows.Forms;

namespace AirTicketBooking
{
    public partial class MainForm : Form
    {

        private readonly string _username;

        /// <summary>Logout дарсан бол true — Login form дахин харагдана.</summary>
        public bool LoggedOut { get; private set; }

        public MainForm(string username)
        {
            _username = username;
            InitializeComponent();
            lblUser.Text = "Хэрэглэгч: " + _username;
            Theme.StyleGrid(dgvFlights);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadFlights();
        }

        // ---------- Нислэгийн мэдээлэл ----------
        private void LoadFlights()
        {
            try
            {
                dgvFlights.DataSource = Database.Query(
                    "SELECT FlightId, AirlineName, DepartureCity, DestinationCity, " +
                    "DepartureTime, ArrivalTime, BasePrice, AvailableSeats FROM dbo.Flight ORDER BY FlightId");

                dgvFlights.Columns["FlightId"].HeaderText = "Flight ID";
                dgvFlights.Columns["AirlineName"].HeaderText = "Airline Name";
                dgvFlights.Columns["DepartureCity"].HeaderText = "Departure City";
                dgvFlights.Columns["DestinationCity"].HeaderText = "Destination City";
                dgvFlights.Columns["DepartureTime"].HeaderText = "Departure Time";
                dgvFlights.Columns["ArrivalTime"].HeaderText = "Arrival Time";
                dgvFlights.Columns["BasePrice"].HeaderText = "Ticket Price ($)";
                dgvFlights.Columns["BasePrice"].DefaultCellStyle.Format = "N2";
                dgvFlights.Columns["AvailableSeats"].HeaderText = "Available Seats";

                lblFlightCount.Text = "Нийт нислэг: " + dgvFlights.Rows.Count +
                                      "   |   Захиалахын тулд мөрөө сонгоод Book Ticket дарна уу (эсвэл мөр дээр давхар товшино).";
            }
            catch (Exception ex)
            {
                Theme.Error("Нислэгийн мэдээлэл уншихад алдаа гарлаа:\n" + ex.Message);
            }
        }

        private string GetSelectedFlightId()
        {
            if (dgvFlights.CurrentRow == null) return null;
            object v = dgvFlights.CurrentRow.Cells["FlightId"].Value;
            return v == null ? null : v.ToString();
        }

        // ---------- Товчнуудын Click event ----------
        private void btnFlights_Click(object sender, EventArgs e)
        {
            LoadFlights();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            using (var f = new BookingForm(GetSelectedFlightId()))
            {
                f.ShowDialog(this);
            }
            LoadFlights();   // Суудлын тоо өөрчлөгдсөн тул дахин ачаална
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            using (var f = new BookingListForm(false))
            {
                f.ShowDialog(this);
            }
            LoadFlights();
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            using (var f = new BookingListForm(true))
            {
                f.ShowDialog(this);
            }
            LoadFlights();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (Theme.Confirm("Системээс гарах уу?"))
            {
                LoggedOut = true;
                Close();
            }
        }

        private void dgvFlights_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnBook_Click(sender, EventArgs.Empty);
        }
    }
}
