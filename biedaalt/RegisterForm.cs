using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AirTicketBooking
{
    public partial class RegisterForm : Form
    {

        /// <summary>Амжилттай бүртгүүлсэн хэрэглэгчийн нэр (LoginForm-д ашиглана).</summary>
        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool hide = !chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = hide;
            txtConfirm.UseSystemPasswordChar = hide;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (!Regex.IsMatch(user, @"^[A-Za-z0-9_]{3,20}$"))
            {
                Theme.Warn("Username нь 3-20 тэмдэгт байх ба зөвхөн латин үсэг, тоо, _ агуулна.");
                txtUsername.Focus();
                return;
            }

            if (pass.Length < 4)
            {
                Theme.Warn("Password хамгийн багадаа 4 тэмдэгт байна.");
                txtPassword.Focus();
                return;
            }

            if (pass != confirm)
            {
                Theme.Warn("Password хоёр таарахгүй байна.");
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                Database.RegisterUser(user, pass);

                RegisteredUsername = user;
                Theme.Info("Account амжилттай үүслээ!\nОдоо \"" + user + "\" нэрээр нэвтэрч болно.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex)
            {
                Theme.Warn(ex.Message);
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                Theme.Error("Account үүсгэхэд алдаа гарлаа:\n" + ex.Message);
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
