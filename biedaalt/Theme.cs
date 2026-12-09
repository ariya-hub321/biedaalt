using System.Drawing;
using System.Windows.Forms;

namespace AirTicketBooking
{
    /// <summary>
    /// Бүх form-д ашиглагдах өнгө, фонт, товч/хүснэгтийн загвар болон MessageBox туслахууд.
    /// </summary>
    public static class Theme
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Dark = Color.FromArgb(15, 23, 42);
        public static readonly Color Sidebar = Color.FromArgb(30, 41, 59);
        public static readonly Color Back = Color.FromArgb(241, 245, 249);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Gray = Color.FromArgb(100, 116, 139);
        public static readonly Color TextColor = Color.FromArgb(30, 41, 59);

        public static readonly Font Normal = new Font("Segoe UI", 10F);
        public static readonly Font Bold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Title = new Font("Segoe UI", 20F, FontStyle.Bold);

        public static void StyleButton(Button b, Color back)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Font = Bold;
            b.Cursor = Cursors.Hand;
        }

        public static void StyleGrid(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = Bold;
            g.DefaultCellStyle.Font = Normal;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            g.DefaultCellStyle.SelectionForeColor = Dark;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.RowTemplate.Height = 32;
            g.GridColor = Color.FromArgb(226, 232, 240);
        }

        public static Label Lbl(string text, int x, int y, int w)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 28),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = Normal,
                ForeColor = TextColor
            };
        }

        public static T Place<T>(T c, int x, int y, int w) where T : Control
        {
            c.Location = new Point(x, y);
            c.Width = w;
            c.Font = Normal;
            return c;
        }

        public static void Info(string msg)
        {
            MessageBox.Show(msg, "Мэдээлэл", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warn(string msg)
        {
            MessageBox.Show(msg, "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(string msg)
        {
            MessageBox.Show(msg, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(string msg)
        {
            return MessageBox.Show(msg, "Баталгаажуулалт", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
