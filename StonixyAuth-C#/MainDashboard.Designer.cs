using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace Stonixy
{
    partial class SAuthMainDashboard
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblPage = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblVars = new System.Windows.Forms.Label();
            this.lstVars = new System.Windows.Forms.ListBox();
            this.pnlPremium = new System.Windows.Forms.Panel();
            this.lblPremiumText = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblWelcome
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(30, 30);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(440, 40);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome!";

            // lblPage
            this.lblPage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.lblPage.Location = new System.Drawing.Point(30, 60);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(440, 20);
            this.lblPage.TabIndex = 1;
            this.lblPage.Text = "ACTIVE PAGE: ...";

            // lblInfo
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location = new System.Drawing.Point(35, 80);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(430, 80);
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Text = "Loading details...";

            // lblVars
            this.lblVars.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVars.Location = new System.Drawing.Point(35, 170);
            this.lblVars.Name = "lblVars";
            this.lblVars.Size = new System.Drawing.Size(200, 25);
            this.lblVars.TabIndex = 3;
            this.lblVars.Text = "Server Variables:";

            // lstVars
            this.lstVars.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(24)))));
            this.lstVars.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstVars.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstVars.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lstVars.FormattingEnabled = true;
            this.lstVars.ItemHeight = 14;
            this.lstVars.Location = new System.Drawing.Point(35, 200);
            this.lstVars.Name = "lstVars";
            this.lstVars.Size = new System.Drawing.Size(420, 100);
            this.lstVars.TabIndex = 4;

            // pnlPremium
            this.pnlPremium.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(0)))));
            this.pnlPremium.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPremium.Controls.Add(this.lblPremiumText);
            this.pnlPremium.Location = new System.Drawing.Point(35, 310);
            this.pnlPremium.Name = "pnlPremium";
            this.pnlPremium.Size = new System.Drawing.Size(420, 40);
            this.pnlPremium.TabIndex = 5;
            this.pnlPremium.Visible = false;

            // lblPremiumText
            this.lblPremiumText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPremiumText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPremiumText.ForeColor = System.Drawing.Color.Gold;
            this.lblPremiumText.Location = new System.Drawing.Point(0, 0);
            this.lblPremiumText.Name = "lblPremiumText";
            this.lblPremiumText.Size = new System.Drawing.Size(418, 38);
            this.lblPremiumText.TabIndex = 0;
            this.lblPremiumText.Text = "✨ PREMIUM FEATURES UNLOCKED ✨";
            this.lblPremiumText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Location = new System.Drawing.Point(35, 360);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // MainDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(14)))));
            this.ClientSize = new System.Drawing.Size(500, 450);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.pnlPremium);
            this.Controls.Add(this.lstVars);
            this.Controls.Add(this.lblVars);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblPage);
            this.Controls.Add(this.lblWelcome);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "SAuthMainDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stonixy Dashboard";
            this.pnlPremium.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblVars;
        private System.Windows.Forms.ListBox lstVars;
        private System.Windows.Forms.Panel pnlPremium;
        private System.Windows.Forms.Label lblPremiumText;
        private System.Windows.Forms.Button btnLogout;
    }
}
