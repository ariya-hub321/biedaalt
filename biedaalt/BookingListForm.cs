using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace AirTicketBooking
{
    public partial class BookingListForm : Form
    {

        private readonly bool _cancelMode;

        public BookingListForm(bool cancelMode)
        {
            _cancelMode = cancelMode;
            InitializeComponent();

            Text = _cancelMode ? "Cancel Booking" : "Booking List";
            lblTitle.Text = _cancelMode ? "Захиалга цуцлах" : "Захиалгын жагсаалт";
            lblHint.Text = _cancelMode
                ? "Цуцлах захиалгаа жагсаалтаас сонгоод \"Cancel Booking\" товчийг дарна уу."
                : "Нэр, утас, Flight ID эсвэл Booking ID-аар хайж болно.";
            Theme.StyleGrid(dgvBookings);
        }

        private void BookingListForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
        }

        // ---------- READ: захиалгуудыг хайлттай нь уншина ----------
        private void LoadBookings()
        {
            try
            {
                string sql =
                    "SELECT b.BookingId, p.FullName AS Passenger, p.Phone, f.FlightId, " +
                    "f.DepartureCity + N' - ' + f.DestinationCity AS Route, " +
                    "b.DepartureDate, b.ReturnDate, b.FlightClass, b.TicketCount AS Tickets, " +
                    "b.TotalPrice, b.Status " +
                    "FROM dbo.Booking b " +
                    "INNER JOIN dbo.Passenger p ON p.PassengerId = b.PassengerId " +
                    "INNER JOIN dbo.Flight f ON f.FlightId = b.FlightId " +
                    "WHERE (@s = N'' OR p.FullName LIKE N'%' + @s + N'%' " +
                    "OR p.Phone LIKE N'%' + @s + N'%' " +
                    "OR f.FlightId LIKE N'%' + @s + N'%' " +
                    "OR CAST(b.BookingId AS NVARCHAR(20)) = @s) " +
                    "ORDER BY b.BookingId DESC";

                var param = new SqlParameter("@s", SqlDbType.NVarChar, 100)
                {
                    Value = txtSearch.Text.Trim()
                };

                dgvBookings.DataSource = Database.Query(sql, param);

                dgvBookings.Columns["BookingId"].HeaderText = "Booking ID";
                dgvBookings.Columns["FlightId"].HeaderText = "Flight ID";
                dgvBookings.Columns["DepartureDate"].HeaderText = "Departure Date";
                dgvBookings.Columns["DepartureDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                dgvBookings.Columns["ReturnDate"].HeaderText = "Return Date";
                dgvBookings.Columns["ReturnDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                dgvBookings.Columns["FlightClass"].HeaderText = "Class";
                dgvBookings.Columns["TotalPrice"].HeaderText = "Total Price ($)";
                dgvBookings.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";

                lblCount.Text = "Олдсон захиалга: " + dgvBookings.Rows.Count;
            }
            catch (Exception ex)
            {
                Theme.Error("Захиалга уншихад алдаа гарлаа:\n" + ex.Message);
            }
        }

        private int GetSelectedBookingId()
        {
            if (dgvBookings.CurrentRow == null) return -1;
            object v = dgvBookings.CurrentRow.Cells["BookingId"].Value;
            return v == null ? -1 : Convert.ToInt32(v);
        }

        private string GetSelectedStatus()
        {
            if (dgvBookings.CurrentRow == null) return "";
            object v = dgvBookings.CurrentRow.Cells["Status"].Value;
            return v == null ? "" : v.ToString();
        }

        // ---------- Товчнуудын Click event ----------
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadBookings();   // Бичих тусам шууд хайна
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadBookings();
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            int id = GetSelectedBookingId();
            if (id < 0)
            {
                Theme.Warn("Эхлээд жагсаалтаас захиалгаа сонгоно уу.");
                return;
            }

            if (GetSelectedStatus() != "Confirmed")
            {
                Theme.Warn("Энэ захиалга аль хэдийн цуцлагдсан байна.");
                return;
            }

            if (!Theme.Confirm("Booking ID " + id + " захиалгыг цуцлах уу?\nСуудлууд нислэгт буцаан нэмэгдэнэ."))
                return;

            try
            {
                Database.CancelBooking(id);
                Theme.Info("Захиалга амжилттай цуцлагдлаа.");
                LoadBookings();
            }
            catch (InvalidOperationException ex)
            {
                Theme.Warn(ex.Message);
                LoadBookings();
            }
            catch (Exception ex)
            {
                Theme.Error("Захиалга цуцлахад алдаа гарлаа:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedBookingId();
            if (id < 0)
            {
                Theme.Warn("Эхлээд жагсаалтаас захиалгаа сонгоно уу.");
                return;
            }

            if (!Theme.Confirm("Booking ID " + id + " захиалгыг бүр мөсөн УСТГАХ уу?\nЭнэ үйлдлийг буцаах боломжгүй."))
                return;

            try
            {
                Database.DeleteBooking(id);
                Theme.Info("Захиалга устгагдлаа.");
                LoadBookings();
            }
            catch (InvalidOperationException ex)
            {
                Theme.Warn(ex.Message);
                LoadBookings();
            }
            catch (Exception ex)
            {
                Theme.Error("Захиалга устгахад алдаа гарлаа:\n" + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Цуцлагдсан захиалгыг улаанаар, баталгаажсаныг ногооноор харуулна
        private void dgvBookings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            if (dgvBookings.Columns[e.ColumnIndex].Name != "Status") return;

            e.CellStyle.Font = Theme.Bold;
            e.CellStyle.ForeColor = e.Value.ToString() == "Cancelled" ? Theme.Danger : Theme.Success;
        }
    }
}
