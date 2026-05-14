# Ranga Jewellery Management System
## Setup & Installation Guide

---

## PREREQUISITES

1. **Windows PC** (Windows 10 or later)
2. **Visual Studio 2022** — Community edition (free)
   - Download: https://visualstudio.microsoft.com/downloads/
   - During install, select: **.NET desktop development** workload
3. **SQL Server Express** (free)
   - Download: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Choose "Express" edition
4. **SQL Server Management Studio (SSMS)** (free)
   - Download: https://aka.ms/ssmsfullsetup

---

## STEP 1 — Set Up the Database

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server (usually `.\SQLEXPRESS` or `localhost\SQLEXPRESS`)
3. Click **New Query**
4. Open and run: `Database\01_CreateDatabase.sql`
   - This creates the `RangaJewellery` database with all tables and views
5. Run: `Database\02_SeedData.sql`
   - This inserts all 54 gold + 30 silver ornament types

---

## STEP 2 — Configure Connection String

Open `RangaJewellery.UI\App.config` and update the connection string:

```xml
<add name="RangaJewellery"
     connectionString="Server=.\SQLEXPRESS;Database=RangaJewellery;Integrated Security=True;TrustServerCertificate=True;"
     providerName="Microsoft.Data.SqlClient" />
```

**Common server names:**
- SQL Server Express: `.\SQLEXPRESS` or `localhost\SQLEXPRESS`
- Full SQL Server: `.` or `localhost`
- Named instance: `COMPUTERNAME\INSTANCENAME`

---

## STEP 3 — Open & Build in Visual Studio

1. Open **Visual Studio 2022**
2. Click **File → Open → Project/Solution**
3. Browse to the `RangaJewellery` folder
4. Select `RangaJewellery.sln`
5. Click **Build → Build Solution** (or press `Ctrl+Shift+B`)
6. If NuGet packages are missing: **Tools → NuGet Package Manager → Restore NuGet Packages**
7. Press **F5** to run

---

## STEP 4 — First Login

Default credentials:
- **Username:** `admin`
- **Password:** `admin123`

---

## PROJECT STRUCTURE

```
RangaJewellery/
│
├── RangaJewellery.sln              ← Open this in Visual Studio
│
├── Database/
│   ├── 01_CreateDatabase.sql       ← Run first in SSMS
│   └── 02_SeedData.sql             ← Run second in SSMS
│
├── RangaJewellery.Models/          ← Entity classes (no dependencies)
│   └── Models.cs
│
├── RangaJewellery.DAL/             ← Database access layer
│   ├── DatabaseHelper.cs
│   └── Repositories.cs
│
├── RangaJewellery.BLL/             ← Business logic layer
│   └── BusinessLogic.cs
│
└── RangaJewellery.UI/              ← WinForms User Interface
    ├── Program.cs                  ← App entry point
    ├── App.config                  ← Connection string config
    └── Forms/
        ├── frmLogin.cs             ← Login screen
        ├── frmMain.cs              ← Main window with sidebar
        ├── frmDashboard.cs         ← Dashboard KPI cards
        └── AllForms.cs             ← All 7 module forms
```

---

## MODULES

| Module | Form | Description |
|--------|------|-------------|
| Dashboard | frmDashboard | Live KPIs — cash, locker, outstanding |
| Customers | frmCustomers | 168 customers, original balances, status |
| Payments Log | frmPaymentsLog | Auto from ledger Balance entries |
| Interest | frmInterest | Pledge calculator — Gold/Silver |
| Cash Ledger | frmLedger | Daily transactions + daily summary |
| Locker | frmLocker | Vault deposits and withdrawals |
| Stock | frmStock | 54 gold + 30 silver ornament tracking |
| Reports | frmReports | Export to Excel (requires EPPlus) |

---

## HOW PAYMENTS WORK (KEY FLOW)

```
Cash Ledger (Apr sheet)
  → Enter: Date | Particulars: "Balance - Lakshmi" | Category: Balance | IN: ₹5,000 | Customer: Lakshmi
         ↓
Payments Log
  → Auto-shows: Lakshmi | 28/04 | ₹5,000 | Outstanding After: ₹12,000
         ↓
Outstanding Balance
  → Lakshmi: ₹17,000 original → ₹5,000 paid → ₹12,000 outstanding → Status: Partial
```

---

## INTEREST CALCULATION RULES

| Condition | Rate |
|-----------|------|
| Days ≤ 31 | 0 months, no interest (pre-paid period) |
| Days > 31 | Months = CEILING((days−31) / 30) |
| Silver (any amount) | 4% per month |
| Gold ≤ ₹10,000 | 2.5% per month |
| Gold > ₹10,000 | 2.0% per month |

---

## TROUBLESHOOTING

**"Cannot connect to database"**
- Check SQL Server is running: Windows Services → SQL Server (SQLEXPRESS) → Started
- Verify server name in App.config matches your SQL Server instance

**"Login failed"**
- Ensure 01_CreateDatabase.sql was run successfully (creates default admin user)
- Default: admin / admin123

**Build errors — missing packages**
- Right-click Solution → Restore NuGet Packages
- Check internet connection (NuGet downloads from internet)

**EPPlus license error**
- Add this to Program.cs before Application.Run():
  `EPPlus.ExcelPackage.LicenseContext = EPPlus.LicenseContext.NonCommercial;`

---

## ADDING YOUR 168 CUSTOMERS

After setup, go to **Customers** module and click **➕ Add** to enter each customer.
Or, run a SQL INSERT script in SSMS to bulk-import from your Excel file.

---

*Ranga Jewellery Management System v2.0 — Built with .NET 8 WinForms + SQL Server*
