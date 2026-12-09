using System;
using System.Drawing;
using System.Windows.Forms;

namespace AirTicketBooking
{
    public partial class LoginForm : Form
    {

        public LoginForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // DB, хүснэгтүүдийг бэлэн болгоно. Амжилттай бол true.
        private bool PrepareDatabase()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                Database.Initialize();
                return true;
            }
            catch (Exception ex)
            {
                Theme.Error("Өгөгдлийн сантай холбогдож чадсангүй:\n\n" + ex.Message +
                            "\n\nSQL Server ажиллаж байгаа эсэх болон Database.cs дахь Server нэрийг шалгана уу.");
                return false;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (user.Length == 0 || pass.Length == 0)
            {
                Theme.Warn("Username болон Password-оо оруулна уу!");
                return;
            }

            if (!PrepareDatabase()) return;

            bool ok;
            try
            {
                ok = Database.ValidateLogin(user, pass);
            }
            catch (Exception ex)
            {
                Theme.Error("Нэвтрэхэд алдаа гарлаа:\n" + ex.Message);
                return;
            }

            if (!ok)
            {
                Theme.Error("Нэвтрэх нэр эсвэл нууц үг буруу байна!");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            var main = new MainForm(user);
            main.FormClosed += (s, args) =>
            {
                if (main.LoggedOut)
                {
                    txtPassword.Clear();
                    Show();
                    txtUsername.Focus();
                }
                else
                {
                    Close();   // Үндсэн цонхыг X-ээр хаасан бол програм дуусна
                }
            };
            Hide();
            main.Show();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!PrepareDatabase()) return;

            using (var reg = new RegisterForm())
            {
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = reg.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
