// RangaJewellery.UI/Forms/frmMain.cs
// Main MDI container with sidebar navigation

using System;
using System.Drawing;
using System.Windows.Forms;
using RangaJewellery.BLL;
using RangaJewellery.Models;

namespace RangaJewellery.UI.Forms
{
    public class frmMain : Form
    {
        private Panel      pnlSidebar, pnlHeader, pnlContent;
        private Label      lblTitle, lblUser, lblTime;
        private Button     btnDashboard, btnCustomers, btnPayments,
                           btnInterest, btnLedger, btnLocker,
                           btnStock, btnReports,btnGoldsmiths, btnLogout;
        private System.Windows.Forms.Timer tmrClock;
        private Panel      pnlCurrentIndicator;
        private Button?    _activeBtn;

        private readonly DashboardService _dashSvc = new();

        public frmMain()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Text            = $"Ranga Jewellery Management System — {AppSession.CurrentUser?.FullName}";
            this.WindowState     = FormWindowState.Maximized;
            this.BackColor       = Color.FromArgb(245, 246, 250);
            this.MinimumSize     = new Size(1200, 700);

            // ── Header ────────────────────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 60,
                BackColor = Color.FromArgb(31, 78, 121),
            };

            lblTitle = new Label
            {
                Text      = "🏪  Ranga Jewellery Management System",
                ForeColor = Color.White,
                Font      = new Font("Arial", 15, FontStyle.Bold),
                AutoSize  = false,
                Width     = 500,
                Height    = 60,
                Left      = 220,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            lblUser = new Label
            {
                Text      = $"👤  {AppSession.CurrentUser?.FullName}  |  {AppSession.CurrentUser?.Role}",
                ForeColor = Color.FromArgb(200, 220, 255),
                Font      = new Font("Arial", 10),
                AutoSize  = false,
                Height    = 60,
                Width     = 350,
                Top       = 0,
                TextAlign = ContentAlignment.MiddleRight,
            };
            lblUser.Left = pnlHeader.Width - 380;

            lblTime = new Label
            {
                ForeColor = Color.White,
                Font      = new Font("Arial", 10, FontStyle.Bold),
                AutoSize  = false,
                Height    = 60,
                Width     = 180,
                TextAlign = ContentAlignment.MiddleRight,
            };

            tmrClock = new System.Windows.Forms.Timer { Interval = 1000 };
            tmrClock.Tick += (s, e) =>
            {
                lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
                lblTime.Left = pnlHeader.Width - 190;
            };
            tmrClock.Start();
            lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblUser, lblTime });
            pnlHeader.Resize += (s, e) =>
            {
                lblUser.Left = pnlHeader.Width - 380;
                lblTime.Left = pnlHeader.Width - 190;
            };

            // ── Sidebar ───────────────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 210,
                BackColor = Color.FromArgb(22, 55, 95),
            };

            // Shop name in sidebar
            var lblShop = new Label
            {
                Text      = "RANGA\nJEWELLERY",
                ForeColor = Color.White,
                Font      = new Font("Arial", 13, FontStyle.Bold),
                AutoSize  = false,
                Width     = 210,
                Height    = 70,
                Top       = 10,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlSidebar.Controls.Add(lblShop);

            // Nav buttons
            int top = 90;
            btnDashboard = MakeNavBtn("📊  Dashboard",    top);      top += 55;
            btnCustomers = MakeNavBtn("👥  Customers",    top);      top += 55;
            btnPayments  = MakeNavBtn("💳  Payments Log", top);      top += 55;
            btnInterest  = MakeNavBtn("🏦  Interest",     top);      top += 55;
            btnLedger    = MakeNavBtn("📒  Cash Ledger",  top);      top += 55;
            btnLocker    = MakeNavBtn("🔒  Locker",       top);      top += 55;
            btnStock     = MakeNavBtn("📦  Stock",        top);      top += 55;
            btnReports   = MakeNavBtn("📈  Reports",      top);      top += 55;
            btnGoldsmiths = MakeNavBtn("🛠️  Goldsmiths",  top);      top += 55;

            // Logout at bottom
            btnLogout = new Button
            {
                Text      = "⬅  Logout",
                Font      = new Font("Arial", 10),
                ForeColor = Color.FromArgb(255, 150, 150),
                BackColor = Color.FromArgb(22, 55, 95),
                FlatStyle = FlatStyle.Flat,
                Width     = 210,
                Height    = 45,
                Dock      = DockStyle.Bottom,
                Cursor    = Cursors.Hand,
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AppSession.CurrentUser = null;
                    var login = new frmLogin();
                    login.Show();
                    this.Close();
                }
            };

            // Wire nav buttons
            btnDashboard.Click += (s, e) => { SetActive(btnDashboard); LoadDashboard(); };
            btnCustomers.Click += (s, e) => { SetActive(btnCustomers); LoadForm(new frmCustomers()); };
            btnPayments.Click  += (s, e) => { SetActive(btnPayments);  LoadForm(new frmPaymentsLog()); };
            btnInterest.Click  += (s, e) => { SetActive(btnInterest);  LoadForm(new frmInterest()); };
            btnLedger.Click    += (s, e) => { SetActive(btnLedger);    LoadForm(new frmLedger()); };
            btnLocker.Click    += (s, e) => { SetActive(btnLocker);    LoadForm(new frmLocker()); };
            btnStock.Click     += (s, e) => { SetActive(btnStock);     LoadForm(new frmStock()); };
            btnReports.Click   += (s, e) => { SetActive(btnReports);   LoadForm(new frmReports()); };
            btnGoldsmiths.Click += (s, e) => { SetActive(btnGoldsmiths); LoadForm(new frmGoldsmiths()); };

            pnlSidebar.Controls.AddRange(new Control[]
            {
                lblShop, btnDashboard, btnCustomers, btnPayments,
                btnInterest, btnLedger, btnLocker, btnStock, btnReports, btnGoldsmiths, btnLogout
            });

            // ── Content area ──────────────────────────────────────────────
            pnlContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 246, 250),
                Padding   = new Padding(20),
            };

            this.Controls.AddRange(new Control[] { pnlContent, pnlSidebar, pnlHeader });
            SetActive(btnDashboard);
        }

        private Button MakeNavBtn(string text, int top)
        {
            var btn = new Button
            {
                Text      = text,
                Font      = new Font("Arial", 10),
                ForeColor = Color.FromArgb(190, 210, 240),
                BackColor = Color.FromArgb(22, 55, 95),
                FlatStyle = FlatStyle.Flat,
                Width     = 210,
                Height    = 50,
                Top       = top,
                Left      = 0,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(20, 0, 0, 0),
                Cursor    = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 80, 130);
            return btn;
        }

        private void SetActive(Button btn)
        {
            if (_activeBtn != null)
            {
                _activeBtn.BackColor = Color.FromArgb(22, 55, 95);
                _activeBtn.ForeColor = Color.FromArgb(190, 210, 240);
            }
            btn.BackColor = Color.FromArgb(46, 117, 182);
            btn.ForeColor = Color.White;
            _activeBtn = btn;
        }

        private void LoadForm(Form childForm)
        {
            pnlContent.Controls.Clear();
            childForm.TopLevel     = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock         = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void LoadDashboard()
        {
            pnlContent.Controls.Clear();
            try
            {
                var data = _dashSvc.GetDashboardData();
                var dash = new frmDashboard(data);
                dash.TopLevel     = false;
                dash.FormBorderStyle = FormBorderStyle.None;
                dash.Dock         = DockStyle.Fill;
                pnlContent.Controls.Add(dash);
                dash.Show();
            }
            catch (Exception ex)
            {
                var lbl = new Label
                {
                    Text      = $"Could not load dashboard.\n\n{ex.Message}\n\nPlease check database connection.",
                    Font      = new Font("Arial", 11),
                    ForeColor = Color.Red,
                    Dock      = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                pnlContent.Controls.Add(lbl);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrClock?.Stop();
            base.OnFormClosed(e);
        }
    }
}
