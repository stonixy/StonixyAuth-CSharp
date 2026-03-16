using System;
using System.Windows.Forms;

namespace Stonixy
{
    public partial class SAuthRegisterForm : Form
    {
        public SAuthRegisterForm()
        {
            InitializeComponent();
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            foreach (Form f in Application.OpenForms) if (f is SAuthLoginForm) { f.Show(); break; }
            this.Close();
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();
            string lic = txtLicense.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(lic))
            {
                MessageBox.Show("All fields required.");
                return;
            }

            lblStatus.Text = "STATUS: PROCESSING...";
            var res = await AuthClient.App.Register(user, pass, lic);

            if (res.success)
            {
                MessageBox.Show(res.message, "Account Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                foreach (Form f in Application.OpenForms) if (f is SAuthLoginForm) { f.Show(); break; }
                this.Close();
            }
            else
            {
                MessageBox.Show(res.message ?? res.error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
