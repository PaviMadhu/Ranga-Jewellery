// RangaJewellery.UI/Forms/frmLogin.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using RangaJewellery.BLL;
using RangaJewellery.Models;

namespace RangaJewellery.UI.Forms
{
    public class frmLogin : Form
    {
        private Panel      pnlHeader;
        private Label      lblTitle, lblSubtitle;
        private Label      lblUsername, lblPassword;
        private TextBox    txtUsername, txtPassword;
        private Button     btnLogin;
        private Label      lblError;
        private PictureBox picLogo;

        private readonly AuthService _authSvc = new();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text            = "Ranga Jewellery — Login";
            this.Size            = new Size(450, 520);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;

            // Header panel
            pnlHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 160,
                BackColor = Color.FromArgb(31, 78, 121)
            };

            lblTitle = new Label
            {
                Text      = "Ranga Jewellery",
                ForeColor = Color.White,
                Font      = new Font("Arial", 22, FontStyle.Bold),
                AutoSize  = false,
                Width     = 420,
                Height    = 50,
                Top       = 40,
                Left      = 15,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            lblSubtitle = new Label
            {
                Text      = "Management System",
                ForeColor = Color.FromArgb(200, 200, 200),
                Font      = new Font("Arial", 13),
                AutoSize  = false,
                Width     = 420,
                Height    = 30,
                Top       = 90,
                Left      = 15,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });

            // Username
            lblUsername = MakeLabel("Username", 190, 30);
            txtUsername = MakeTextBox(220, 40);
            txtUsername.Text = "admin";

            // Password
            lblPassword = MakeLabel("Password", 270, 30);
            txtPassword = MakeTextBox(300, 40);
            txtPassword.PasswordChar = '•';
            txtPassword.Text = "admin123";

            // Error label
            lblError = new Label
            {
                ForeColor = Color.Red,
                Font      = new Font("Arial", 9),
                AutoSize  = false,
                Width     = 380,
                Height    = 30,
                Left      = 35,
                Top       = 355,
                Visible   = false,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            // Login button
            btnLogin = new Button
            {
                Text      = "LOGIN",
                Width     = 380,
                Height    = 45,
                Left      = 35,
                Top       = 390,
                BackColor = Color.FromArgb(31, 78, 121),
                ForeColor = Color.White,
                Font      = new Font("Arial", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Enter key submits
            txtPassword.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) BtnLogin_Click(s, e); };
            txtUsername.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) txtPassword.Focus(); };

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblUsername, txtUsername,
                lblPassword, txtPassword, lblError, btnLogin
            });
        }

        private Label MakeLabel(string text, int top, int height)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 78, 121),
                Left      = 35,
                Top       = top,
                Width     = 100,
                Height    = height,
            };
        }

        private TextBox MakeTextBox(int top, int height)
        {
            var tb = new TextBox
            {
                Left      = 35,
                Top       = top,
                Width     = 380,
                Height    = height,
                Font      = new Font("Arial", 12),
                BorderStyle = BorderStyle.FixedSingle,
            };
            return tb;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Visible = false;
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowError("Please enter your username.");
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text    = "Logging in...";

            try
            {
                var user = _authSvc.Login(txtUsername.Text.Trim(), txtPassword.Text);
                if (user != null)
                {
                    AppSession.CurrentUser = user;
                    var mainForm = new frmMain();
                    mainForm.Show();
                    this.Hide();
                    mainForm.FormClosed += (s, args) => this.Close();
                }
                else
                {
                    ShowError("Invalid username or password. Please try again.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Connection error: {ex.Message}");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text    = "LOGIN";
            }
        }

        private void ShowError(string message)
        {
            lblError.Text    = message;
            lblError.Visible = true;
        }
    }
}
