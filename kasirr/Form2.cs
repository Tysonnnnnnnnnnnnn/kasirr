using System;
using System.Windows.Forms;

namespace Kasir
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            // opsional: tombol Enter langsung klik Login
            this.AcceptButton = btnLogin;

            txtPassword.PasswordChar = '*';
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            {
                // cek apakah username & password terisi
                if (!string.IsNullOrWhiteSpace(txtUsername.Text) &&
                    !string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    this.Hide(); // sembunyikan form login

                    Form1 kasir = new Form1();
                    kasir.FormClosed += (s, args) => this.Close(); // kalau Form1 ditutup, aplikasi keluar
                    kasir.Show();
                }
                else
                {
                    MessageBox.Show("Username dan Password harus diisi!",
                                    "Login Gagal",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
