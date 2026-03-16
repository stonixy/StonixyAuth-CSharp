using System;
using System.Windows.Forms;
using System.Drawing;

namespace Stonixy
{
    public partial class SAuthMainDashboard : Form
    {
        private AuthResponse _data;

        public SAuthMainDashboard(AuthResponse data)
        {
            _data = data;
            InitializeComponent();
            ApplyRuntimeData();
        }

        private void ApplyRuntimeData()
        {
            if (_data == null || _data.info == null) return;

            lblWelcome.Text = $"Welcome, {_data.info.username}!";
            lblPage.Text = $"ACTIVE PAGE: {(_data.info.user_var?.ToUpper() == "NONE" ? "DEFAULT" : _data.info.user_var?.ToUpper())}";
            
            var expiry = _data.info.expires_at.HasValue ? _data.info.expires_at.Value.ToString("yyyy-MM-dd") : "Lifetime";
            lblInfo.Text = $"Variable: {_data.info.user_var}\nExpires: {expiry}\nHardware ID: {(_data.info.hwid?.Length > 12 ? _data.info.hwid.Substring(0, 12) + "..." : _data.info.hwid)}";

            if (_data.variables != null)
            {
                lstVars.Items.Clear();
                foreach (var v in _data.variables)
                    lstVars.Items.Add($"{v.Key}: {v.Value}");
            }

            pnlPremium.Visible = _data.info.user_var?.ToLower().Contains("pro") == true || _data.info.user_var?.ToLower().Contains("vip") == true;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new SAuthLoginForm().Show();
        }
    }
}
