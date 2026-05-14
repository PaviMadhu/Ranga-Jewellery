// RangaJewellery.UI/Forms/AllForms.cs
// All module forms for the Ranga Jewellery Management System

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RangaJewellery.BLL;
using RangaJewellery.Models;

namespace RangaJewellery.UI.Forms
{
    // ════════════════════════════════════════════════════════════════════════
    // frmCustomers — Customer Balance Management
    // ════════════════════════════════════════════════════════════════════════
    public class frmCustomers : Form
    {
        private DataGridView   dgvCustomers;
        private Button         btnAdd, btnEdit, btnDelete, btnRefresh, btnExport;
        private TextBox        txtSearch;
        private ComboBox       cmbStatusFilter;
        private Label          lblTotal, lblOutstanding;
        private Panel          pnlTop, pnlBottom;
        private readonly CustomerService _svc = new();

        public frmCustomers() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.Text = "Customer Balance"; this.BackColor = Color.FromArgb(245,246,250);

            pnlTop = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.White,
                Padding = new Padding(15,10,15,10) };

            var lblTitle = new Label { Text = "👥  Customer Balance Management",
                Font = new Font("Arial",14,FontStyle.Bold), ForeColor = Color.FromArgb(31,78,121),
                AutoSize = true, Top = 10, Left = 0 };

            txtSearch = new TextBox { PlaceholderText = "🔍  Search by name or location...",
                Font = new Font("Arial",10), Width = 300, Height = 35, Top = 50, Left = 0,
                BorderStyle = BorderStyle.FixedSingle };
            txtSearch.TextChanged += (s,e) => FilterGrid();

            cmbStatusFilter = new ComboBox { Font = new Font("Arial",10), Width = 160, Height = 35,
                Top = 50, Left = 320, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatusFilter.Items.AddRange(new object[] { "All","Unpaid","Partial","Settled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s,e) => FilterGrid();

            btnAdd     = MakeBtn("➕ Add",    480, 50, Color.FromArgb(30,113,69));
            btnEdit    = MakeBtn("✏ Edit",   570, 50, Color.FromArgb(31,78,121));
            btnDelete  = MakeBtn("🗑 Delete", 660, 50, Color.FromArgb(192,0,0));
            btnRefresh = MakeBtn("🔄",        760, 50, Color.FromArgb(100,100,100), 40);
            btnExport  = MakeBtn("📥 Export", 810, 50, Color.FromArgb(46,117,182));

            btnAdd.Click    += BtnAdd_Click;
            btnEdit.Click   += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s,e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblTitle, txtSearch, cmbStatusFilter,
                btnAdd, btnEdit, btnDelete, btnRefresh, btnExport });

            pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 40,
                BackColor = Color.FromArgb(31,78,121), Padding = new Padding(10,5,10,5) };
            lblTotal = new Label { ForeColor = Color.White, Font = new Font("Arial",10,FontStyle.Bold),
                AutoSize = true, Left = 10, Top = 10 };
            lblOutstanding = new Label { ForeColor = Color.FromArgb(255,200,100),
                Font = new Font("Arial",10,FontStyle.Bold), AutoSize = true, Left = 300, Top = 10 };
            pnlBottom.Controls.AddRange(new Control[] { lblTotal, lblOutstanding });

