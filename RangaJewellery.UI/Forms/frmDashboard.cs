// RangaJewellery.UI/Forms/frmDashboard.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using RangaJewellery.BLL;

namespace RangaJewellery.UI.Forms
{
    public class frmDashboard : Form
    {
        private readonly DashboardData _data;
        private PictureBox? picLogo;

        public frmDashboard(DashboardData data)
        {
            _data = data;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Text = "Dashboard";

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // Title
            var lblTitle = new Label
            {
                Text = $"📊  Dashboard  —  {DateTime.Today:dddd, dd MMMM yyyy}",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 78, 121),
                AutoSize = true,
                Top = 10,
                Left = 10,
            };
            pnlMain.Controls.Add(lblTitle);

            // KPI Cards row 1
            int cardY = 55, cardX = 10, cardW = 210, cardH = 110, gap = 20;

            var cards = new[]
            {
                ("💰  Cash in Hand",   $"₹ {_data.TodayCashInHand:N0}",   Color.FromArgb(31,78,121),   Color.FromArgb(22,55,95)),
                ("🔒  Locker Balance", $"₹ {_data.LockerBalance:N0}",     Color.FromArgb(0,96,100),    Color.FromArgb(0,70,74)),
                ("❌  Outstanding",    $"₹ {_data.TotalOutstanding:N0}",  Color.FromArgb(192,0,0),     Color.FromArgb(140,0,0)),
                ("✅  Total Collected",$"₹ {_data.TotalPaid:N0}",         Color.FromArgb(30,113,69),   Color.FromArgb(20,80,50)),
                ("🥇  Gold Stock",     $"{_data.TotalGoldGrams:F3} g",    Color.FromArgb(184,134,11),  Color.FromArgb(140,100,8)),
                ("🥈  Silver Stock",   $"{_data.TotalSilverGrams:F3} g",  Color.FromArgb(112,128,144), Color.FromArgb(80,95,110)),
            };

            foreach (var (title, value, bg, dark) in cards)
            {
                var card = MakeKPICard(title, value, bg, dark, cardX, cardY, cardW, cardH);
                pnlMain.Controls.Add(card);
                cardX += cardW + gap;
                if (cardX + cardW > 900) { cardX = 10; cardY += cardH + gap; }
            }

            // Customer status row
            cardY += cardH + gap + 10;
            var lblStatus = new Label
            {
                Text = "Customer Status",
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 78, 121),
                AutoSize = true,
                Left = 10,
                Top = cardY,
            };
            pnlMain.Controls.Add(lblStatus);
            cardY += 35;

            var statCards = new[]
            {
                ($"👥  Total Customers\n{_data.TotalCustomers}",  Color.FromArgb(46,117,182)),
                ($"❌  Unpaid\n{_data.UnpaidCount}",              Color.FromArgb(192,0,0)),
                ($"🔄  Partial\n{_data.PartialCount}",            Color.FromArgb(197,90,17)),
                ($"✅  Settled\n{_data.SettledCount}",            Color.FromArgb(30,113,69)),
            };

            cardX = 10;
            foreach (var (text, bg) in statCards)
            {
                var p = new Panel
                {
                    BackColor = bg,
                    Left = cardX,
                    Top = cardY,
                    Width = 220,
                    Height = 90,
                };
                var lbl = new Label
                {
                    Text = text,
                    ForeColor = Color.White,
                    Font = new Font("Arial", 13, FontStyle.Bold),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                p.Controls.Add(lbl);
                pnlMain.Controls.Add(p);
                cardX += 240;
            }

            // ══════════════════════════════════════════════════════════════
            // Shop Logo / Image - Positioned in the RIGHT SIDE area
            // ══════════════════════════════════════════════════════════════
            picLogo = new PictureBox
            {
                Width = 350,
                Height = 400,
                Top = 55,           // Align with the top of KPI cards
                Left = 920,         // Position to the right of the cards
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
            };

            // Load from embedded resource
            try
            {
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                using var stream = assembly.GetManifestResourceStream("RangaJewellery.UI.Resources.1000737576.jpg");
                if (stream != null)
                {
                    picLogo.Image = Image.FromStream(stream);
                }
            }
            catch { /* Image not found, continue without it */ }

            pnlMain.Controls.Add(picLogo);

            this.Controls.Add(pnlMain);
        }

        private Panel MakeKPICard(string title, string value, Color bg, Color dark, int x, int y, int w, int h)
        {
            var card = new Panel
            {
                BackColor = bg,
                Left = x,
                Top = y,
                Width = w,
                Height = h,
            };

            var strip = new Panel
            {
                BackColor = dark,
                Dock = DockStyle.Top,
                Height = 35,
            };
            var lblT = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(200, 230, 255),
                Font = new Font("Arial", 9, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
            };
            strip.Controls.Add(lblT);

            var lblV = new Label
            {
                Text = value,
                ForeColor = Color.White,
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = false,
                Width = w,
                Height = h - 35,
                Top = 35,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            card.Controls.AddRange(new Control[] { strip, lblV });
            return card;
        }
    }
}