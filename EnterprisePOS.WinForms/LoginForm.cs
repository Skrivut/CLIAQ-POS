using System;
using System.Drawing;
using System.Windows.Forms;
using EnterprisePOS.Domain;
using EnterprisePOS.Services;

namespace EnterprisePOS.WinForms
{
    public sealed class LoginForm : Form
    {
        private readonly TextBox txtUsername = new TextBox();
        private readonly TextBox txtPassword = new TextBox();
        private readonly Button btnLogin = new Button();
        private readonly Label lblStatus = new Label();

        public LoginForm()
        {
            Text = "Enterprise Store - Sign In";
            Width = 430;
            Height = 320;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(30, 58, 120)
            };
            header.Controls.Add(new Label
            {
                Text = "ENTERPRISE POS",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(32, 24, 32, 16),
                ColumnCount = 2,
                RowCount = 4
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtPassword.PasswordChar = '●';

            btnLogin.Text = "Sign In";
            btnLogin.BackColor = Color.FromArgb(30, 58, 120);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Height = 36;
            btnLogin.Dock = DockStyle.Top;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += OnLoginClicked;
            AcceptButton = btnLogin;

            AddRow(layout, "Username", txtUsername, 0);
            AddRow(layout, "Password", txtPassword, 1);
            layout.Controls.Add(btnLogin, 1, 2);

            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.AutoSize = true;
            lblStatus.Padding = new Padding(0, 8, 0, 0);
            layout.Controls.Add(lblStatus, 0, 3);
            layout.SetColumnSpan(lblStatus, 2);

            Controls.Add(layout);
            Controls.Add(header);
        }

        private static void AddRow(TableLayoutPanel layout, string caption, Control control, int row)
        {
            layout.Controls.Add(new Label
            {
                Text = caption,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Padding = new Padding(0, 6, 0, 8)
            }, 0, row);
            control.Dock = DockStyle.Top;
            control.Margin = new Padding(0, 0, 0, 10);
            layout.Controls.Add(control, 1, row);
        }

        private void OnLoginClicked(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username.Length == 0 || txtPassword.Text.Length == 0)
            {
                lblStatus.Text = "Please enter your username and password.";
                return;
            }

            try
            {
                User user = new AuthService().Login(username, txtPassword.Text);
                if (user == null)
                {
                    lblStatus.Text = "Invalid username, password, or inactive account.";
                    return;
                }

                lblStatus.Text = "";
                Hide();
                using (var main = new MainForm(user))
                {
                    main.ShowDialog(this);
                }
                txtPassword.Clear();
                Show();
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Database error: " + ex.Message;
            }
        }
    }
}