            dgvCustomers = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, MultiSelect = false,
                Font = new Font("Arial", 10),
            };
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31,78,121);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(222,234,245);
            dgvCustomers.DoubleClick += (s,e) => BtnEdit_Click(s,e);
            dgvCustomers.CellFormatting += DgvCustomers_CellFormatting;

            this.Controls.AddRange(new Control[] { dgvCustomers, pnlTop, pnlBottom });
        }

        private void LoadData()
        {
            try
            {
                var filter = cmbStatusFilter?.SelectedItem?.ToString();
                var data = _svc.GetOutstandingBalances(filter == "All" ? null : filter);
                dgvCustomers.DataSource = null;
                dgvCustomers.Columns.Clear();

                dgvCustomers.DataSource = data;
                SetupColumns();

                var totalOrig = data.Sum(x => x.OriginalBalance);
                var totalOut  = data.Sum(x => x.Outstanding);
                lblTotal.Text       = $"Total Customers: {data.Count}  |  Total Original: ₹{totalOrig:N0}";
                lblOutstanding.Text = $"Total Outstanding: ₹{totalOut:N0}";
            }
            catch (Exception ex) { MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void SetupColumns()
        {
            var colNames = new Dictionary<string,string>
            {
                ["SerialNo"]        = "S.No",
                ["CustomerName"]    = "Customer Name",
                ["Location"]        = "Location",
                ["OriginalBalance"] = "Original Balance (₹)",
                ["TotalPaid"]       = "Total Paid (₹)",
                ["Outstanding"]     = "Outstanding (₹)",
                ["Status"]          = "Status",
                ["LastPaymentDate"] = "Last Payment",
                ["PaymentCount"]    = "Payments",
            };
            var hidden = new[] { "CustomerID" };

            foreach (DataGridViewColumn col in dgvCustomers.Columns)
            {
                if (hidden.Contains(col.Name)) { col.Visible = false; continue; }
                if (colNames.ContainsKey(col.Name)) col.HeaderText = colNames[col.Name];
            }

            // Format numbers
            foreach (DataGridViewColumn col in dgvCustomers.Columns)
            {
                if (col.Name is "OriginalBalance" or "TotalPaid" or "Outstanding")
                {
                    if (col is DataGridViewTextBoxColumn tc)
                        tc.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (col.Name == "LastPaymentDate")
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void DgvCustomers_CellFormatting(object? s, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCustomers.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                var row = dgvCustomers.Rows[e.RowIndex];
                var status = e.Value.ToString();
                e.CellStyle.ForeColor = status switch
                {
                    "Settled" => Color.FromArgb(30, 113, 69),
                    "Partial" => Color.FromArgb(197, 90, 17),
                    _         => Color.FromArgb(192, 0, 0),
                };
                e.CellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            }
        }

        private void FilterGrid()
        {
            if (dgvCustomers.DataSource is List<OutstandingBalance> list)
            {
                var search = txtSearch.Text.ToLower();
                var status = cmbStatusFilter.SelectedItem?.ToString();
                var filtered = list.Where(x =>
                    (string.IsNullOrEmpty(search) || x.CustomerName.ToLower().Contains(search)
                        || (x.Location?.ToLower().Contains(search) ?? false)) &&
                    (status == "All" || x.Status == status)).ToList();
                dgvCustomers.DataSource = filtered;
            }
        }

        private void BtnAdd_Click(object? s, EventArgs e)
        {
            var dlg = new frmCustomerEntry(null, _svc.GetNextSerialNo());
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnEdit_Click(object? s, EventArgs e)
        {
            if (dgvCustomers.CurrentRow?.DataBoundItem is not OutstandingBalance ob) return;
            var cust = _svc.GetById(ob.CustomerID);
            if (cust == null) return;
            var dlg = new frmCustomerEntry(cust, 0);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDelete_Click(object? s, EventArgs e)
        {
            if (dgvCustomers.CurrentRow?.DataBoundItem is not OutstandingBalance ob) return;
            if (ob.TotalPaid > 0)
            {
                MessageBox.Show("Cannot delete a customer with payment history.", "Cannot Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Delete customer '{ob.CustomerName}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _svc.Delete(ob.CustomerID);
                LoadData();
            }
        }

        private Button MakeBtn(string text, int left, int top, Color bg, int width = 85)
        {
            var btn = new Button
            {
                Text = text, Left = left, Top = top, Width = width, Height = 35,
                BackColor = bg, ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmCustomerEntry — Add/Edit Customer
    // ════════════════════════════════════════════════════════════════════════
    public class frmCustomerEntry : Form
    {
        private TextBox   txtName, txtLocation, txtBalance, txtPhone, txtNotes;
        private NumericUpDown nudSerialNo;
        private DateTimePicker dtpDate;
        private Button    btnSave, btnCancel;
        private Customer? _customer;
        private readonly CustomerService _svc = new();

        public frmCustomerEntry(Customer? customer, int nextSerialNo)
        {
            _customer = customer;
            InitializeComponent(nextSerialNo);
            if (customer != null) PopulateFields(customer);
        }

        private void InitializeComponent(int nextSNo)
        {
            this.Text = _customer == null ? "Add New Customer" : "Edit Customer";
            this.Size = new Size(500, 480); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.BackColor = Color.White;

            int y = 15;
            this.Controls.Add(MakeLabel("S.No *", y));
            nudSerialNo = new NumericUpDown { Left=170, Top=y, Width=280, Height=30,
                Minimum=1, Maximum=9999, Value=nextSNo, Font=new Font("Arial",11) };
            this.Controls.Add(nudSerialNo); y+=45;

            this.Controls.Add(MakeLabel("Customer Name *", y));
            txtName = MakeTextBox(y, 280); this.Controls.Add(txtName); y+=45;

            this.Controls.Add(MakeLabel("Location", y));
            txtLocation = MakeTextBox(y, 280); this.Controls.Add(txtLocation); y+=45;

            this.Controls.Add(MakeLabel("Original Balance *", y));
            txtBalance = MakeTextBox(y, 280, "0"); this.Controls.Add(txtBalance); y+=45;

            this.Controls.Add(MakeLabel("Balance Date", y));
            dtpDate = new DateTimePicker { Left=170, Top=y, Width=280, Font=new Font("Arial",11),
                Format=DateTimePickerFormat.Short, Value=DateTime.Today };
            this.Controls.Add(dtpDate); y+=45;

            this.Controls.Add(MakeLabel("Phone", y));
            txtPhone = MakeTextBox(y, 280); this.Controls.Add(txtPhone); y+=45;

            this.Controls.Add(MakeLabel("Notes", y));
            txtNotes = new TextBox { Left=170, Top=y, Width=280, Height=60,
                Multiline=true, ScrollBars=ScrollBars.Vertical, Font=new Font("Arial",10) };
            this.Controls.Add(txtNotes); y+=75;

            btnSave = new Button { Text="💾  Save", Left=170, Top=y, Width=130, Height=38,
                BackColor=Color.FromArgb(31,78,121), ForeColor=Color.White,
                Font=new Font("Arial",10,FontStyle.Bold), FlatStyle=FlatStyle.Flat, DialogResult=DialogResult.OK };
            btnSave.FlatAppearance.BorderSize=0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button { Text="Cancel", Left=320, Top=y, Width=130, Height=38,
                BackColor=Color.FromArgb(200,200,200), ForeColor=Color.Black,
                FlatStyle=FlatStyle.Flat, DialogResult=DialogResult.Cancel };
            btnCancel.FlatAppearance.BorderSize=0;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void PopulateFields(Customer c)
        {
            nudSerialNo.Value = c.SerialNo;
            txtName.Text      = c.CustomerName;
            txtLocation.Text  = c.Location ?? "";
            txtBalance.Text   = c.OriginalBalance.ToString("F2");
            txtPhone.Text     = c.PhoneNumber ?? "";
            txtNotes.Text     = c.Notes ?? "";
            if (c.BalanceDate.HasValue) dtpDate.Value = c.BalanceDate.Value;
        }

        private void BtnSave_Click(object? s, EventArgs e)
        {
            var cust = _customer ?? new Customer();
            cust.SerialNo        = (int)nudSerialNo.Value;
            cust.CustomerName    = txtName.Text.Trim();
            cust.Location        = string.IsNullOrWhiteSpace(txtLocation.Text) ? null : txtLocation.Text.Trim();
            cust.BalanceDate     = dtpDate.Value.Date;
            cust.PhoneNumber     = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
            cust.Notes           = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

            if (!decimal.TryParse(txtBalance.Text, out decimal bal))
            {
                MessageBox.Show("Please enter a valid balance amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_customer == null) cust.OriginalBalance = bal;

            var (valid, error) = _svc.Validate(cust);
            if (!valid)
            {
                MessageBox.Show(error, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _svc.Save(cust);
            this.DialogResult = DialogResult.OK;
        }

        private Label MakeLabel(string text, int top) => new Label
        {
            Text=text, Left=15, Top=top+5, Width=150, Height=25,
            Font=new Font("Arial",10,FontStyle.Bold), ForeColor=Color.FromArgb(31,78,121)
        };

        private TextBox MakeTextBox(int top, int width, string text="") => new TextBox
        {
            Left=170, Top=top, Width=width, Height=30, Text=text, Font=new Font("Arial",11),
            BorderStyle=BorderStyle.FixedSingle
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmPaymentsLog — Auto-populated payments from ledger
    // ════════════════════════════════════════════════════════════════════════
    public class frmPaymentsLog : Form
    {
        private DataGridView dgv;
        private ComboBox     cmbCustomer;
        private Button       btnRefresh, btnExport;
        private Label        lblTotalPaid, lblCount;
        private readonly LedgerService _svc = new();
        private readonly CustomerService _custSvc = new();

        public frmPaymentsLog() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.Text = "Payments Log"; this.BackColor = Color.FromArgb(245,246,250);

            var pnlTop = new Panel { Dock=DockStyle.Top, Height=80, BackColor=Color.White, Padding=new Padding(15,10,15,10) };

            var lblTitle = new Label { Text="💳  Customer Payments Log",
                Font=new Font("Arial",14,FontStyle.Bold), ForeColor=Color.FromArgb(31,78,121),
                AutoSize=true, Top=10, Left=0 };

            var lblFilter = new Label { Text="Filter by customer:", AutoSize=true, Top=52, Left=0,
                Font=new Font("Arial",10), ForeColor=Color.FromArgb(31,78,121) };

            cmbCustomer = new ComboBox { Left=160, Top=48, Width=250, Height=35,
                DropDownStyle=ComboBoxStyle.DropDownList, Font=new Font("Arial",10) };
            cmbCustomer.Items.Add("All Customers");
            foreach (var n in _custSvc.GetAllNames()) cmbCustomer.Items.Add(n);
            cmbCustomer.SelectedIndex = 0;
            cmbCustomer.SelectedIndexChanged += (s,e) => LoadData();

            btnRefresh = MakeBtn("🔄 Refresh", 420, 48, Color.FromArgb(100,100,100));
            btnExport  = MakeBtn("📥 Export",  515, 48, Color.FromArgb(46,117,182));
            btnRefresh.Click += (s,e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblTitle, lblFilter, cmbCustomer, btnRefresh, btnExport });

            var pnlBot = new Panel { Dock=DockStyle.Bottom, Height=40,
                BackColor=Color.FromArgb(31,78,121), Padding=new Padding(10,5,10,5) };
            lblCount = new Label { ForeColor=Color.White, Font=new Font("Arial",10,FontStyle.Bold),
                AutoSize=true, Left=10, Top=10 };
            lblTotalPaid = new Label { ForeColor=Color.FromArgb(150,255,150),
                Font=new Font("Arial",10,FontStyle.Bold), AutoSize=true, Left=250, Top=10 };
            pnlBot.Controls.AddRange(new Control[] { lblCount, lblTotalPaid });

            var infoBar = new Panel { Dock=DockStyle.Top, Height=35,
                BackColor=Color.FromArgb(91,44,141), Padding=new Padding(10,5,10,5) };
            var lblInfo = new Label
            {
                Text="ℹ  This log is auto-populated from ledger entries where Category = 'Balance'. To record a payment, go to Cash Ledger → set Category = Balance → fill Customer Name.",
                ForeColor=Color.White, Font=new Font("Arial",9), Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleLeft
            };
            infoBar.Controls.Add(lblInfo);

            dgv = MakeGrid();

            this.Controls.AddRange(new Control[] { dgv, infoBar, pnlTop, pnlBot });
        }

        private void LoadData()
        {
            try
            {
                var custFilter = cmbCustomer.SelectedIndex > 0 ? cmbCustomer.SelectedItem?.ToString() : null;
                var data = _svc.GetPaymentsLog(custFilter);
                dgv.DataSource = null; dgv.Columns.Clear();
                dgv.DataSource = data;

                SetupColumns();
                lblCount.Text     = $"Transactions: {data.Count}";
                lblTotalPaid.Text = $"Total Paid: ₹{data.Sum(x => x.AmountPaid):N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupColumns()
        {
            var map = new Dictionary<string,string>
            {
                ["TransactionID"]  = "ID",
                ["PaymentDate"]    = "Date",
                ["CustomerName"]   = "Customer",
                ["Location"]       = "Location",
                ["OriginalBalance"]= "Original (₹)",
                ["AmountPaid"]     = "Paid (₹)",
                ["MonthSource"]    = "Month",
                ["Particulars"]    = "Particulars",
                ["OutstandingAfter"]= "Outstanding After (₹)",
            };
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (map.ContainsKey(col.Name)) col.HeaderText = map[col.Name];
                if (col.Name is "OriginalBalance" or "AmountPaid" or "OutstandingAfter")
                {
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (col.Name == "PaymentDate") col.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private DataGridView MakeGrid()
        {
            var g = new DataGridView
            {
                Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor=Color.White, BorderStyle=BorderStyle.None,
                RowHeadersVisible=false, Font=new Font("Arial",10),
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31,78,121);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial",10,FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(222,234,245);
            return g;
        }

        private Button MakeBtn(string text, int left, int top, Color bg)
        {
            var b = new Button { Text=text, Left=left, Top=top, Width=90, Height=35,
                BackColor=bg, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand,
                Font=new Font("Arial",9,FontStyle.Bold) };
            b.FlatAppearance.BorderSize=0; return b;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmInterest — Interest Calculator
    // ════════════════════════════════════════════════════════════════════════
    public class frmInterest : Form
    {
        private DataGridView   dgvPledges;
        private Button         btnNew, btnRefresh;
        private ComboBox       cmbStatus;
        private Label          lblCount;
        private readonly InterestService _svc = new();

        public frmInterest() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.Text = "Interest Calculator"; this.BackColor = Color.FromArgb(245,246,250);

            var pnlTop = new Panel { Dock=DockStyle.Top, Height=80, BackColor=Color.White, Padding=new Padding(15,10,15,10) };
            var lblT = new Label { Text="🏦  Interest / Pledge Calculator",
                Font=new Font("Arial",14,FontStyle.Bold), ForeColor=Color.FromArgb(31,78,121),
                AutoSize=true, Top=10, Left=0 };

            cmbStatus = new ComboBox { Left=0, Top=48, Width=150, DropDownStyle=ComboBoxStyle.DropDownList,
                Font=new Font("Arial",10) };
            cmbStatus.Items.AddRange(new object[]{"All","Active","Released","Defaulted"});
            cmbStatus.SelectedIndex=0;
            cmbStatus.SelectedIndexChanged += (s,e) => LoadData();

            btnNew     = MakeBtn("➕ New Pledge", 160, 48, Color.FromArgb(30,113,69), 130);
            btnRefresh = MakeBtn("🔄 Refresh",   300, 48, Color.FromArgb(100,100,100), 100);
            btnNew.Click     += (s,e) => { var dlg = new frmInterestEntry(null, _svc); if(dlg.ShowDialog()==DialogResult.OK) LoadData(); };
            btnRefresh.Click += (s,e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblT, cmbStatus, btnNew, btnRefresh });

            var pnlBot = new Panel { Dock=DockStyle.Bottom, Height=40,
                BackColor=Color.FromArgb(31,78,121), Padding=new Padding(10,5,10,5) };
            lblCount = new Label { ForeColor=Color.White, Font=new Font("Arial",10,FontStyle.Bold),
                AutoSize=true, Left=10, Top=10 };
            pnlBot.Controls.Add(lblCount);

            dgvPledges = new DataGridView
            {
                Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor=Color.White, BorderStyle=BorderStyle.None,
                RowHeadersVisible=false, Font=new Font("Arial",10),
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
            };
            dgvPledges.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31,78,121);
            dgvPledges.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPledges.ColumnHeadersDefaultCellStyle.Font = new Font("Arial",10,FontStyle.Bold);
            dgvPledges.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(222,234,245);
            dgvPledges.DoubleClick += (s,e) => EditSelected();

            this.Controls.AddRange(new Control[] { dgvPledges, pnlTop, pnlBot });
        }

        private void LoadData()
        {
            var status = cmbStatus.SelectedItem?.ToString();
            var data = _svc.GetAll(status == "All" ? null : status);
            dgvPledges.DataSource = null; dgvPledges.Columns.Clear();
            dgvPledges.DataSource = data;

            // Format columns
            var map = new Dictionary<string,string>
            {
                ["PledgeID"]="ID",["CustomerName"]="Customer",["Location"]="Location",
                ["MetalType"]="Metal",["Principal"]="Principal (₹)",["PledgeDate"]="Pledge Date",
                ["ReleaseDate"]="Release Date",["DaysElapsed"]="Days",["MonthsElapsed"]="Months",
                ["InterestRate"]="Rate %",["InterestAmt"]="Interest (₹)",["TotalDue"]="Total Due (₹)",
                ["Status"]="Status",["Notes"]="Notes",
            };
            foreach (DataGridViewColumn col in dgvPledges.Columns)
            {
                if (map.ContainsKey(col.Name)) col.HeaderText = map[col.Name];
                if (col.Name is "Principal" or "InterestAmt" or "TotalDue")
                { col.DefaultCellStyle.Format="N0"; col.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight; }
                if (col.Name is "PledgeDate" or "ReleaseDate") col.DefaultCellStyle.Format="dd/MM/yyyy";
                if (col.Name == "CreatedOn") col.Visible=false;
            }
            lblCount.Text = $"Pledges: {data.Count}  |  Active: {data.Count(x=>x.Status=="Active")}";
        }

        private void EditSelected()
        {
            if (dgvPledges.CurrentRow?.DataBoundItem is InterestPledge p)
            {
                var dlg = new frmInterestEntry(p, _svc);
                if (dlg.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private Button MakeBtn(string text, int left, int top, Color bg, int width=90)
        {
            var b = new Button { Text=text, Left=left, Top=top, Width=width, Height=35,
                BackColor=bg, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand,
                Font=new Font("Arial",9,FontStyle.Bold) };
            b.FlatAppearance.BorderSize=0; return b;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmInterestEntry — New/Edit Pledge with Live Calculation
    // ════════════════════════════════════════════════════════════════════════
    public class frmInterestEntry : Form
    {
        private ComboBox        cmbMetal, cmbCustomer;
        private TextBox         txtLocation, txtPrincipal, txtNotes;
        private DateTimePicker  dtpPledge, dtpRelease;
        private Label           lblDays, lblMonths, lblRate, lblInterest, lblTotal;
        private Button          btnSave, btnCancel, btnCalculate;
        private InterestPledge? _pledge;
        private readonly InterestService  _svc     = new();
        private readonly CustomerService  _custSvc = new();

        public frmInterestEntry(InterestPledge? pledge, InterestService svc)
        {
            _pledge = pledge;
            InitializeComponent();
            if (pledge != null) PopulateFields(pledge);
            else RecalcInterest();
        }

        private void InitializeComponent()
        {
            this.Text = _pledge == null ? "New Pledge" : "Edit Pledge";
            this.Size = new Size(560, 650); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.BackColor = Color.White;

            int y = 15;
            AddRow("Metal Type *", ref y);
            cmbMetal = new ComboBox { Left = 180, Top = y - 35, Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 11) };
            cmbMetal.Items.AddRange(new object[] { "Gold", "Silver" }); cmbMetal.SelectedIndex = 0;
            cmbMetal.SelectedIndexChanged += (s, e) => RecalcInterest();
            this.Controls.Add(cmbMetal);

            AddRow("Customer Name *", ref y);
            cmbCustomer = new ComboBox { Left = 180, Top = y - 35, Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 11) };
            cmbCustomer.Items.Add("(Standalone - not linked)");
            foreach (var n in _custSvc.GetAllNames()) cmbCustomer.Items.Add(n);
            cmbCustomer.SelectedIndex = 0;
            cmbCustomer.SelectedIndexChanged += CmbCustomer_Changed;
            this.Controls.Add(cmbCustomer);

            AddRow("Location", ref y);
            txtLocation = AddTextBox(y - 35, 340); this.Controls.Add(txtLocation);

            AddRow("Principal (₹) *", ref y);
            txtPrincipal = AddTextBox(y - 35, 340, "0"); this.Controls.Add(txtPrincipal);
            txtPrincipal.TextChanged += (s, e) => RecalcInterest();

            AddRow("Pledge Date *", ref y);
            dtpPledge = new DateTimePicker
            {
                Left = 180,
                Top = y - 35,
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = new Font("Arial", 11)
            };
            dtpPledge.ValueChanged += (s, e) => RecalcInterest();
            this.Controls.Add(dtpPledge);

            AddRow("Release Date", ref y);
            dtpRelease = new DateTimePicker
            {
                Left = 180,
                Top = y - 35,
                Width = 340,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = new Font("Arial", 11)
            };
            dtpRelease.ValueChanged += (s, e) => RecalcInterest();
            this.Controls.Add(dtpRelease);

            // Results panel - increased height to 140
            var pnlResult = new Panel
            {
                Left = 15,
                Top = y,
                Width = 510,
                Height = 140,
                BackColor = Color.FromArgb(31, 78, 121),
                Padding = new Padding(15, 10, 15, 10)
            };
            lblDays = MakeResultLabel("Days: —", 0);
            lblMonths = MakeResultLabel("Months: —", 1);
            lblRate = MakeResultLabel("Rate: —", 2);
            lblInterest = MakeResultLabel("Interest: —", 3);
            lblTotal = MakeResultLabel("Total Due: —", 4, true);
            pnlResult.Controls.AddRange(new Control[] { lblDays, lblMonths, lblRate, lblInterest, lblTotal });
            this.Controls.Add(pnlResult);
            y += 155; // Panel height (140) + spacing (15)

            AddRow("Notes", ref y);
            txtNotes = new TextBox
            {
                Left = 180,
                Top = y - 35,
                Width = 340,
                Height = 50,
                Multiline = true,
                Font = new Font("Arial", 10)
            };
            this.Controls.Add(txtNotes);
            y += 15; // Extra spacing after multiline textbox

            btnSave = new Button
            {
                Text = "💾  Save",
                Left = 180,
                Top = y,
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(31, 78, 121),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0; btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Left = 370,
                Top = y,
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.AcceptButton = btnSave; this.CancelButton = btnCancel;
        }
        private void CmbCustomer_Changed(object? s, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex <= 0) return;
            var cust = _custSvc.GetByName(cmbCustomer.SelectedItem?.ToString()!);
            if (cust != null) txtLocation.Text = cust.Location ?? "";
        }

        private void RecalcInterest()
        {
            if (!decimal.TryParse(txtPrincipal?.Text, out decimal principal)) return;
            var metal = cmbMetal?.SelectedItem?.ToString() ?? "Gold";
            var pledge  = dtpPledge?.Value.Date ?? DateTime.Today;
            var release = dtpRelease?.Value.Date ?? DateTime.Today;

            var result = _svc.Calculate(principal, metal, pledge, release);
            lblDays.Text    = $"Days Elapsed: {result.DaysElapsed}";
            lblMonths.Text  = $"Months Charged: {result.MonthsElapsed}";
            lblRate.Text    = $"Rate: {result.InterestRate}% / month";
            lblInterest.Text= $"Interest: ₹ {result.InterestAmt:N2}";
            lblTotal.Text   = $"TOTAL DUE: ₹ {result.TotalDue:N2}";
        }

        private void PopulateFields(InterestPledge p)
        {
            cmbMetal.SelectedItem       = p.MetalType;
            var custIdx = cmbCustomer.Items.IndexOf(p.CustomerName);
            cmbCustomer.SelectedIndex   = custIdx > 0 ? custIdx : 0;
            txtLocation.Text            = p.Location ?? "";
            txtPrincipal.Text           = p.Principal.ToString("F2");
            dtpPledge.Value             = p.PledgeDate;
            dtpRelease.Value            = p.ReleaseDate ?? DateTime.Today;            
            txtNotes.Text               = p.Notes ?? "";
            RecalcInterest();
        }

        private void BtnSave_Click(object? s, EventArgs e)
        {
            if (!decimal.TryParse(txtPrincipal.Text, out decimal principal) || principal <= 0)
            {
                MessageBox.Show("Please enter a valid principal amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var pledge = _pledge ?? new InterestPledge();
            pledge.MetalType    = cmbMetal.SelectedItem?.ToString()!;
            pledge.CustomerName = cmbCustomer.SelectedIndex > 0 ? cmbCustomer.SelectedItem?.ToString()! : "Standalone";
            pledge.Location     = txtLocation.Text.Trim();
            pledge.Principal    = principal;
            pledge.PledgeDate   = dtpPledge.Value.Date;
            pledge.ReleaseDate  = dtpRelease.Value.Date;
            pledge.Status       = string.IsNullOrWhiteSpace(pledge.Status) ? "Active" : pledge.Status;
            pledge.Notes        = txtNotes.Text.Trim();

            var cust = _custSvc.GetByName(pledge.CustomerName);
            if (cust != null) pledge.CustomerID = cust.CustomerID;

            _svc.SavePledge(pledge);
            this.DialogResult = DialogResult.OK;
        }

        private void AddRow(string label, ref int y)
        {
            this.Controls.Add(new Label { Text=label, Left=15, Top=y+5, Width=160, Height=25,
                Font=new Font("Arial",10,FontStyle.Bold), ForeColor=Color.FromArgb(31,78,121) });
            y += 45;
        }

        private TextBox AddTextBox(int top, int width, string text="") =>
            new TextBox { Left=180, Top=top, Width=width, Height=30, Text=text, Font=new Font("Arial",11), BorderStyle=BorderStyle.FixedSingle };
        private Label MakeResultLabel(string text, int index, bool big = false) => new Label
        {
            Text = text,
            ForeColor = big ? Color.FromArgb(255, 220, 100) : Color.FromArgb(200, 230, 255),
            Font = new Font("Arial", big ? 14 : 10, big ? FontStyle.Bold : FontStyle.Regular),
            AutoSize = false,
            Width = 480,
            Height = big ? 25 : 20,
            Top = index switch
            {
                0 => 8,     // Days
                1 => 30,    // Months
                2 => 52,    // Rate
                3 => 78,    // Interest
                _ => 105    // Total Due
            },
            Left = 5,
            TextAlign = ContentAlignment.MiddleLeft,
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmLedger — Cash Ledger
    // ════════════════════════════════════════════════════════════════════════
    public class frmLedger : Form
    {
        private DataGridView dgvTxns, dgvDaily;
        private ComboBox cmbMonth, cmbYear, cmbView, cmbLocation;
        private Button btnAdd, btnDelete, btnRefresh;
        private Label lblTotalIn, lblTotalOut, lblLocker, lblCash;
        private TabControl tabControl;
        private List<LedgerTransaction>? _allTxns; // Store all transactions for filtering
        private readonly LedgerService _svc = new();
        private readonly CustomerService _custSvc = new();

        public frmLedger() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.Text = "Cash Ledger"; this.BackColor = Color.FromArgb(245, 246, 250);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White, Padding = new Padding(15, 10, 15, 10) };
            var lblT = new Label
            {
                Text = "📒  Cash Ledger",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 78, 121),
                AutoSize = true,
                Top = 10,
                Left = 0
            };

            cmbMonth = new ComboBox { Left = 0, Top = 48, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 10) };
            for (int m = 1; m <= 12; m++) cmbMonth.Items.Add(new DateTime(2000, m, 1).ToString("MMMM"));
            cmbMonth.SelectedIndex = DateTime.Today.Month - 1;

            cmbYear = new ComboBox { Left = 105, Top = 48, Width = 70, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 10) };
            for (int y = 2024; y <= 2030; y++) cmbYear.Items.Add(y);
            cmbYear.SelectedItem = DateTime.Today.Year;

            // Location filter
            var lblLocation = new Label
            {
                Text = "Location:",
                Left = 185,
                Top = 52,
                AutoSize = true,
                Font = new Font("Arial", 9),
                ForeColor = Color.FromArgb(31, 78, 121)
            };
            cmbLocation = new ComboBox { Left = 245, Top = 48, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 10) };
            cmbLocation.Items.Add("All Locations");
            LoadLocations();
            cmbLocation.SelectedIndex = 0;

            cmbMonth.SelectedIndexChanged += (s, e) => LoadData();
            cmbYear.SelectedIndexChanged += (s, e) => LoadData();
            cmbLocation.SelectedIndexChanged += (s, e) => ApplyLocationFilter();

            btnAdd = MakeBtn("➕ Add Transaction", 395, 48, Color.FromArgb(30, 113, 69), 145);
            btnDelete = MakeBtn("🗑 Delete", 545, 48, Color.FromArgb(192, 0, 0), 85);
            btnRefresh = MakeBtn("🔄", 635, 48, Color.FromArgb(100, 100, 100), 40);
            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblT, cmbMonth, cmbYear, lblLocation, cmbLocation, btnAdd, btnDelete, btnRefresh });

            var pnlBot = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(31, 78, 121),
                Padding = new Padding(10, 5, 10, 5)
            };
            lblTotalIn = new Label { ForeColor = Color.FromArgb(150, 255, 150), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Left = 10, Top = 10 };
            lblTotalOut = new Label { ForeColor = Color.FromArgb(255, 150, 150), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Left = 220, Top = 10 };
            lblLocker = new Label { ForeColor = Color.FromArgb(150, 220, 255), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Left = 430, Top = 10 };
            lblCash = new Label { ForeColor = Color.FromArgb(255, 220, 100), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Left = 640, Top = 10 };
            pnlBot.Controls.AddRange(new Control[] { lblTotalIn, lblTotalOut, lblLocker, lblCash });

            tabControl = new TabControl { Dock = DockStyle.Fill, Font = new Font("Arial", 10) };

            var tabTxns = new TabPage("📋  Transactions");
            dgvTxns = MakeGrid();
            tabTxns.Controls.Add(dgvTxns);

            var tabDaily = new TabPage("📅  Daily Summary");
            dgvDaily = MakeGrid();
            tabDaily.Controls.Add(dgvDaily);

            tabControl.TabPages.AddRange(new[] { tabTxns, tabDaily });
            tabControl.SelectedIndexChanged += (s, e) => LoadData();
            this.Load += (s, e) => LoadData();

            this.Controls.AddRange(new Control[] { tabControl, pnlTop, pnlBot });
        }

        private void LoadLocations()
        {
            // Get unique locations from customers
            var locations = _custSvc.GetOutstandingBalances()
                .Where(c => !string.IsNullOrEmpty(c.Location))
                .Select(c => c.Location!)
                .Distinct()
                .OrderBy(l => l)
                .ToList();

            foreach (var loc in locations)
                cmbLocation.Items.Add(loc);
        }

        private void LoadData()
        {
            int month = cmbMonth.SelectedIndex + 1;
            int year = cmbYear.SelectedItem != null ? (int)cmbYear.SelectedItem : DateTime.Today.Year;

            if (tabControl.SelectedIndex == 0)
            {
                _allTxns = _svc.GetByMonthYear(month, year);
                ApplyLocationFilter();
            }
            else
            {
                var daily = _svc.GetDailySummary(month, year);
                dgvDaily.DataSource = null; dgvDaily.Columns.Clear();
                dgvDaily.DataSource = daily;
                SetupDailyColumns();
            }
        }

        private void ApplyLocationFilter()
        {
            if (_allTxns == null) return;

            var selectedLocation = cmbLocation.SelectedItem?.ToString();
            List<LedgerTransaction> filtered;

            if (selectedLocation == "All Locations" || string.IsNullOrEmpty(selectedLocation))
            {
                filtered = _allTxns;
            }
            else
            {
                // Build set of customer names that belong to the selected location
                var customersInLocation = _custSvc.GetOutstandingBalances()
                    .Where(c => string.Equals(c.Location, selectedLocation, StringComparison.OrdinalIgnoreCase))
                    .Select(c => c.CustomerName)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                // Only include transactions that have a customer name AND that customer is in the selected location.
                // Transactions without a customer (no location association) are excluded.
                filtered = _allTxns.Where(t =>
                    !string.IsNullOrWhiteSpace(t.CustomerName) &&
                    customersInLocation.Contains(t.CustomerName)
                ).ToList();
            }

            dgvTxns.DataSource = null; dgvTxns.Columns.Clear();
            dgvTxns.DataSource = filtered;
            SetupTxnColumns();

            // Update summary labels with filtered data
            lblTotalIn.Text = $"Total IN: ₹{filtered.Sum(x => x.IN_Amount):N0}";
            lblTotalOut.Text = $"Total OUT: ₹{filtered.Sum(x => x.OUT_Amount):N0}";
            lblLocker.Text = $"To Locker: ₹{filtered.Sum(x => x.ToLocker):N0}";
            var lastBal = filtered.LastOrDefault(x => x.RemainingBal.HasValue)?.RemainingBal ?? 0;
            lblCash.Text = $"Cash in Hand: ₹{lastBal:N0}";
        }

        private void SetupTxnColumns()
        {
            var hide = new[] { "TransactionID", "Month", "Year", "CustomerID", "EnteredBy", "CreatedOn" };
            var map = new Dictionary<string, string>
            {
                ["TransDate"] = "Date",
                ["Particulars"] = "Particulars",
                ["Category"] = "Category",
                ["Mode"] = "Mode",
                ["IN_Amount"] = "IN ₹",
                ["OUT_Amount"] = "OUT ₹",
                ["ToLocker"] = "To Locker",
                ["RemainingBal"] = "Remaining Balance",
                ["Notes"] = "Notes",
                ["CustomerName"] = "Customer",
            };
            foreach (DataGridViewColumn col in dgvTxns.Columns)
            {
                if (hide.Contains(col.Name)) { col.Visible = false; continue; }
                if (map.ContainsKey(col.Name)) col.HeaderText = map[col.Name];
                if (col.Name is "IN_Amount" or "OUT_Amount" or "ToLocker" or "RemainingBal")
                { col.DefaultCellStyle.Format = "N0"; col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
                if (col.Name == "TransDate") col.DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            // Colour IN green, OUT red
            dgvTxns.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var colName = dgvTxns.Columns[e.ColumnIndex].Name;
                if (colName == "IN_Amount" && e.Value is decimal iv && iv > 0) e.CellStyle.ForeColor = Color.FromArgb(30, 113, 69);
                if (colName == "OUT_Amount" && e.Value is decimal ov && ov > 0) e.CellStyle.ForeColor = Color.FromArgb(192, 0, 0);
                if (colName == "ToLocker" && e.Value is decimal lv && lv > 0) e.CellStyle.ForeColor = Color.FromArgb(0, 96, 100);
            };
        }

        private void SetupDailyColumns()
        {
            var map = new Dictionary<string, string>
            {
                ["TransDate"] = "Date",
                ["TotalIN"] = "Total IN (₹)",
                ["TotalOUT"] = "Total OUT (₹)",
                ["TotalLocker"] = "To Locker (₹)",
                ["NetCash"] = "Net Cash (₹)",
                ["TxnCount"] = "Transactions",
            };
            var hide = new[] { "Month", "Year" };
            foreach (DataGridViewColumn col in dgvDaily.Columns)
            {
                if (hide.Contains(col.Name)) { col.Visible = false; continue; }
                if (map.ContainsKey(col.Name)) col.HeaderText = map[col.Name];
                if (col.Name is "TotalIN" or "TotalOUT" or "TotalLocker" or "NetCash")
                { col.DefaultCellStyle.Format = "N0"; col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; }
                if (col.Name == "TransDate") col.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void BtnAdd_Click(object? s, EventArgs e)
        {
            int month = cmbMonth.SelectedIndex + 1;
            int year = cmbYear.SelectedItem != null ? (int)cmbYear.SelectedItem : DateTime.Today.Year;
            var dlg = new frmLedgerEntry(null, _svc, _custSvc, month, year);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDelete_Click(object? s, EventArgs e)
        {
            if (dgvTxns.CurrentRow?.DataBoundItem is not LedgerTransaction t) return;
            if (MessageBox.Show($"Delete transaction '{t.Particulars}'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _svc.DeleteTransaction(t.TransactionID);
                LoadData();
            }
        }

        private DataGridView MakeGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Arial", 10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(222, 234, 245);
            return g;
        }

        private Button MakeBtn(string text, int left, int top, Color bg, int width = 90)
        {
            var b = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = width,
                Height = 35,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmLedgerEntry — Add Transaction to Ledger
    // ════════════════════════════════════════════════════════════════════════

    public class frmLedgerEntry : Form
    {
        private DateTimePicker dtpDate;
        private TextBox txtParticulars, txtNotes, txtIN, txtOUT, txtLocker;
        private ComboBox cmbCategory, cmbMode, cmbCustomer;
        private Label lblCustomer, lblLocation, lblLocationValue, lblRemainingBal;
        private Button btnSave, btnCancel;
        private LedgerTransaction? _txn;
        private readonly LedgerService _svc;
        private readonly CustomerService _custSvc;
        private readonly int _month, _year;

        public frmLedgerEntry(LedgerTransaction? txn, LedgerService svc, CustomerService custSvc, int month, int year)
        {
            _txn = txn; _svc = svc; _custSvc = custSvc; _month = month; _year = year;
            InitializeComponent();
            if (txn != null) PopulateFields(txn);
        }

        private void InitializeComponent()
        {
            this.Text = _txn == null ? "Add Transaction" : "Edit Transaction";
            this.Size = new Size(540, 650); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.BackColor = Color.White;

            int y = 15;
            Add("Date *", ref y);
            dtpDate = new DateTimePicker
            {
                Left = 180,
                Top = y - 40,
                Width = 330,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = new Font("Arial", 11)
            };
            this.Controls.Add(dtpDate);

            Add("Particulars *", ref y);
            txtParticulars = Txt(y - 40, 330); this.Controls.Add(txtParticulars);

            Add("Category *", ref y);
            cmbCategory = new ComboBox
            {
                Left = 180,
                Top = y - 40,
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 11)
            };
            cmbCategory.Items.AddRange(new object[] { "Balance", "Sales", "Expense", "Purchase", "Locker", "Other" });
            cmbCategory.SelectedItem = "Other";
            cmbCategory.SelectedIndexChanged += CmbCategory_Changed;
            this.Controls.Add(cmbCategory);

            Add("Mode", ref y);
            cmbMode = new ComboBox
            {
                Left = 180,
                Top = y - 40,
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 11)
            };
            cmbMode.Items.AddRange(new object[] { "", "Cash", "UPI", "Bank Transfer", "Cheque", "Other" });
            cmbMode.SelectedIndex = 0;
            this.Controls.Add(cmbMode);

            lblCustomer = new Label
            {
                Text = "Customer Name *",
                Left = 15,
                Top = y + 5,
                Width = 160,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(91, 44, 141),
                Visible = false
            };
            cmbCustomer = new ComboBox
            {
                Left = 180,
                Top = y,
                Width = 330,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 11),
                Visible = false
            };
            cmbCustomer.Items.Add("");
            foreach (var n in _custSvc.GetAllNames()) cmbCustomer.Items.Add(n);
            cmbCustomer.SelectedIndex = 0;
            cmbCustomer.SelectedIndexChanged += CmbCustomer_Changed;
            this.Controls.AddRange(new Control[] { lblCustomer, cmbCustomer });
            y += 45;

            // Location label (auto-populated based on customer selection)
            lblLocation = new Label
            {
                Text = "Location",
                Left = 15,
                Top = y + 5,
                Width = 160,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(91, 44, 141),
                Visible = false
            };
            lblLocationValue = new Label
            {
                Left = 180,
                Top = y + 3,
                Width = 330,
                Height = 28,
                Font = new Font("Arial", 11),
                ForeColor = Color.FromArgb(30, 113, 69),
                BackColor = Color.FromArgb(240, 255, 240),
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5, 3, 0, 0)
            };
            this.Controls.AddRange(new Control[] { lblLocation, lblLocationValue });
            y += 45;

            Add("IN ₹ (Incoming)", ref y);
            txtIN = Txt(y - 40, 330, "0"); this.Controls.Add(txtIN);

            Add("OUT ₹ (Outgoing)", ref y);
            txtOUT = Txt(y - 40, 330, "0"); this.Controls.Add(txtOUT);

            Add("To Locker/Vault", ref y);
            txtLocker = Txt(y - 40, 330, "0"); this.Controls.Add(txtLocker);

            Add("Notes", ref y);
            txtNotes = new TextBox
            {
                Left = 180,
                Top = y - 40,
                Width = 330,
                Height = 50,
                Multiline = true,
                Font = new Font("Arial", 10)
            };
            this.Controls.Add(txtNotes); y += 25;

            lblRemainingBal = new Label
            {
                Left = 15,
                Top = y,
                Width = 490,
                Height = 35,
                BackColor = Color.FromArgb(31, 78, 121),
                ForeColor = Color.White,
                Font = new Font("Arial", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblRemainingBal);
            UpdateRemainingPreview();
            y += 45;

            txtIN.TextChanged += (s, e) => UpdateRemainingPreview();
            txtOUT.TextChanged += (s, e) => UpdateRemainingPreview();
            txtLocker.TextChanged += (s, e) => UpdateRemainingPreview();

            btnSave = new Button
            {
                Text = "💾  Save",
                Left = 180,
                Top = y,
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(31, 78, 121),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0; btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Left = 360,
                Top = y,
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.AcceptButton = btnSave; this.CancelButton = btnCancel;
        }

        private void UpdateRemainingPreview()
        {
            decimal.TryParse(txtIN.Text, out decimal inn);
            decimal.TryParse(txtOUT.Text, out decimal outt);
            decimal.TryParse(txtLocker.Text, out decimal lok);
            try
            {
                var lastBal = _svc.GetLastBalance(dtpDate.Value.Date, _month, _year);
                var remaining = lastBal + inn - outt - lok;
                lblRemainingBal.Text = $"Remaining Balance Preview: ₹ {remaining:N2}";
            }
            catch { lblRemainingBal.Text = "Remaining Balance Preview: —"; }
        }

        private void CmbCategory_Changed(object? s, EventArgs e)
        {
            bool isBalance = cmbCategory.SelectedItem?.ToString() == "Balance";
            lblCustomer.Visible = isBalance;
            cmbCustomer.Visible = isBalance;
            lblLocation.Visible = isBalance;
            lblLocationValue.Visible = isBalance;
            if (isBalance && string.IsNullOrEmpty(txtParticulars.Text))
                txtParticulars.Text = "Balance - ";
            if (!isBalance)
                lblLocationValue.Text = "";
        }

        private void CmbCustomer_Changed(object? s, EventArgs e)
        {
            if (cmbCustomer.SelectedIndex <= 0)
            {
                lblLocationValue.Text = "";
                return;
            }
            var cust = _custSvc.GetByName(cmbCustomer.SelectedItem?.ToString()!);
            if (cust != null)
            {
                lblLocationValue.Text = cust.Location ?? "(No location)";
                lblLocationValue.ForeColor = cust.Location != null
                    ? Color.FromArgb(30, 113, 69)
                    : Color.Gray;
            }
            else
            {
                lblLocationValue.Text = "";
            }
        }

        private void PopulateFields(LedgerTransaction t)
        {
            dtpDate.Value = t.TransDate;
            txtParticulars.Text = t.Particulars;
            cmbCategory.SelectedItem = t.Category;
            cmbMode.SelectedItem = t.Mode ?? "";
            txtIN.Text = t.IN_Amount.ToString("F2");
            txtOUT.Text = t.OUT_Amount.ToString("F2");
            txtLocker.Text = t.ToLocker.ToString("F2");
            txtNotes.Text = t.Notes ?? "";
            if (!string.IsNullOrEmpty(t.CustomerName))
            {
                var idx = cmbCustomer.Items.IndexOf(t.CustomerName);
                if (idx >= 0) cmbCustomer.SelectedIndex = idx;
            }
        }

        private void BtnSave_Click(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtParticulars.Text))
            {
                MessageBox.Show("Particulars is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal.TryParse(txtIN.Text, out decimal inn);
            decimal.TryParse(txtOUT.Text, out decimal outt);
            decimal.TryParse(txtLocker.Text, out decimal lok);

            var txn = _txn ?? new LedgerTransaction();
            txn.TransDate = dtpDate.Value.Date;
            txn.Particulars = txtParticulars.Text.Trim();
            txn.Category = cmbCategory.SelectedItem?.ToString() ?? "Other";
            txn.Mode = cmbMode.SelectedItem?.ToString();
            txn.IN_Amount = inn;
            txn.OUT_Amount = outt;
            txn.ToLocker = lok;
            txn.Notes = txtNotes.Text.Trim();
            txn.CustomerName = cmbCategory.SelectedItem?.ToString() == "Balance"
                ? cmbCustomer.SelectedItem?.ToString() : null;

            var (valid, error) = _svc.ValidateTransaction(txn);
            if (!valid) { MessageBox.Show(error, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            _svc.SaveTransaction(txn);
            this.DialogResult = DialogResult.OK;
        }

        private void Add(string label, ref int y)
        {
            this.Controls.Add(new Label
            {
                Text = label,
                Left = 15,
                Top = y + 5,
                Width = 160,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 78, 121)
            });
            y += 45;
        }

        private TextBox Txt(int top, int width, string text = "") =>
            new TextBox
            {
                Left = 180,
                Top = top,
                Width = width,
                Height = 30,
                Text = text,
                Font = new Font("Arial", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmLocker — Locker Register
    // ════════════════════════════════════════════════════════════════════════
    public class frmLocker : Form
    {
        private DataGridView dgv;
        private Button       btnDeposit, btnWithdraw, btnRefresh;
        private Label        lblBalance, lblTotalDep, lblTotalWith;
        private DateTimePicker dtpFrom, dtpTo;
        private readonly LockerService _svc = new();

        public frmLocker() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.Text = "Locker Register"; this.BackColor = Color.FromArgb(245,246,250);

            var pnlTop = new Panel { Dock=DockStyle.Top, Height=80, BackColor=Color.White, Padding=new Padding(15,10,15,10) };
            var lblT = new Label { Text="🔒  Locker / Vault Register",
                Font=new Font("Arial",14,FontStyle.Bold), ForeColor=Color.FromArgb(0,96,100), AutoSize=true, Top=10, Left=0 };

            dtpFrom = new DateTimePicker { Left=0, Top=48, Width=130, Format=DateTimePickerFormat.Short,
                Value=new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
            dtpTo   = new DateTimePicker { Left=140, Top=48, Width=130, Format=DateTimePickerFormat.Short, Value=DateTime.Today };
            dtpFrom.ValueChanged += (s,e) => LoadData();
            dtpTo.ValueChanged   += (s,e) => LoadData();

            btnDeposit  = MakeBtn("⬇ Deposit",  280, 48, Color.FromArgb(30,113,69), 110);
            btnWithdraw = MakeBtn("⬆ Withdraw",  400, 48, Color.FromArgb(192,0,0),   110);
            btnRefresh  = MakeBtn("🔄",           520, 48, Color.FromArgb(100,100,100), 40);
            btnDeposit.Click  += (s,e) => AddTransaction("Deposit");
            btnWithdraw.Click += (s,e) => AddTransaction("Withdraw");
            btnRefresh.Click  += (s,e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblT, dtpFrom, dtpTo, btnDeposit, btnWithdraw, btnRefresh });

            var pnlSummary = new Panel { Dock=DockStyle.Top, Height=55, BackColor=Color.FromArgb(0,96,100) };
            lblBalance  = new Label { ForeColor=Color.FromArgb(255,220,100), Font=new Font("Arial",13,FontStyle.Bold),
                AutoSize=true, Left=20, Top=15 };
            lblTotalDep = new Label { ForeColor=Color.FromArgb(150,255,150), Font=new Font("Arial",10,FontStyle.Bold),
                AutoSize=true, Left=350, Top=18 };
            lblTotalWith= new Label { ForeColor=Color.FromArgb(255,150,150), Font=new Font("Arial",10,FontStyle.Bold),
                AutoSize=true, Left=560, Top=18 };
            pnlSummary.Controls.AddRange(new Control[] { lblBalance, lblTotalDep, lblTotalWith });

            dgv = new DataGridView
            {
                Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor=Color.White, BorderStyle=BorderStyle.None,
                RowHeadersVisible=false, Font=new Font("Arial",10),
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0,96,100);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial",10,FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(224,247,250);
            dgv.CellFormatting += (s,e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgv.Columns[e.ColumnIndex].Name == "TxnType" && e.Value != null)
                {
                    e.CellStyle.ForeColor = e.Value.ToString() == "Deposit"
                        ? Color.FromArgb(30,113,69) : Color.FromArgb(192,0,0);
                    e.CellStyle.Font = new Font("Arial",10,FontStyle.Bold);
                }
            };

            this.Controls.AddRange(new Control[] { dgv, pnlSummary, pnlTop });
        }

        private void LoadData()
        {
            var data    = _svc.GetAll(dtpFrom.Value.Date, dtpTo.Value.Date);
            dgv.DataSource = null; dgv.Columns.Clear(); dgv.DataSource = data;
            var map = new Dictionary<string,string>
            {
                ["LockerTxnID"]="ID",["TxnDate"]="Date",["TxnType"]="Type",
                ["Amount"]="Amount (₹)",["RunningBalance"]="Balance (₹)",
                ["Reference"]= "Source/Reference",["Notes"]="Notes",
            };
            var hide = new[] { "EnteredBy","CreatedOn" };
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (hide.Contains(col.Name)) { col.Visible=false; continue; }
                if (map.ContainsKey(col.Name)) col.HeaderText=map[col.Name];
                if (col.Name is "Amount" or "RunningBalance")
                { col.DefaultCellStyle.Format="N0"; col.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight; }
                if (col.Name=="TxnDate") col.DefaultCellStyle.Format="dd/MM/yyyy";
            }

            decimal currentBal = _svc.GetCurrentBalance();
            decimal totalDep   = data.Where(x=>x.TxnType=="Deposit").Sum(x=>x.Amount);
            decimal totalWith  = data.Where(x=>x.TxnType=="Withdraw").Sum(x=>x.Amount);
            lblBalance.Text   = $"🔒  Current Locker Balance: ₹ {currentBal:N0}";
            lblTotalDep.Text  = $"Deposited: ₹{totalDep:N0}";
            lblTotalWith.Text = $"Withdrawn: ₹{totalWith:N0}";
        }

        private void AddTransaction(string type)
        {
            var dlg = new frmLockerEntry(type, _svc);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private Button MakeBtn(string text, int left, int top, Color bg, int width=90)
        {
            var b = new Button { Text=text, Left=left, Top=top, Width=width, Height=35,
                BackColor=bg, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand,
                Font=new Font("Arial",9,FontStyle.Bold) };
            b.FlatAppearance.BorderSize=0; return b;
        }
    }

    public class frmLockerEntry : Form
    {
        private DateTimePicker dtpDate;
        private TextBox        txtAmount, txtReference, txtNotes;
        private Label          lblType, lblCurrentBal;
        private Button         btnSave, btnCancel;
        private readonly string       _type;
        private readonly LockerService _svc;

        public frmLockerEntry(string type, LockerService svc)
        {
            _type = type; _svc = svc;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = _type == "Deposit" ? "⬇  Deposit to Locker" : "⬆  Withdraw from Locker";
            this.Size = new Size(440, 380); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox=false;
            this.BackColor = Color.White;

            var pnlH = new Panel { Dock=DockStyle.Top, Height=50,
                BackColor = _type=="Deposit" ? Color.FromArgb(30,113,69) : Color.FromArgb(192,0,0) };
            lblType = new Label { Text = _type=="Deposit" ? "⬇  DEPOSIT TO LOCKER" : "⬆  WITHDRAW FROM LOCKER",
                ForeColor=Color.White, Font=new Font("Arial",13,FontStyle.Bold),
                Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleCenter };
            pnlH.Controls.Add(lblType);

            int y=65;
            Add("Date *", y); dtpDate = new DateTimePicker { Left=160, Top=y, Width=250,
                Format=DateTimePickerFormat.Short, Value=DateTime.Today, Font=new Font("Arial",11) };
            this.Controls.Add(dtpDate); y+=45;

            Add("Amount (₹) *", y); txtAmount = Txt(y, 250, "0"); this.Controls.Add(txtAmount); y+=45;
            Add("Reference", y); txtReference = Txt(y, 250); this.Controls.Add(txtReference); y+=45;
            Add("Notes", y);
            txtNotes = new TextBox { Left=160, Top=y, Width=250, Height=50,
                Multiline=true, Font=new Font("Arial",10) };
            this.Controls.Add(txtNotes); y+=65;

            lblCurrentBal = new Label { Left=15, Top=y, Width=395, Height=30,
                BackColor=Color.FromArgb(31,78,121), ForeColor=Color.White,
                Font=new Font("Arial",10,FontStyle.Bold), TextAlign=ContentAlignment.MiddleCenter,
                Text=$"Current Locker Balance: ₹{_svc.GetCurrentBalance():N0}" };
            this.Controls.Add(lblCurrentBal); y+=40;

            btnSave = new Button { Text="💾  Save", Left=160, Top=y, Width=130, Height=38,
                BackColor=_type=="Deposit"?Color.FromArgb(30,113,69):Color.FromArgb(192,0,0),
                ForeColor=Color.White, Font=new Font("Arial",10,FontStyle.Bold),
                FlatStyle=FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize=0; btnSave.Click+=BtnSave_Click;

            btnCancel = new Button { Text="Cancel", Left=300, Top=y, Width=110, Height=38,
                FlatStyle=FlatStyle.Flat, DialogResult=DialogResult.Cancel,
                BackColor=Color.FromArgb(200,200,200) };
            btnCancel.FlatAppearance.BorderSize=0;

            this.Controls.AddRange(new Control[] { pnlH, btnSave, btnCancel });
            this.AcceptButton=btnSave; this.CancelButton=btnCancel;
        }

        private void BtnSave_Click(object? s, EventArgs e)
        {
            if (!decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var txn = new LockerTransaction
            {
                TxnDate   = dtpDate.Value.Date,
                TxnType   = _type,
                Amount    = amt,
                Reference = txtReference.Text.Trim(),
                Notes     = txtNotes.Text.Trim(),
            };
            var (valid, error) = _svc.Validate(txn);
            if (!valid) { MessageBox.Show(error, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            _svc.Save(txn);
            this.DialogResult = DialogResult.OK;
        }

        private void Add(string label, int top) =>
            this.Controls.Add(new Label { Text=label, Left=15, Top=top+5, Width=140, Height=25,
                Font=new Font("Arial",10,FontStyle.Bold), ForeColor=Color.FromArgb(31,78,121) });

        private TextBox Txt(int top, int width, string text="") =>
            new TextBox { Left=160, Top=top, Width=width, Height=30, Text=text,
                Font=new Font("Arial",11), BorderStyle=BorderStyle.FixedSingle };
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmStock — Stock Management
    // ════════════════════════════════════════════════════════════════════════
    public class frmStock : Form
    {
        private DataGridView dgvStock, dgvTxns;
        private TabControl   tabs;
        private Button       btnSell, btnAdd, btnRefresh;
        private Label        lblGoldTotal, lblSilverTotal;
        private ComboBox     cmbMetal;
        private readonly StockService _svc = new();

        public frmStock()
        {
            InitializeComponent();
            // Use Load event instead of calling LoadData() directly in constructor
            this.Load += (s, e) => LoadData();
        }


        private void InitializeComponent()
        {
            this.Text="Stock Management"; this.BackColor=Color.FromArgb(245,246,250);

            var pnlTop = new Panel { Dock=DockStyle.Top, Height=80, BackColor=Color.White, Padding=new Padding(15,10,15,10) };
            var lblT = new Label { Text="📦  Stock Management",
                Font=new Font("Arial",14,FontStyle.Bold), ForeColor=Color.FromArgb(184,134,11), AutoSize=true, Top=10, Left=0 };

            cmbMetal = new ComboBox { Left=0, Top=48, Width=120, DropDownStyle=ComboBoxStyle.DropDownList, Font=new Font("Arial",10) };
            cmbMetal.Items.AddRange(new object[]{"All","Gold","Silver"});
            cmbMetal.SelectedIndex=0;
            cmbMetal.SelectedIndexChanged += (s,e) => LoadData();

            btnSell    = MakeBtn("🏷 Sell",    130, 48, Color.FromArgb(192,0,0));
            btnAdd     = MakeBtn("📦 Add Stock",225, 48, Color.FromArgb(30,113,69), 110);
            btnRefresh = MakeBtn("🔄",          345, 48, Color.FromArgb(100,100,100), 40);
            btnSell.Click    += (s,e) => AddTransaction("Sell");
            btnAdd.Click     += (s,e) => AddTransaction("Add");
            btnRefresh.Click += (s,e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblT, cmbMetal, btnSell, btnAdd, btnRefresh });

            var pnlSummary = new Panel { Dock=DockStyle.Top, Height=50, BackColor=Color.FromArgb(30,30,30) };
            lblGoldTotal  = new Label { ForeColor=Color.FromArgb(255,215,0), Font=new Font("Arial",12,FontStyle.Bold),
                AutoSize=true, Left=20, Top=12 };
            lblSilverTotal= new Label { ForeColor=Color.FromArgb(200,210,220), Font=new Font("Arial",12,FontStyle.Bold),
                AutoSize=true, Left=350, Top=12 };
            pnlSummary.Controls.AddRange(new Control[] { lblGoldTotal, lblSilverTotal });

            tabs = new TabControl { Dock=DockStyle.Fill, Font=new Font("Arial",10) };
            var tabStock = new TabPage("📋  Current Stock");
            dgvStock = MakeGrid(); tabStock.Controls.Add(dgvStock);

            var tabTxns = new TabPage("📅  Transactions");
            dgvTxns = MakeGrid(); tabTxns.Controls.Add(dgvTxns);

            tabs.TabPages.AddRange(new[] { tabStock, tabTxns });
            tabs.SelectedIndexChanged += (s,e) => LoadData();

            this.Controls.AddRange(new Control[] { tabs, pnlSummary, pnlTop });
        }

        private void LoadData()
        {
            // Guard against being called before controls are ready
            if (tabs == null || !tabs.IsHandleCreated) return;

            var metal = cmbMetal.SelectedItem?.ToString();
            if (metal == "All") metal = null;

            // Always update the summary labels regardless of selected tab
            lblGoldTotal.Text = $"🥇  Gold in Hand: {_svc.GetTotalGoldWeight():F3} g";
            lblSilverTotal.Text = $"🥈  Silver in Hand: {_svc.GetTotalSilverWeight():F3} g";

            if (tabs.SelectedIndex == 0)
            {
                var data = _svc.GetCurrentStock(metal);
                dgvStock.DataSource = null; dgvStock.Columns.Clear(); dgvStock.DataSource = data;
                SetupStockColumns();
            }
            else
            {
                var txns = _svc.GetTransactions();
                dgvTxns.DataSource = null; dgvTxns.Columns.Clear(); dgvTxns.DataSource = txns;
                SetupTxnColumns();
            }
        }

        private void SetupStockColumns()
        {
            var map = new Dictionary<string, string>
            {
                ["OrnamentID"] = "ID",
                ["MetalType"] = "Metal",
                ["OrnamentName"] = "Ornament",
                ["ContainerLabel"] = "Box",
                ["Purity"] = "Purity",
                ["OpeningStock"] = "Opening (g)",
                ["TotalAdded"] = "Added (g)",
                ["TotalSold"] = "Sold (g)",
                ["CurrentStockQty"] = "Current Stock (g)",
                ["LowStockAlert"] = "Alert (g)",
                ["StockStatus"] = "Status",
            };
            foreach (DataGridViewColumn col in dgvStock.Columns)
            {
                if (map.ContainsKey(col.Name)) col.HeaderText = map[col.Name];
                if (col.Name is "OpeningStock" or "TotalAdded" or "TotalSold" or "CurrentStockQty" or "LowStockAlert")
                {
                    col.DefaultCellStyle.Format = "0.000";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void SetupTxnColumns()
        {
            foreach (DataGridViewColumn col in dgvTxns.Columns)
            {
                if (col.Name is "WeightGrams" or "RatePerGram" or "TotalValue")
                    col.DefaultCellStyle.Format = "N2";
                if (col.Name == "TxnDate") col.DefaultCellStyle.Format = "dd/MM/yyyy";
                if (col.Name is "StockTxnID" or "OrnamentID" or "EnteredBy" or "CreatedOn")
                    col.Visible = false;
            }
        }
        private void DgvStock_CellFormatting(object? s, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvStock.Columns.Count)
                return;
            if (dgvStock.Columns[e.ColumnIndex].Name == "StockStatus" && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() switch
                {
                    "Out of Stock" => Color.Red,
                    "Low Stock" => Color.Orange,
                    _ => Color.FromArgb(30, 113, 69),
                };
                e.CellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            }
        }

        private void AddTransaction(string type)
        {
            var dlg = new frmStockEntry(type, _svc);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private DataGridView MakeGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Arial", 10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
            g.CellFormatting += DgvStock_CellFormatting;
            return g;
        }

        private Button MakeBtn(string text, int left, int top, Color bg, int width = 90)
        {
            var b = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = width,
                Height = 35,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }

    public class frmStockEntry : Form
    {
        private ComboBox       cmbOrnament, cmbMetal;
        private TextBox        txtWeight, txtRate, txtCustomer, txtNotes;
        private DateTimePicker dtpDate;
        private Label          lblCurrentStock, lblTotal, lblType;
        private Button         btnSave, btnCancel;
        private readonly string       _type;
        private readonly StockService _svc;

        public frmStockEntry(string type, StockService svc)
        {
            _type=type; _svc=svc; InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text  = _type=="Sell" ? "🏷  Sell Stock" : "📦  Add Stock";
            this.Size  = new Size(480, 480); this.StartPosition=FormStartPosition.CenterParent;
            this.FormBorderStyle=FormBorderStyle.FixedDialog; this.MaximizeBox=false;
            this.BackColor=Color.White;

            var pnlH = new Panel { Dock=DockStyle.Top, Height=50,
                BackColor=_type=="Sell"?Color.FromArgb(192,0,0):Color.FromArgb(30,113,69) };
            lblType = new Label { Text=_type=="Sell"?"🏷  SELL STOCK":"📦  ADD STOCK",
                ForeColor=Color.White, Font=new Font("Arial",13,FontStyle.Bold),
                Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleCenter };
            pnlH.Controls.Add(lblType);

            int y=60;
            Add("Date *",y); dtpDate=new DateTimePicker{Left=170,Top=y,Width=280,
                Format=DateTimePickerFormat.Short,Value=DateTime.Today,Font=new Font("Arial",11)};
            this.Controls.Add(dtpDate); y+=45;

            Add("Metal",y);
            cmbMetal=new ComboBox{Left=170,Top=y,Width=280,DropDownStyle=ComboBoxStyle.DropDownList,Font=new Font("Arial",11)};
            cmbMetal.Items.AddRange(new object[]{"All","Gold","Silver"}); cmbMetal.SelectedIndex=0;
            cmbMetal.SelectedIndexChanged += (s,e) => LoadOrnaments();
            this.Controls.Add(cmbMetal); y+=45;

            Add("Ornament *",y);
            cmbOrnament=new ComboBox{Left=170,Top=y,Width=280,DropDownStyle=ComboBoxStyle.DropDownList,Font=new Font("Arial",11)};
            cmbOrnament.SelectedIndexChanged += (s,e) => UpdateCurrentStock();
            this.Controls.Add(cmbOrnament); y+=45;

            lblCurrentStock=new Label{Left=170,Top=y,Width=280,Height=25,
                ForeColor=Color.FromArgb(30,113,69),Font=new Font("Arial",10,FontStyle.Bold)};
            this.Controls.Add(lblCurrentStock); y+=35;

            Add("Weight (g) *",y); txtWeight=Txt(y,280,"0"); this.Controls.Add(txtWeight);
            txtWeight.TextChanged+=(s,e)=>UpdateTotal(); y+=45;

            Add(_type=="Sell"?"Customer":"Supplier",y);
            txtCustomer=Txt(y,280); this.Controls.Add(txtCustomer); y+=45;

            Add("Rate ₹/g",y); txtRate=Txt(y,280,"0"); this.Controls.Add(txtRate);
            txtRate.TextChanged+=(s,e)=>UpdateTotal(); y+=45;

            lblTotal=new Label{Left=170,Top=y,Width=280,Height=30,
                BackColor=Color.FromArgb(31,78,121),ForeColor=Color.White,
                Font=new Font("Arial",11,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter};
            this.Controls.Add(lblTotal); y+=40;

            Add("Notes",y); txtNotes=Txt(y,280); this.Controls.Add(txtNotes); y+=45;

            btnSave=new Button{Text="💾  Save",Left=170,Top=y,Width=130,Height=38,
                BackColor=_type=="Sell"?Color.FromArgb(192,0,0):Color.FromArgb(30,113,69),
                ForeColor=Color.White,Font=new Font("Arial",10,FontStyle.Bold),FlatStyle=FlatStyle.Flat};
            btnSave.FlatAppearance.BorderSize=0; btnSave.Click+=BtnSave_Click;

            btnCancel=new Button{Text="Cancel",Left=310,Top=y,Width=130,Height=38,
                FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.Cancel,
                BackColor=Color.FromArgb(200,200,200)};
            btnCancel.FlatAppearance.BorderSize=0;

            this.Controls.AddRange(new Control[]{pnlH,btnSave,btnCancel});
            this.AcceptButton=btnSave; this.CancelButton=btnCancel;
            LoadOrnaments();
        }

        private void LoadOrnaments()
        {
            var metal = cmbMetal.SelectedItem?.ToString();
            cmbOrnament.Items.Clear();
            var names = _svc.GetOrnamentNames(metal=="All"?null:metal);
            foreach (var n in names) cmbOrnament.Items.Add(n);
            if (cmbOrnament.Items.Count>0) cmbOrnament.SelectedIndex=0;
        }

        private void UpdateCurrentStock()
        {
            if (cmbOrnament.SelectedItem == null) return;
            var orn = _svc.GetOrnamentByName(cmbOrnament.SelectedItem.ToString()!);
            if (orn == null) return;
            // Get live stock from view
            var stock = _svc.GetCurrentStock(orn.MetalType);
            var curr = stock.FirstOrDefault(x=>x.OrnamentName==orn.OrnamentName);
            lblCurrentStock.Text = $"Current Stock: {curr?.CurrentStockQty:F3} g";
            lblCurrentStock.ForeColor = curr?.StockStatus=="OK"
                ? Color.FromArgb(30,113,69) : Color.Orange;
        }

        private void UpdateTotal()
        {
            decimal.TryParse(txtWeight.Text, out decimal w);
            decimal.TryParse(txtRate.Text, out decimal r);
            lblTotal.Text = $"Total Value: ₹ {w*r:N2}";
        }

        private void BtnSave_Click(object? s, EventArgs e)
        {
            if (cmbOrnament.SelectedItem==null) { MessageBox.Show("Please select an ornament.","Validation",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtWeight.Text, out decimal wt)||wt<=0) { MessageBox.Show("Please enter a valid weight.","Validation",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }

            var orn = _svc.GetOrnamentByName(cmbOrnament.SelectedItem.ToString()!);
            if (orn==null) { MessageBox.Show("Ornament not found.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error); return; }

            decimal.TryParse(txtRate.Text, out decimal rate);
            var txn = new StockTransaction
            {
                OrnamentID   = orn.OrnamentID,
                OrnamentName = orn.OrnamentName,
                TxnDate      = dtpDate.Value.Date,
                TxnType      = _type,
                WeightGrams  = wt,
                RatePerGram  = rate>0?rate:(decimal?)null,
                Notes        = txtNotes.Text.Trim(),
            };
            if (_type=="Sell") txn.CustomerName=txtCustomer.Text.Trim();
            else txn.SupplierName=txtCustomer.Text.Trim();

            var (valid,error) = _svc.ValidateTransaction(txn);
            if (!valid) { MessageBox.Show(error,"Validation",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }

            _svc.SaveTransaction(txn);
            this.DialogResult=DialogResult.OK;
        }

        private void Add(string label, int top) =>
            this.Controls.Add(new Label{Text=label,Left=15,Top=top+5,Width=150,Height=25,
                Font=new Font("Arial",10,FontStyle.Bold),ForeColor=Color.FromArgb(31,78,121)});

        private TextBox Txt(int top, int width, string text="") =>
            new TextBox{Left=170,Top=top,Width=width,Height=30,Text=text,
                Font=new Font("Arial",11),BorderStyle=BorderStyle.FixedSingle};
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmReports — Reports Dashboard
    // ════════════════════════════════════════════════════════════════════════
    public class frmReports : Form
    {
        private readonly CustomerService _custSvc = new();
        private readonly LedgerService _ledgerSvc = new();
        private readonly InterestService _interestSvc = new();
        private readonly StockService _stockSvc = new();

        public frmReports()
        {
            this.Text = "Reports"; this.BackColor = Color.FromArgb(245, 246, 250);

            var pnl = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            var reports = new[]
            {
                ("📊  Outstanding Balance Report", "All customers with original, paid, and outstanding amounts", Color.FromArgb(31,78,121), "OutstandingBalance"),
                ("💳  Payment History Report",     "All payment transactions with date filter",                  Color.FromArgb(91,44,141), "PaymentHistory"),
                ("🏦  Interest / Pledge Report",   "Active pledges with days elapsed and interest due",          Color.FromArgb(197,90,17), "InterestPledge"),
                ("📒  Cash Ledger Report",         "Monthly cash book with daily totals",                        Color.FromArgb(0,96,100),  "CashLedger"),
                ("📦  Stock Summary Report",       "Current stock for all ornament types",                       Color.FromArgb(184,134,11),"StockSummary"),
                ("📅  Stock Transaction Log",      "Complete sell/add history with filters",                     Color.FromArgb(30,113,69), "StockTransactions"),
            };

            var lblT = new Label
            {
                Text = "📈  Reports & Exports",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 78, 121),
                Width = 900,
                Height = 40
            };
            pnl.Controls.Add(lblT);

            foreach (var (title, desc, color, reportType) in reports)
            {
                var card = new Panel
                {
                    Width = 380,
                    Height = 110,
                    Margin = new Padding(10),
                    BackColor = Color.White,
                    Cursor = Cursors.Hand
                };

                var strip = new Panel { Dock = DockStyle.Left, Width = 8, BackColor = color };
                var lblTitle = new Label
                {
                    Text = title,
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    ForeColor = color,
                    Left = 20,
                    Top = 15,
                    Width = 340,
                    Height = 30
                };
                var lblDesc = new Label
                {
                    Text = desc,
                    Font = new Font("Arial", 9),
                    ForeColor = Color.Gray,
                    Left = 20,
                    Top = 45,
                    Width = 340,
                    Height = 25
                };
                var btnExport = new Button
                {
                    Text = "📥 Export Excel",
                    Left = 20,
                    Top = 72,
                    Width = 120,
                    Height = 28,
                    BackColor = color,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Arial", 9, FontStyle.Bold),
                    Tag = reportType
                };
                btnExport.FlatAppearance.BorderSize = 0;
                btnExport.Click += BtnExport_Click;

                card.Controls.AddRange(new Control[] { strip, lblTitle, lblDesc, btnExport });
                pnl.Controls.Add(card);
            }

            this.Controls.Add(pnl);
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string reportType) return;

            var defaultFileName = reportType switch
            {
                "OutstandingBalance" => $"OutstandingBalance_{DateTime.Now:yyyyMMdd}.xlsx",
                "PaymentHistory" => $"PaymentHistory_{DateTime.Now:yyyyMMdd}.xlsx",
                "InterestPledge" => $"InterestPledge_{DateTime.Now:yyyyMMdd}.xlsx",
                "CashLedger" => $"CashLedger_{DateTime.Now:yyyyMMdd}.xlsx",
                "StockSummary" => $"StockSummary_{DateTime.Now:yyyyMMdd}.xlsx",
                "StockTransactions" => $"StockTransactions_{DateTime.Now:yyyyMMdd}.xlsx",
                _ => $"Report_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = defaultFileName,
                Title = "Export Report to Excel"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var package = new OfficeOpenXml.ExcelPackage();

                switch (reportType)
                {
                    case "OutstandingBalance":
                        ExportOutstandingBalance(package);
                        break;
                    case "PaymentHistory":
                        ExportPaymentHistory(package);
                        break;
                    case "InterestPledge":
                        ExportInterestPledge(package);
                        break;
                    case "CashLedger":
                        ExportCashLedger(package);
                        break;
                    case "StockSummary":
                        ExportStockSummary(package);
                        break;
                    case "StockTransactions":
                        ExportStockTransactions(package);
                        break;
                }

                package.SaveAs(new System.IO.FileInfo(saveDialog.FileName));
                MessageBox.Show($"Report exported successfully!\n\n{saveDialog.FileName}",
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportOutstandingBalance(OfficeOpenXml.ExcelPackage package)
        {
            var ws = package.Workbook.Worksheets.Add("Outstanding Balance");
            var data = _custSvc.GetOutstandingBalances();

            // Header
            ws.Cells["A1"].Value = "Outstanding Balance Report";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A2"].Value = $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";

            // Column headers
            string[] headers = { "S.No", "Customer Name", "Location", "Original Balance (₹)",
                                 "Total Paid (₹)", "Outstanding (₹)", "Status", "Payment Count" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[4, i + 1].Value = headers[i];
                ws.Cells[4, i + 1].Style.Font.Bold = true;
                ws.Cells[4, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 121));
                ws.Cells[4, i + 1].Style.Font.Color.SetColor(Color.White);
            }

            // Data rows
            int row = 5;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.SerialNo;
                ws.Cells[row, 2].Value = item.CustomerName;
                ws.Cells[row, 3].Value = item.Location;
                ws.Cells[row, 4].Value = item.OriginalBalance;
                ws.Cells[row, 5].Value = item.TotalPaid;
                ws.Cells[row, 6].Value = item.Outstanding;
                ws.Cells[row, 7].Value = item.Status;
                ws.Cells[row, 8].Value = item.PaymentCount;
                row++;
            }

            // Summary
            row++;
            ws.Cells[row, 3].Value = "TOTAL:";
            ws.Cells[row, 3].Style.Font.Bold = true;
            ws.Cells[row, 4].Value = data.Sum(x => x.OriginalBalance);
            ws.Cells[row, 5].Value = data.Sum(x => x.TotalPaid);
            ws.Cells[row, 6].Value = data.Sum(x => x.Outstanding);

            // Format currency columns
            ws.Cells[5, 4, row, 6].Style.Numberformat.Format = "#,##0";
            ws.Cells.AutoFitColumns();
        }

        private void ExportPaymentHistory(OfficeOpenXml.ExcelPackage package)
        {
            var ws = package.Workbook.Worksheets.Add("Payment History");
            var data = _ledgerSvc.GetPaymentsLog();

            ws.Cells["A1"].Value = "Payment History Report";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A2"].Value = $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";

            string[] headers = { "ID", "Date", "Customer", "Location", "Original (₹)",
                                 "Paid (₹)", "Month", "Particulars", "Outstanding After (₹)" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[4, i + 1].Value = headers[i];
                ws.Cells[4, i + 1].Style.Font.Bold = true;
                ws.Cells[4, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(91, 44, 141));
                ws.Cells[4, i + 1].Style.Font.Color.SetColor(Color.White);
            }

            int row = 5;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.TransactionID;
                ws.Cells[row, 2].Value = item.PaymentDate;
                ws.Cells[row, 2].Style.Numberformat.Format = "dd/MM/yyyy";
                ws.Cells[row, 3].Value = item.CustomerName;
                ws.Cells[row, 4].Value = item.Location;
                ws.Cells[row, 5].Value = item.OriginalBalance;
                ws.Cells[row, 6].Value = item.AmountPaid;
                ws.Cells[row, 7].Value = item.MonthSource;
                ws.Cells[row, 8].Value = item.Particulars;
                ws.Cells[row, 9].Value = item.OutstandingAfter;
                row++;
            }

            row++;
            ws.Cells[row, 5].Value = "TOTAL PAID:";
            ws.Cells[row, 5].Style.Font.Bold = true;
            ws.Cells[row, 6].Value = data.Sum(x => x.AmountPaid);
            ws.Cells[row, 6].Style.Font.Bold = true;

            ws.Cells[5, 5, row, 6].Style.Numberformat.Format = "#,##0";
            ws.Cells[5, 9, row - 1, 9].Style.Numberformat.Format = "#,##0";
            ws.Cells.AutoFitColumns();
        }

        private void ExportInterestPledge(OfficeOpenXml.ExcelPackage package)
        {
            var ws = package.Workbook.Worksheets.Add("Interest Pledges");
            var data = _interestSvc.GetAll();

            ws.Cells["A1"].Value = "Interest / Pledge Report";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A2"].Value = $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";

            string[] headers = { "ID", "Customer", "Location", "Metal", "Principal (₹)",
                                 "Pledge Date", "Release Date", "Days", "Months",
                                 "Rate %", "Interest (₹)", "Total Due (₹)", "Status" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[4, i + 1].Value = headers[i];
                ws.Cells[4, i + 1].Style.Font.Bold = true;
                ws.Cells[4, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(197, 90, 17));
                ws.Cells[4, i + 1].Style.Font.Color.SetColor(Color.White);
            }

            int row = 5;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.PledgeID;
                ws.Cells[row, 2].Value = item.CustomerName;
                ws.Cells[row, 3].Value = item.Location;
                ws.Cells[row, 4].Value = item.MetalType;
                ws.Cells[row, 5].Value = item.Principal;
                ws.Cells[row, 6].Value = item.PledgeDate;
                ws.Cells[row, 6].Style.Numberformat.Format = "dd/MM/yyyy";
                ws.Cells[row, 7].Value = item.ReleaseDate;
                ws.Cells[row, 7].Style.Numberformat.Format = "dd/MM/yyyy";
                ws.Cells[row, 8].Value = item.DaysElapsed;
                ws.Cells[row, 9].Value = item.MonthsElapsed;
                ws.Cells[row, 10].Value = item.InterestRate;
                ws.Cells[row, 11].Value = item.InterestAmt;
                ws.Cells[row, 12].Value = item.TotalDue;
                ws.Cells[row, 13].Value = item.Status;
                row++;
            }

            row++;
            ws.Cells[row, 4].Value = "TOTALS:";
            ws.Cells[row, 4].Style.Font.Bold = true;
            ws.Cells[row, 5].Value = data.Sum(x => x.Principal);
            ws.Cells[row, 11].Value = data.Sum(x => x.InterestAmt);
            ws.Cells[row, 12].Value = data.Sum(x => x.TotalDue);

            ws.Cells[5, 5, row, 5].Style.Numberformat.Format = "#,##0";
            ws.Cells[5, 11, row, 12].Style.Numberformat.Format = "#,##0";
            ws.Cells.AutoFitColumns();
        }

        private void ExportCashLedger(OfficeOpenXml.ExcelPackage package)
        {
            int month = DateTime.Today.Month;
            int year = DateTime.Today.Year;

            var ws = package.Workbook.Worksheets.Add("Cash Ledger");
            var data = _ledgerSvc.GetByMonthYear(month, year);

            ws.Cells["A1"].Value = $"Cash Ledger Report - {new DateTime(year, month, 1):MMMM yyyy}";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A2"].Value = $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";

            string[] headers = { "Date", "Particulars", "Category", "Mode",
                                 "IN (₹)", "OUT (₹)", "To Locker (₹)", "Balance (₹)", "Customer", "Notes" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[4, i + 1].Value = headers[i];
                ws.Cells[4, i + 1].Style.Font.Bold = true;
                ws.Cells[4, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 96, 100));
                ws.Cells[4, i + 1].Style.Font.Color.SetColor(Color.White);
            }

            int row = 5;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.TransDate;
                ws.Cells[row, 1].Style.Numberformat.Format = "dd/MM/yyyy";
                ws.Cells[row, 2].Value = item.Particulars;
                ws.Cells[row, 3].Value = item.Category;
                ws.Cells[row, 4].Value = item.Mode;
                ws.Cells[row, 5].Value = item.IN_Amount;
                ws.Cells[row, 6].Value = item.OUT_Amount;
                ws.Cells[row, 7].Value = item.ToLocker;
                ws.Cells[row, 8].Value = item.RemainingBal;
                ws.Cells[row, 9].Value = item.CustomerName;
                ws.Cells[row, 10].Value = item.Notes;
                row++;
            }

            row++;
            ws.Cells[row, 4].Value = "TOTALS:";
            ws.Cells[row, 4].Style.Font.Bold = true;
            ws.Cells[row, 5].Value = data.Sum(x => x.IN_Amount);
            ws.Cells[row, 6].Value = data.Sum(x => x.OUT_Amount);
            ws.Cells[row, 7].Value = data.Sum(x => x.ToLocker);

            ws.Cells[5, 5, row, 8].Style.Numberformat.Format = "#,##0";
            ws.Cells.AutoFitColumns();

            // Add daily summary sheet
            var wsDaily = package.Workbook.Worksheets.Add("Daily Summary");
            var dailyData = _ledgerSvc.GetDailySummary(month, year);

            wsDaily.Cells["A1"].Value = $"Daily Summary - {new DateTime(year, month, 1):MMMM yyyy}";
            wsDaily.Cells["A1"].Style.Font.Bold = true;
            wsDaily.Cells["A1"].Style.Font.Size = 14;

            string[] dailyHeaders = { "Date", "Total IN (₹)", "Total OUT (₹)", "To Locker (₹)", "Net Cash (₹)", "Transactions" };
            for (int i = 0; i < dailyHeaders.Length; i++)
            {
                wsDaily.Cells[3, i + 1].Value = dailyHeaders[i];
                wsDaily.Cells[3, i + 1].Style.Font.Bold = true;
                wsDaily.Cells[3, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                wsDaily.Cells[3, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 96, 100));
                wsDaily.Cells[3, i + 1].Style.Font.Color.SetColor(Color.White);
            }

            row = 4;
            foreach (var item in dailyData)
            {
                wsDaily.Cells[row, 1].Value = item.TransDate;
                wsDaily.Cells[row, 1].Style.Numberformat.Format = "dd/MM/yyyy";
                wsDaily.Cells[row, 2].Value = item.TotalIN;
                wsDaily.Cells[row, 3].Value = item.TotalOUT;
                wsDaily.Cells[row, 4].Value = item.TotalLocker;
                wsDaily.Cells[row, 5].Value = item.NetCash;
                wsDaily.Cells[row, 6].Value = item.TxnCount;
                row++;
            }

            wsDaily.Cells[4, 2, row - 1, 5].Style.Numberformat.Format = "#,##0";
            wsDaily.Cells.AutoFitColumns();
        }

        private void ExportStockSummary(OfficeOpenXml.ExcelPackage package)
        {
            var ws = package.Workbook.Worksheets.Add("Stock Summary");
            var data = _stockSvc.GetCurrentStock();

            ws.Cells["A1"].Value = "Stock Summary Report";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A2"].Value = $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";
            ws.Cells["A3"].Value = $"Gold in Hand: {_stockSvc.GetTotalGoldWeight():F3} g  |  Silver in Hand: {_stockSvc.GetTotalSilverWeight():F3} g";

            string[] headers = { "ID", "Metal", "Ornament", "Box", "Purity",
                                 "Opening (g)", "Added (g)", "Sold (g)", "Current Stock (g)", "Alert (g)", "Status" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[5, i + 1].Value = headers[i];
                ws.Cells[5, i + 1].Style.Font.Bold = true;
                ws.Cells[5, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[5, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(184, 134, 11));
                ws.Cells[5, i + 1].Style.Font.Color.SetColor(Color.White);
            }

            int row = 6;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.OrnamentID;
                ws.Cells[row, 2].Value = item.MetalType;
                ws.Cells[row, 3].Value = item.OrnamentName;
                ws.Cells[row, 4].Value = item.ContainerLabel;
                ws.Cells[row, 5].Value = item.Purity;
                ws.Cells[row, 6].Value = item.OpeningStock;
                ws.Cells[row, 7].Value = item.TotalAdded;
                ws.Cells[row, 8].Value = item.TotalSold;
                ws.Cells[row, 9].Value = item.CurrentStockQty;
                ws.Cells[row, 10].Value = item.LowStockAlert;
                ws.Cells[row, 11].Value = item.StockStatus;
                row++;
            }

            ws.Cells[6, 6, row - 1, 10].Style.Numberformat.Format = "0.000";
            ws.Cells.AutoFitColumns();
        }

        private void ExportStockTransactions(OfficeOpenXml.ExcelPackage package)
        {
            var ws = package.Workbook.Worksheets.Add("Stock Transactions");
            var data = _stockSvc.GetTransactions();

            ws.Cells["A1"].Value = "Stock Transaction Log";
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A2"].Value = $"Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";

            string[] headers = { "ID", "Date", "Ornament", "Type", "Weight (g)",
                                 "Rate (₹/g)", "Total Value (₹)", "Customer", "Supplier", "Notes" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[4, i + 1].Value = headers[i];
                ws.Cells[4, i + 1].Style.Font.Bold = true;
                ws.Cells[4, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                ws.Cells[4, i + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(30, 113, 69));
                ws.Cells[4, i + 1].Style.Font.Color.SetColor(Color.White);
            }

            int row = 5;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.StockTxnID;
                ws.Cells[row, 2].Value = item.TxnDate;
                ws.Cells[row, 2].Style.Numberformat.Format = "dd/MM/yyyy";
                ws.Cells[row, 3].Value = item.OrnamentName;
                ws.Cells[row, 4].Value = item.TxnType;
                ws.Cells[row, 5].Value = item.WeightGrams;
                ws.Cells[row, 6].Value = item.RatePerGram;
                ws.Cells[row, 7].Value = item.TotalValue;
                ws.Cells[row, 8].Value = item.CustomerName;
                ws.Cells[row, 9].Value = item.SupplierName;
                ws.Cells[row, 10].Value = item.Notes;
                row++;
            }

            ws.Cells[5, 5, row - 1, 5].Style.Numberformat.Format = "0.000";
            ws.Cells[5, 6, row - 1, 7].Style.Numberformat.Format = "#,##0.00";
            ws.Cells.AutoFitColumns();
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmGoldsmiths — Goldsmith Outstanding Management
    // ════════════════════════════════════════════════════════════════════════
    public class frmGoldsmiths : Form
    {
        private DataGridView dgvGoldsmiths;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnRepay, btnViewLog;
        private TextBox txtSearch;
        private ComboBox cmbStatusFilter;
        private Label lblTotal, lblOutstandingGold, lblOutstandingSilver, lblOutstandingAmt;
        private Panel pnlTop, pnlBottom;
        private readonly GoldsmithService _svc = new();

        public frmGoldsmiths()
        {
            InitializeComponent();
            this.Load += (s, e) => LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Goldsmith Outstanding"; this.BackColor = Color.FromArgb(245, 246, 250);

            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            var lblTitle = new Label
            {
                Text = "🛠️  Goldsmith Outstanding Management",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(139, 69, 19),
                AutoSize = true,
                Top = 10,
                Left = 0
            };

            txtSearch = new TextBox
            {
                PlaceholderText = "🔍  Search by name or location...",
                Font = new Font("Arial", 10),
                Width = 280,
                Height = 35,
                Top = 50,
                Left = 0,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => FilterGrid();

            cmbStatusFilter = new ComboBox
            {
                Font = new Font("Arial", 10),
                Width = 140,
                Height = 35,
                Top = 50,
                Left = 290,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Unpaid", "Partial", "Settled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => FilterGrid();

            btnAdd = MakeBtn("➕ Add", 440, 50, Color.FromArgb(139, 69, 19));
            btnEdit = MakeBtn("✏ Edit", 525, 50, Color.FromArgb(31, 78, 121));
            btnRepay = MakeBtn("💰 Repay", 610, 50, Color.FromArgb(30, 113, 69));
            btnViewLog = MakeBtn("📋 Log", 695, 50, Color.FromArgb(91, 44, 141));
            btnDelete = MakeBtn("🗑", 780, 50, Color.FromArgb(192, 0, 0), 40);
            btnRefresh = MakeBtn("🔄", 830, 50, Color.FromArgb(100, 100, 100), 40);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRepay.Click += BtnRepay_Click;
            btnViewLog.Click += BtnViewLog_Click;
            btnRefresh.Click += (s, e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblTitle, txtSearch, cmbStatusFilter,
                btnAdd, btnEdit, btnRepay, btnViewLog, btnDelete, btnRefresh });

            pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(139, 69, 19),
                Padding = new Padding(10, 5, 10, 5)
            };
            lblTotal = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 10,
                Top = 5
            };
            lblOutstandingGold = new Label
            {
                ForeColor = Color.FromArgb(255, 215, 0),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 10,
                Top = 27
            };
            lblOutstandingSilver = new Label
            {
                ForeColor = Color.FromArgb(200, 210, 220),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 280,
                Top = 27
            };
            lblOutstandingAmt = new Label
            {
                ForeColor = Color.FromArgb(150, 255, 150),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 520,
                Top = 27
            };
            pnlBottom.Controls.AddRange(new Control[] { lblTotal, lblOutstandingGold, lblOutstandingSilver, lblOutstandingAmt });

            dgvGoldsmiths = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                MultiSelect = false,
                Font = new Font("Arial", 10),
            };
            dgvGoldsmiths.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(139, 69, 19);
            dgvGoldsmiths.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvGoldsmiths.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvGoldsmiths.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
            dgvGoldsmiths.DoubleClick += (s, e) => BtnEdit_Click(s, e);
            dgvGoldsmiths.CellFormatting += DgvGoldsmiths_CellFormatting;

            this.Controls.AddRange(new Control[] { dgvGoldsmiths, pnlTop, pnlBottom });
        }

        private void LoadData()
        {
            try
            {
                var filter = cmbStatusFilter?.SelectedItem?.ToString();
                var data = _svc.GetOutstandingBalances(filter == "All" ? null : filter);
                dgvGoldsmiths.DataSource = null;
                dgvGoldsmiths.Columns.Clear();
                dgvGoldsmiths.DataSource = data;
                SetupColumns();

                var totals = _svc.GetTotals();
                lblTotal.Text = $"Total Goldsmiths: {data.Count}";
                lblOutstandingGold.Text = $"🥇 Gold Owed: {totals.TotalGoldOwed:F3} g";
                lblOutstandingSilver.Text = $"🥈 Silver Owed: {totals.TotalSilverOwed:F3} g";
                lblOutstandingAmt.Text = $"💵 Amount Owed: ₹{totals.TotalAmountOwed:N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupColumns()
        {
            var colNames = new Dictionary<string, string>
            {
                ["SerialNo"] = "S.No",
                ["GoldsmithName"] = "Goldsmith Name",
                ["Location"] = "Location",
                ["OriginalGoldGrams"] = "Original Gold (g)",
                ["OriginalSilverGrams"] = "Original Silver (g)",
                ["OriginalAmountOwed"] = "Original Amount (₹)",
                ["TotalGoldRepaid"] = "Gold Repaid (g)",
                ["TotalSilverRepaid"] = "Silver Repaid (g)",
                ["TotalAmountRepaid"] = "Amount Repaid (₹)",
                ["OutstandingGold"] = "Outstanding Gold (g)",
                ["OutstandingSilver"] = "Outstanding Silver (g)",
                ["OutstandingAmount"] = "Outstanding (₹)",
                ["Status"] = "Status",
                ["LastRepaymentDate"] = "Last Repayment",
                ["RepaymentCount"] = "Repayments",
            };
            var hidden = new[] { "GoldsmithID" };

            foreach (DataGridViewColumn col in dgvGoldsmiths.Columns)
            {
                if (hidden.Contains(col.Name)) { col.Visible = false; continue; }
                if (colNames.ContainsKey(col.Name)) col.HeaderText = colNames[col.Name];
            }

            foreach (DataGridViewColumn col in dgvGoldsmiths.Columns)
            {
                if (col.Name.Contains("Gold") || col.Name.Contains("Silver"))
                {
                    col.DefaultCellStyle.Format = "0.000";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (col.Name.Contains("Amount") || col.Name == "OriginalAmountOwed")
                {
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (col.Name == "LastRepaymentDate")
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void DgvGoldsmiths_CellFormatting(object? s, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvGoldsmiths.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                var status = e.Value.ToString();
                e.CellStyle.ForeColor = status switch
                {
                    "Settled" => Color.FromArgb(30, 113, 69),
                    "Partial" => Color.FromArgb(197, 90, 17),
                    _ => Color.FromArgb(192, 0, 0),
                };
                e.CellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            }
        }

        private void FilterGrid()
        {
            LoadData(); // Re-load with filter applied
        }

        private void BtnAdd_Click(object? s, EventArgs e)
        {
            var dlg = new frmGoldsmithEntry(null, _svc.GetNextSerialNo());
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnEdit_Click(object? s, EventArgs e)
        {
            if (dgvGoldsmiths.CurrentRow?.DataBoundItem is not GoldsmithOutstanding ob) return;
            var gs = _svc.GetById(ob.GoldsmithID);
            if (gs == null) return;
            var dlg = new frmGoldsmithEntry(gs, 0);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDelete_Click(object? s, EventArgs e)
        {
            if (dgvGoldsmiths.CurrentRow?.DataBoundItem is not GoldsmithOutstanding ob) return;
            if (ob.RepaymentCount > 0)
            {
                MessageBox.Show("Cannot delete a goldsmith with repayment history.", "Cannot Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Delete goldsmith '{ob.GoldsmithName}'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _svc.Delete(ob.GoldsmithID);
                LoadData();
            }
        }

        private void BtnRepay_Click(object? s, EventArgs e)
        {
            if (dgvGoldsmiths.CurrentRow?.DataBoundItem is not GoldsmithOutstanding ob) return;
            if (ob.Status == "Settled")
            {
                MessageBox.Show("This goldsmith account is already settled.", "Already Settled",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var dlg = new frmGoldsmithRepayment(ob);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnViewLog_Click(object? s, EventArgs e)
        {
            int? goldsmithId = null;
            if (dgvGoldsmiths.CurrentRow?.DataBoundItem is GoldsmithOutstanding ob)
                goldsmithId = ob.GoldsmithID;
            var dlg = new frmGoldsmithRepaymentLog(goldsmithId);
            dlg.ShowDialog();
        }

        private Button MakeBtn(string text, int left, int top, Color bg, int width = 80)
        {
            var btn = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = width,
                Height = 35,
                BackColor = bg,
                ForeColor = Color.White,
                Font = new Font("Arial", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmGoldsmithEntry — Add/Edit Goldsmith
    // ════════════════════════════════════════════════════════════════════════
    public class frmGoldsmithEntry : Form
    {
        private TextBox txtName, txtLocation, txtPhone, txtNotes;
        private TextBox txtGold, txtSilver, txtAmount;
        private NumericUpDown nudSerialNo;
        private DateTimePicker dtpDate;
        private Button btnSave, btnCancel;
        private Goldsmith? _goldsmith;
        private readonly GoldsmithService _svc = new();

        public frmGoldsmithEntry(Goldsmith? goldsmith, int nextSerialNo)
        {
            _goldsmith = goldsmith;
            InitializeComponent(nextSerialNo);
            if (goldsmith != null) PopulateFields(goldsmith);
        }

        private void InitializeComponent(int nextSNo)
        {
            this.Text = _goldsmith == null ? "Add New Goldsmith" : "Edit Goldsmith";
            this.Size = new Size(520, 520); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.BackColor = Color.White;

            int y = 15;
            this.Controls.Add(MakeLabel("S.No *", y));
            nudSerialNo = new NumericUpDown
            {
                Left = 180,
                Top = y,
                Width = 300,
                Height = 30,
                Minimum = 1,
                Maximum = 9999,
                Value = nextSNo,
                Font = new Font("Arial", 11)
            };
            this.Controls.Add(nudSerialNo); y += 45;

            this.Controls.Add(MakeLabel("Goldsmith Name *", y));
            txtName = MakeTextBox(y, 300); this.Controls.Add(txtName); y += 45;

            this.Controls.Add(MakeLabel("Location", y));
            txtLocation = MakeTextBox(y, 300); this.Controls.Add(txtLocation); y += 45;

            this.Controls.Add(MakeLabel("Phone", y));
            txtPhone = MakeTextBox(y, 300); this.Controls.Add(txtPhone); y += 45;

            // Outstanding section header
            var lblOutstanding = new Label
            {
                Text = "═══  Original Outstanding (What I Owe)  ═══",
                Left = 15,
                Top = y,
                Width = 465,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(139, 69, 19),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblOutstanding); y += 30;

            this.Controls.Add(MakeLabel("Gold (grams)", y, Color.FromArgb(184, 134, 11)));
            txtGold = MakeTextBox(y, 300, "0"); this.Controls.Add(txtGold); y += 40;

            this.Controls.Add(MakeLabel("Silver (grams)", y, Color.FromArgb(128, 128, 128)));
            txtSilver = MakeTextBox(y, 300, "0"); this.Controls.Add(txtSilver); y += 40;

            this.Controls.Add(MakeLabel("Amount (₹)", y, Color.FromArgb(30, 113, 69)));
            txtAmount = MakeTextBox(y, 300, "0"); this.Controls.Add(txtAmount); y += 45;

            this.Controls.Add(MakeLabel("Balance Date", y));
            dtpDate = new DateTimePicker
            {
                Left = 180,
                Top = y,
                Width = 300,
                Font = new Font("Arial", 11),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            this.Controls.Add(dtpDate); y += 45;

            this.Controls.Add(MakeLabel("Notes", y));
            txtNotes = new TextBox
            {
                Left = 180,
                Top = y,
                Width = 300,
                Height = 50,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Arial", 10)
            };
            this.Controls.Add(txtNotes); y += 65;

            btnSave = new Button
            {
                Text = "💾  Save",
                Left = 180,
                Top = y,
                Width = 140,
                Height = 38,
                BackColor = Color.FromArgb(139, 69, 19),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Left = 340,
                Top = y,
                Width = 140,
                Height = 38,
                BackColor = Color.FromArgb(200, 200, 200),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            // Disable balance fields when editing
            if (_goldsmith != null)
            {
                txtGold.Enabled = false;
                txtSilver.Enabled = false;
                txtAmount.Enabled = false;
                txtGold.BackColor = Color.FromArgb(240, 240, 240);
                txtSilver.BackColor = Color.FromArgb(240, 240, 240);
                txtAmount.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void PopulateFields(Goldsmith g)
        {
            nudSerialNo.Value = g.SerialNo;
            txtName.Text = g.GoldsmithName;
            txtLocation.Text = g.Location ?? "";
            txtPhone.Text = g.PhoneNumber ?? "";
            txtGold.Text = g.OriginalGoldGrams.ToString("F3");
            txtSilver.Text = g.OriginalSilverGrams.ToString("F3");
            txtAmount.Text = g.OriginalAmountOwed.ToString("F2");
            txtNotes.Text = g.Notes ?? "";
            if (g.BalanceDate.HasValue) dtpDate.Value = g.BalanceDate.Value;
        }

        private void BtnSave_Click(object? s, EventArgs e)
        {
            var gs = _goldsmith ?? new Goldsmith();
            gs.SerialNo = (int)nudSerialNo.Value;
            gs.GoldsmithName = txtName.Text.Trim();
            gs.Location = string.IsNullOrWhiteSpace(txtLocation.Text) ? null : txtLocation.Text.Trim();
            gs.PhoneNumber = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
            gs.BalanceDate = dtpDate.Value.Date;
            gs.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

            if (_goldsmith == null) // Only set balances for new entries
            {
                if (!decimal.TryParse(txtGold.Text, out decimal gold) || gold < 0)
                {
                    MessageBox.Show("Please enter a valid gold weight.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtSilver.Text, out decimal silver) || silver < 0)
                {
                    MessageBox.Show("Please enter a valid silver weight.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount < 0)
                {
                    MessageBox.Show("Please enter a valid amount.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                gs.OriginalGoldGrams = gold;
                gs.OriginalSilverGrams = silver;
                gs.OriginalAmountOwed = amount;
            }

            var (valid, error) = _svc.Validate(gs);
            if (!valid)
            {
                MessageBox.Show(error, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _svc.Save(gs);
            this.DialogResult = DialogResult.OK;
        }

        private Label MakeLabel(string text, int top, Color? color = null) => new Label
        {
            Text = text,
            Left = 15,
            Top = top + 5,
            Width = 160,
            Height = 25,
            Font = new Font("Arial", 10, FontStyle.Bold),
            ForeColor = color ?? Color.FromArgb(139, 69, 19)
        };

        private TextBox MakeTextBox(int top, int width, string text = "") => new TextBox
        {
            Left = 180,
            Top = top,
            Width = width,
            Height = 30,
            Text = text,
            Font = new Font("Arial", 11),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmGoldsmithRepayment — Record Repayment
    // ════════════════════════════════════════════════════════════════════════
    public class frmGoldsmithRepayment : Form
    {
        private DateTimePicker dtpDate;
        private TextBox txtGold, txtSilver, txtAmount, txtParticulars, txtNotes;
        private ComboBox cmbMode;
        private Label lblGoldsmith, lblOutstandingGold, lblOutstandingSilver, lblOutstandingAmt;
        private Button btnSave, btnCancel;
        private readonly GoldsmithOutstanding _outstanding;
        private readonly GoldsmithService _svc = new();

        public frmGoldsmithRepayment(GoldsmithOutstanding outstanding)
        {
            _outstanding = outstanding;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "💰  Record Repayment";
            this.Size = new Size(500, 520); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.BackColor = Color.White;

            // Header panel showing goldsmith info
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.FromArgb(139, 69, 19),
                Padding = new Padding(15, 10, 15, 10)
            };
            lblGoldsmith = new Label
            {
                Text = $"🛠️  {_outstanding.GoldsmithName}",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Top = 10,
                Left = 15
            };
            lblOutstandingGold = new Label
            {
                Text = $"Gold: {_outstanding.OutstandingGold:F3} g",
                Font = new Font("Arial", 10),
                ForeColor = Color.FromArgb(255, 215, 0),
                AutoSize = true,
                Top = 45,
                Left = 15
            };
            lblOutstandingSilver = new Label
            {
                Text = $"Silver: {_outstanding.OutstandingSilver:F3} g",
                Font = new Font("Arial", 10),
                ForeColor = Color.FromArgb(200, 210, 220),
                AutoSize = true,
                Top = 45,
                Left = 180
            };
            lblOutstandingAmt = new Label
            {
                Text = $"Amount: ₹{_outstanding.OutstandingAmount:N0}",
                Font = new Font("Arial", 10),
                ForeColor = Color.FromArgb(150, 255, 150),
                AutoSize = true,
                Top = 45,
                Left = 340
            };
            pnlHeader.Controls.AddRange(new Control[] { lblGoldsmith, lblOutstandingGold, lblOutstandingSilver, lblOutstandingAmt });
            this.Controls.Add(pnlHeader);

            int y = 110;
            Add("Date *", ref y);
            dtpDate = new DateTimePicker
            {
                Left = 170,
                Top = y - 40,
                Width = 290,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = new Font("Arial", 11)
            };
            this.Controls.Add(dtpDate);

            Add("Gold Repaid (g)", ref y);
            txtGold = Txt(y - 40, 290, "0");
            txtGold.BackColor = Color.FromArgb(255, 250, 205);
            this.Controls.Add(txtGold);

            Add("Silver Repaid (g)", ref y);
            txtSilver = Txt(y - 40, 290, "0");
            txtSilver.BackColor = Color.FromArgb(245, 245, 245);
            this.Controls.Add(txtSilver);

            Add("Amount Paid (₹)", ref y);
            txtAmount = Txt(y - 40, 290, "0");
            txtAmount.BackColor = Color.FromArgb(220, 255, 220);
            this.Controls.Add(txtAmount);

            Add("Mode", ref y);
            cmbMode = new ComboBox
            {
                Left = 170,
                Top = y - 40,
                Width = 290,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 11)
            };
            cmbMode.Items.AddRange(new object[] { "", "Cash", "UPI", "Bank Transfer", "Gold Transfer", "Other" });
            cmbMode.SelectedIndex = 0;
            this.Controls.Add(cmbMode);

            Add("Particulars", ref y);
            txtParticulars = Txt(y - 40, 290); this.Controls.Add(txtParticulars);

            Add("Notes", ref y);
            txtNotes = new TextBox
            {
                Left = 170,
                Top = y - 40,
                Width = 290,
                Height = 50,
                Multiline = true,
                Font = new Font("Arial", 10)
            };
            this.Controls.Add(txtNotes); y += 20;

            btnSave = new Button
            {
                Text = "💾  Save Repayment",
                Left = 170,
                Top = y,
                Width = 150,
                Height = 40,
                BackColor = Color.FromArgb(30, 113, 69),
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Left = 330,
                Top = y,
                Width = 130,
                Height = 40,
                BackColor = Color.FromArgb(200, 200, 200),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void BtnSave_Click(object? s, EventArgs e)
        {
            if (!decimal.TryParse(txtGold.Text, out decimal gold) || gold < 0)
            {
                MessageBox.Show("Please enter a valid gold weight.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtSilver.Text, out decimal silver) || silver < 0)
            {
                MessageBox.Show("Please enter a valid silver weight.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount < 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate against outstanding
            if (gold > _outstanding.OutstandingGold)
            {
                MessageBox.Show($"Gold repayment ({gold:F3}g) cannot exceed outstanding ({_outstanding.OutstandingGold:F3}g).",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (silver > _outstanding.OutstandingSilver)
            {
                MessageBox.Show($"Silver repayment ({silver:F3}g) cannot exceed outstanding ({_outstanding.OutstandingSilver:F3}g).",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (amount > _outstanding.OutstandingAmount)
            {
                MessageBox.Show($"Amount repayment (₹{amount:N0}) cannot exceed outstanding (₹{_outstanding.OutstandingAmount:N0}).",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var repayment = new GoldsmithRepayment
            {
                GoldsmithID = _outstanding.GoldsmithID,
                RepaymentDate = dtpDate.Value.Date,
                GoldGrams = gold,
                SilverGrams = silver,
                AmountPaid = amount,
                Particulars = txtParticulars.Text.Trim(),
                Mode = cmbMode.SelectedItem?.ToString(),
                Notes = txtNotes.Text.Trim(),
            };

            var (valid, error) = _svc.ValidateRepayment(repayment);
            if (!valid)
            {
                MessageBox.Show(error, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _svc.SaveRepayment(repayment);
            this.DialogResult = DialogResult.OK;
        }

        private void Add(string label, ref int y)
        {
            this.Controls.Add(new Label
            {
                Text = label,
                Left = 15,
                Top = y + 5,
                Width = 150,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(139, 69, 19)
            });
            y += 45;
        }

        private TextBox Txt(int top, int width, string text = "") => new TextBox
        {
            Left = 170,
            Top = top,
            Width = width,
            Height = 30,
            Text = text,
            Font = new Font("Arial", 11),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // frmGoldsmithRepaymentLog — View Repayment History
    // ════════════════════════════════════════════════════════════════════════
    public class frmGoldsmithRepaymentLog : Form
    {
        private DataGridView dgv;
        private ComboBox cmbGoldsmith;
        private Button btnRefresh, btnDelete;
        private Label lblCount, lblTotalGold, lblTotalSilver, lblTotalAmt;
        private readonly GoldsmithService _svc = new();
        private readonly int? _initialGoldsmithId;

        public frmGoldsmithRepaymentLog(int? goldsmithId = null)
        {
            _initialGoldsmithId = goldsmithId;
            InitializeComponent();
            this.Load += (s, e) => LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "📋  Goldsmith Repayment Log";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 246, 250);

            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            var lblTitle = new Label
            {
                Text = "📋  Goldsmith Repayment History",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(139, 69, 19),
                AutoSize = true,
                Top = 10,
                Left = 0
            };

            var lblFilter = new Label
            {
                Text = "Filter by goldsmith:",
                AutoSize = true,
                Top = 52,
                Left = 0,
                Font = new Font("Arial", 10),
                ForeColor = Color.FromArgb(139, 69, 19)
            };

            cmbGoldsmith = new ComboBox
            {
                Left = 150,
                Top = 48,
                Width = 250,
                Height = 35,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };
            cmbGoldsmith.Items.Add("All Goldsmiths");
            foreach (var n in _svc.GetAllNames()) cmbGoldsmith.Items.Add(n);
            cmbGoldsmith.SelectedIndex = 0;

            // Pre-select goldsmith if provided
            if (_initialGoldsmithId.HasValue)
            {
                var gs = _svc.GetById(_initialGoldsmithId.Value);
                if (gs != null)
                {
                    var idx = cmbGoldsmith.Items.IndexOf(gs.GoldsmithName);
                    if (idx > 0) cmbGoldsmith.SelectedIndex = idx;
                }
            }
            cmbGoldsmith.SelectedIndexChanged += (s, e) => LoadData();

            btnRefresh = MakeBtn("🔄 Refresh", 420, 48, Color.FromArgb(100, 100, 100));
            btnDelete = MakeBtn("🗑 Delete", 515, 48, Color.FromArgb(192, 0, 0));
            btnRefresh.Click += (s, e) => LoadData();
            btnDelete.Click += BtnDelete_Click;

            pnlTop.Controls.AddRange(new Control[] { lblTitle, lblFilter, cmbGoldsmith, btnRefresh, btnDelete });

            var pnlBot = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(139, 69, 19),
                Padding = new Padding(10, 5, 10, 5)
            };
            lblCount = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 10,
                Top = 5
            };
            lblTotalGold = new Label
            {
                ForeColor = Color.FromArgb(255, 215, 0),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 10,
                Top = 27
            };
            lblTotalSilver = new Label
            {
                ForeColor = Color.FromArgb(200, 210, 220),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 250,
                Top = 27
            };
            lblTotalAmt = new Label
            {
                ForeColor = Color.FromArgb(150, 255, 150),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Left = 500,
                Top = 27
            };
            pnlBot.Controls.AddRange(new Control[] { lblCount, lblTotalGold, lblTotalSilver, lblTotalAmt });

            dgv = MakeGrid();

            this.Controls.AddRange(new Control[] { dgv, pnlTop, pnlBot });
        }

        private void LoadData()
        {
            try
            {
                int? goldsmithId = null;
                if (cmbGoldsmith.SelectedIndex > 0)
                {
                    var gs = _svc.GetByName(cmbGoldsmith.SelectedItem?.ToString()!);
                    goldsmithId = gs?.GoldsmithID;
                }

                var data = _svc.GetRepayments(goldsmithId);
                dgv.DataSource = null;
                dgv.Columns.Clear();
                dgv.DataSource = data;

                SetupColumns();

                lblCount.Text = $"Transactions: {data.Count}";
                lblTotalGold.Text = $"🥇 Total Gold Repaid: {data.Sum(x => x.GoldGrams):F3} g";
                lblTotalSilver.Text = $"🥈 Total Silver Repaid: {data.Sum(x => x.SilverGrams):F3} g";
                lblTotalAmt.Text = $"💵 Total Amount Repaid: ₹{data.Sum(x => x.AmountPaid):N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupColumns()
        {
            var map = new Dictionary<string, string>
            {
                ["RepaymentID"] = "ID",
                ["RepaymentDate"] = "Date",
                ["GoldsmithName"] = "Goldsmith",
                ["GoldGrams"] = "Gold (g)",
                ["SilverGrams"] = "Silver (g)",
                ["AmountPaid"] = "Amount (₹)",
                ["Mode"] = "Mode",
                ["Particulars"] = "Particulars",
                ["Notes"] = "Notes",
            };
            var hide = new[] { "GoldsmithID", "EnteredBy", "CreatedOn" };

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (hide.Contains(col.Name)) { col.Visible = false; continue; }
                if (map.ContainsKey(col.Name)) col.HeaderText = map[col.Name];

                if (col.Name == "GoldGrams" || col.Name == "SilverGrams")
                {
                    col.DefaultCellStyle.Format = "0.000";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (col.Name == "AmountPaid")
                {
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (col.Name == "RepaymentDate")
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void BtnDelete_Click(object? s, EventArgs e)
        {
            if (dgv.CurrentRow?.DataBoundItem is not GoldsmithRepayment r) return;
            if (MessageBox.Show($"Delete this repayment record?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _svc.DeleteRepayment(r.RepaymentID);
                LoadData();
            }
        }

        private DataGridView MakeGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Arial", 10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(139, 69, 19);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
            return g;
        }

        private Button MakeBtn(string text, int left, int top, Color bg)
        {
            var b = new Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 90,
                Height = 35,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
