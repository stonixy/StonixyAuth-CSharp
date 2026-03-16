using System;
using System.Windows.Forms;

namespace Stonixy
{
    public partial class SAuthLoginForm : Form
    {
        public SAuthLoginForm()
        {
            InitializeComponent();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new SAuthRegisterForm().Show();
            this.Hide();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter credentials.");
                return;
            }

            lblStatus.Text = "STATUS: CONNECTING...";
            lblStatus.ForeColor = System.Drawing.Color.LightBlue;

            var result = await AuthClient.App.Login(user, pass);

            if (result.success)
            {
                lblStatus.Text = "STATUS: SUCCESS";
                lblStatus.ForeColor = System.Drawing.Color.LimeGreen;
                this.Hide();
                new SAuthMainDashboard(result).Show();
            }
            else
            {
                string error = !string.IsNullOrEmpty(result.message) ? result.message : result.error;
                lblStatus.Text = $"STATUS: ERROR";
                lblStatus.ForeColor = System.Drawing.Color.Salmon;
                MessageBox.Show(error, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
