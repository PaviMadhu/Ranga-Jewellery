// RangaJewellery.DAL/Repositories.cs
// All data access repositories

using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using RangaJewellery.Models;

namespace RangaJewellery.DAL
{
    // ════════════════════════════════════════════════════════════════════════
    // CustomerRepository
    // ════════════════════════════════════════════════════════════════════════
    public class CustomerRepository
    {
        public List<Customer> GetAll()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_Customers WHERE IsActive=1 ORDER BY SerialNo");
            var list = new List<Customer>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapCustomer(row));
            return list;
        }

        public Customer? GetById(int id)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_Customers WHERE CustomerID=@id",
                new SqlParameter("@id", id));
            return dt.Rows.Count > 0 ? MapCustomer(dt.Rows[0]) : null;
        }

        public Customer? GetByName(string name)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_Customers WHERE CustomerName=@name AND IsActive=1",
                new SqlParameter("@name", name));
            return dt.Rows.Count > 0 ? MapCustomer(dt.Rows[0]) : null;
        }

        public List<string> GetAllNames()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT CustomerName FROM tbl_Customers WHERE IsActive=1 ORDER BY CustomerName");
            var list = new List<string>();
            foreach (DataRow row in dt.Rows)
                list.Add(row["CustomerName"].ToString()!);
            return list;
        }

        public int Save(Customer c)
        {
            if (c.CustomerID == 0)
            {
                var id = DatabaseHelper.ExecuteScalar(@"
                    INSERT INTO tbl_Customers 
                        (SerialNo, CustomerName, Location, OriginalBalance, BalanceDate, PhoneNumber, Notes)
                    VALUES (@sno, @name, @loc, @bal, @bdate, @phone, @notes);
                    SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@sno",   c.SerialNo),
                    new SqlParameter("@name",  c.CustomerName),
                    new SqlParameter("@loc",   (object?)c.Location ?? DBNull.Value),
                    new SqlParameter("@bal",   c.OriginalBalance),
                    new SqlParameter("@bdate", (object?)c.BalanceDate ?? DBNull.Value),
                    new SqlParameter("@phone", (object?)c.PhoneNumber ?? DBNull.Value),
                    new SqlParameter("@notes", (object?)c.Notes ?? DBNull.Value));
                return Convert.ToInt32(id);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE tbl_Customers SET
                        SerialNo=@sno, CustomerName=@name, Location=@loc,
                        BalanceDate=@bdate, PhoneNumber=@phone, Notes=@notes
                    WHERE CustomerID=@id",
                    new SqlParameter("@sno",   c.SerialNo),
                    new SqlParameter("@name",  c.CustomerName),
                    new SqlParameter("@loc",   (object?)c.Location ?? DBNull.Value),
                    new SqlParameter("@bdate", (object?)c.BalanceDate ?? DBNull.Value),
                    new SqlParameter("@phone", (object?)c.PhoneNumber ?? DBNull.Value),
                    new SqlParameter("@notes", (object?)c.Notes ?? DBNull.Value),
                    new SqlParameter("@id",    c.CustomerID));
                return c.CustomerID;
            }
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE tbl_Customers SET IsActive=0 WHERE CustomerID=@id",
                new SqlParameter("@id", id));
        }

        public List<OutstandingBalance> GetOutstandingBalances(string? filter = null)
        {
            string sql = "SELECT * FROM vw_OutstandingBalance";
            if (!string.IsNullOrEmpty(filter))
                sql += " WHERE Status=@filter";
            sql += " ORDER BY SerialNo";

            var dt = string.IsNullOrEmpty(filter)
                ? DatabaseHelper.ExecuteQuery(sql)
                : DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@filter", filter));

            var list = new List<OutstandingBalance>();
            foreach (DataRow row in dt.Rows)
                list.Add(new OutstandingBalance
                {
                    CustomerID      = (int)row["CustomerID"],
                    SerialNo        = (int)row["SerialNo"],
                    CustomerName    = row["CustomerName"].ToString()!,
                    Location        = row["Location"] == DBNull.Value ? null : row["Location"].ToString(),
                    OriginalBalance = (decimal)row["OriginalBalance"],
                    TotalPaid       = (decimal)row["TotalPaid"],
                    Outstanding     = (decimal)row["Outstanding"],
                    Status          = row["Status"].ToString()!,
                    LastPaymentDate = row["LastPaymentDate"] == DBNull.Value ? null : (DateTime?)row["LastPaymentDate"],
                    PaymentCount    = (int)row["PaymentCount"],
                });
            return list;
        }

        private Customer MapCustomer(DataRow row) => new Customer
        {
            CustomerID      = (int)row["CustomerID"],
            SerialNo        = (int)row["SerialNo"],
            CustomerName    = row["CustomerName"].ToString()!,
            Location        = row["Location"] == DBNull.Value ? null : row["Location"].ToString(),
            OriginalBalance = (decimal)row["OriginalBalance"],
            BalanceDate     = row["BalanceDate"] == DBNull.Value ? null : (DateTime?)row["BalanceDate"],
            PhoneNumber     = row["PhoneNumber"] == DBNull.Value ? null : row["PhoneNumber"].ToString(),
            Notes           = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
            IsActive        = (bool)row["IsActive"],
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // LedgerRepository
    // ════════════════════════════════════════════════════════════════════════
    public class LedgerRepository
    {
        public List<LedgerTransaction> GetByMonthYear(int month, int year)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_LedgerTransactions WHERE Month=@m AND Year=@y ORDER BY TransDate, TransactionID",
                new SqlParameter("@m", month),
                new SqlParameter("@y", year));
            var list = new List<LedgerTransaction>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapLedger(row));
            return list;
        }

        public List<LedgerTransaction> GetByDate(DateTime date)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_LedgerTransactions WHERE TransDate=@d ORDER BY TransactionID",
                new SqlParameter("@d", date.Date));
            var list = new List<LedgerTransaction>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapLedger(row));
            return list;
        }

        public decimal GetLastBalance(DateTime forDate, int month, int year, int excludeId = 0)
        {
            // Look at same-date previous rows AND any prior date rows
            var result = DatabaseHelper.ExecuteScalar(@"
                SELECT TOP 1 RemainingBal FROM tbl_LedgerTransactions
                WHERE Month=@m AND Year=@y
                  AND RemainingBal IS NOT NULL
                  AND (TransDate < @d OR (TransDate = @d AND TransactionID < @excl))
                ORDER BY TransDate DESC, TransactionID DESC",
                new SqlParameter("@m",    month),
                new SqlParameter("@y",    year),
                new SqlParameter("@d",    forDate.Date),
                new SqlParameter("@excl", excludeId == 0 ? int.MaxValue : excludeId));
            return result == null ? 0 : (decimal)result;
        }

        public void RecalculateBalances(int month, int year)
        {
            var rows = GetByMonthYear(month, year);
            decimal running = 0;
            foreach (var t in rows)
            {
                running = running + t.IN_Amount - t.OUT_Amount - t.ToLocker;
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE tbl_LedgerTransactions SET RemainingBal=@bal WHERE TransactionID=@id",
                    new SqlParameter("@bal", running),
                    new SqlParameter("@id",  t.TransactionID));
            }
        }

        public int Save(LedgerTransaction t)
        {
            t.Month = t.TransDate.Month;
            t.Year  = t.TransDate.Year;

            if (t.TransactionID == 0)
            {
                var id = DatabaseHelper.ExecuteScalar(@"
                    INSERT INTO tbl_LedgerTransactions
                        (TransDate, Month, Year, Particulars, Category, Mode,
                         IN_Amount, OUT_Amount, ToLocker, RemainingBal, Notes, CustomerName, CustomerID, EnteredBy)
                    VALUES (@d,@m,@y,@p,@cat,@mode,@in,@out,@lok,@rem,@notes,@cust,@custid,@by);
                    SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@d",      t.TransDate),
                    new SqlParameter("@m",      t.Month),
                    new SqlParameter("@y",      t.Year),
                    new SqlParameter("@p",      t.Particulars),
                    new SqlParameter("@cat",    t.Category),
                    new SqlParameter("@mode",   (object?)t.Mode ?? DBNull.Value),
                    new SqlParameter("@in",     t.IN_Amount),
                    new SqlParameter("@out",    t.OUT_Amount),
                    new SqlParameter("@lok",    t.ToLocker),
                    new SqlParameter("@rem",    (object?)t.RemainingBal ?? DBNull.Value),
                    new SqlParameter("@notes",  (object?)t.Notes ?? DBNull.Value),
                    new SqlParameter("@cust",   (object?)t.CustomerName ?? DBNull.Value),
                    new SqlParameter("@custid", (object?)t.CustomerID ?? DBNull.Value),
                    new SqlParameter("@by",     (object?)t.EnteredBy ?? DBNull.Value));
                return Convert.ToInt32(id);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE tbl_LedgerTransactions SET
                        TransDate=@d, Month=@m, Year=@y, Particulars=@p, Category=@cat,
                        Mode=@mode, IN_Amount=@in, OUT_Amount=@out, ToLocker=@lok,
                        RemainingBal=@rem, Notes=@notes, CustomerName=@cust, CustomerID=@custid
                    WHERE TransactionID=@id",
                    new SqlParameter("@d",      t.TransDate),
                    new SqlParameter("@m",      t.Month),
                    new SqlParameter("@y",      t.Year),
                    new SqlParameter("@p",      t.Particulars),
                    new SqlParameter("@cat",    t.Category),
                    new SqlParameter("@mode",   (object?)t.Mode ?? DBNull.Value),
                    new SqlParameter("@in",     t.IN_Amount),
                    new SqlParameter("@out",    t.OUT_Amount),
                    new SqlParameter("@lok",    t.ToLocker),
                    new SqlParameter("@rem",    (object?)t.RemainingBal ?? DBNull.Value),
                    new SqlParameter("@notes",  (object?)t.Notes ?? DBNull.Value),
                    new SqlParameter("@cust",   (object?)t.CustomerName ?? DBNull.Value),
                    new SqlParameter("@custid", (object?)t.CustomerID ?? DBNull.Value),
                    new SqlParameter("@id",     t.TransactionID));
                return t.TransactionID;
            }
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM tbl_LedgerTransactions WHERE TransactionID=@id",
                new SqlParameter("@id", id));
        }

        public List<DailyCashSummary> GetDailySummary(int month, int year)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM vw_DailyCashSummary WHERE Month=@m AND Year=@y ORDER BY TransDate",
                new SqlParameter("@m", month),
                new SqlParameter("@y", year));
            var list = new List<DailyCashSummary>();
            foreach (DataRow row in dt.Rows)
                list.Add(new DailyCashSummary
                {
                    TransDate   = (DateTime)row["TransDate"],
                    Month       = (int)row["Month"],
                    Year        = (int)row["Year"],
                    TotalIN     = (decimal)row["TotalIN"],
                    TotalOUT    = (decimal)row["TotalOUT"],
                    TotalLocker = (decimal)row["TotalLocker"],
                    NetCash     = (decimal)row["NetCash"],
                    TxnCount    = (int)row["TxnCount"],
                });
            return list;
        }

        public List<PaymentLogEntry> GetPaymentsLog(string? customerName = null)
        {
            string sql = "SELECT * FROM vw_PaymentsLog";
            DataTable dt;
            if (!string.IsNullOrEmpty(customerName))
            {
                sql += " WHERE CustomerName=@name ORDER BY PaymentDate, TransactionID";
                dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@name", customerName));
            }
            else
            {
                sql += " ORDER BY PaymentDate, TransactionID";
                dt = DatabaseHelper.ExecuteQuery(sql);
            }

            var list = new List<PaymentLogEntry>();
            decimal runningPaid = 0;
            string? lastCust = null;

            foreach (DataRow row in dt.Rows)
            {
                var custName = row["CustomerName"].ToString()!;
                if (custName != lastCust) { runningPaid = 0; lastCust = custName; }

                var origBal = row["OriginalBalance"] == DBNull.Value ? 0 : (decimal)row["OriginalBalance"];
                var paid    = (decimal)row["AmountPaid"];
                runningPaid += paid;

                list.Add(new PaymentLogEntry
                {
                    TransactionID   = (int)row["TransactionID"],
                    PaymentDate     = (DateTime)row["PaymentDate"],
                    CustomerName    = custName,
                    Location        = row["Location"] == DBNull.Value ? null : row["Location"].ToString(),
                    OriginalBalance = origBal,
                    AmountPaid      = paid,
                    Particulars     = row["Particulars"] == DBNull.Value ? null : row["Particulars"].ToString(),
                    MonthSource     = row["MonthSource"] == DBNull.Value ? null : row["MonthSource"].ToString(),
                    OutstandingAfter = Math.Max(0, origBal - runningPaid),
                });
            }
            return list;
        }

        private LedgerTransaction MapLedger(DataRow row) => new LedgerTransaction
        {
            TransactionID = (int)row["TransactionID"],
            TransDate     = (DateTime)row["TransDate"],
            Month         = (int)row["Month"],
            Year          = (int)row["Year"],
            Particulars   = row["Particulars"].ToString()!,
            Category      = row["Category"].ToString()!,
            Mode          = row["Mode"] == DBNull.Value ? null : row["Mode"].ToString(),
            IN_Amount     = (decimal)row["IN_Amount"],
            OUT_Amount    = (decimal)row["OUT_Amount"],
            ToLocker      = (decimal)row["ToLocker"],
            RemainingBal  = row["RemainingBal"] == DBNull.Value ? null : (decimal?)row["RemainingBal"],
            Notes         = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
            CustomerName  = row["CustomerName"] == DBNull.Value ? null : row["CustomerName"].ToString(),
            CustomerID    = row["CustomerID"] == DBNull.Value ? null : (int?)row["CustomerID"],
            EnteredBy     = row["EnteredBy"] == DBNull.Value ? null : row["EnteredBy"].ToString(),
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // LockerRepository
    // ════════════════════════════════════════════════════════════════════════
    public class LockerRepository
    {
        public List<LockerTransaction> GetAll(DateTime? from = null, DateTime? to = null)
        {
            string sql = "SELECT * FROM tbl_LockerRegister WHERE 1=1";
            var ps = new List<SqlParameter>();
            if (from.HasValue) { sql += " AND TxnDate >= @from"; ps.Add(new SqlParameter("@from", from.Value)); }
            if (to.HasValue)   { sql += " AND TxnDate <= @to";   ps.Add(new SqlParameter("@to",   to.Value)); }
            sql += " ORDER BY TxnDate, LockerTxnID";

            var dt   = DatabaseHelper.ExecuteQuery(sql, ps.ToArray());
            var list = new List<LockerTransaction>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapLocker(row));
            return list;
        }

        public decimal GetCurrentBalance()
        {
            var result = DatabaseHelper.ExecuteScalar(@"
                SELECT ISNULL(SUM(CASE WHEN TxnType='Deposit' THEN Amount ELSE -Amount END), 0)
                FROM tbl_LockerRegister");
            return result == null ? 0 : (decimal)result;
        }

        public int Save(LockerTransaction t)
        {
            // Compute running balance
            decimal current = GetCurrentBalance();
            t.RunningBalance = t.TxnType == "Deposit"
                ? current + t.Amount
                : current - t.Amount;

            if (t.LockerTxnID == 0)
            {
                var id = DatabaseHelper.ExecuteScalar(@"
                    INSERT INTO tbl_LockerRegister
                        (TxnDate, TxnType, Amount, RunningBalance, Reference, Notes, EnteredBy)
                    VALUES (@d, @type, @amt, @bal, @ref, @notes, @by);
                    SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@d",     t.TxnDate),
                    new SqlParameter("@type",  t.TxnType),
                    new SqlParameter("@amt",   t.Amount),
                    new SqlParameter("@bal",   t.RunningBalance),
                    new SqlParameter("@ref",   (object?)t.Reference ?? DBNull.Value),
                    new SqlParameter("@notes", (object?)t.Notes ?? DBNull.Value),
                    new SqlParameter("@by",    (object?)t.EnteredBy ?? DBNull.Value));
                return Convert.ToInt32(id);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE tbl_LockerRegister SET
                        TxnDate=@d, TxnType=@type, Amount=@amt, Reference=@ref, Notes=@notes
                    WHERE LockerTxnID=@id",
                    new SqlParameter("@d",    t.TxnDate),
                    new SqlParameter("@type", t.TxnType),
                    new SqlParameter("@amt",  t.Amount),
                    new SqlParameter("@ref",  (object?)t.Reference ?? DBNull.Value),
                    new SqlParameter("@notes",(object?)t.Notes ?? DBNull.Value),
                    new SqlParameter("@id",   t.LockerTxnID));
                return t.LockerTxnID;
            }
        }

        private LockerTransaction MapLocker(DataRow row) => new LockerTransaction
        {
            LockerTxnID    = (int)row["LockerTxnID"],
            TxnDate        = (DateTime)row["TxnDate"],
            TxnType        = row["TxnType"].ToString()!,
            Amount         = (decimal)row["Amount"],
            RunningBalance = row["RunningBalance"] == DBNull.Value ? 0 : (decimal)row["RunningBalance"],
            Reference      = row["Reference"] == DBNull.Value ? null : row["Reference"].ToString(),
            Notes          = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
            EnteredBy      = row["EnteredBy"] == DBNull.Value ? null : row["EnteredBy"].ToString(),
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // InterestRepository
    // ════════════════════════════════════════════════════════════════════════
    public class InterestRepository
    {
        public List<InterestPledge> GetAll(string? status = null)
        {
            string sql = "SELECT * FROM tbl_InterestPledges WHERE 1=1";
            var ps = new List<SqlParameter>();
            if (!string.IsNullOrEmpty(status)) { sql += " AND Status=@s"; ps.Add(new SqlParameter("@s", status)); }
            sql += " ORDER BY PledgeDate DESC";

            var dt   = DatabaseHelper.ExecuteQuery(sql, ps.ToArray());
            var list = new List<InterestPledge>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapPledge(row));
            return list;
        }

        public int Save(InterestPledge p)
        {
            if (p.PledgeID == 0)
            {
                var id = DatabaseHelper.ExecuteScalar(@"
                    INSERT INTO tbl_InterestPledges
                        (CustomerID, CustomerName, Location, MetalType, Principal, PledgeDate,
                         ReleaseDate, DaysElapsed, MonthsElapsed, InterestRate, InterestAmt, TotalDue, Status, Notes)
                    VALUES (@cid,@cname,@loc,@metal,@prin,@pdate,@rdate,@days,@months,@rate,@int,@total,@stat,@notes);
                    SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@cid",    (object?)p.CustomerID ?? DBNull.Value),
                    new SqlParameter("@cname",  p.CustomerName),
                    new SqlParameter("@loc",    (object?)p.Location ?? DBNull.Value),
                    new SqlParameter("@metal",  p.MetalType),
                    new SqlParameter("@prin",   p.Principal),
                    new SqlParameter("@pdate",  p.PledgeDate),
                    new SqlParameter("@rdate",  (object?)p.ReleaseDate ?? DBNull.Value),
                    new SqlParameter("@days",   p.DaysElapsed),
                    new SqlParameter("@months", p.MonthsElapsed),
                    new SqlParameter("@rate",   p.InterestRate),
                    new SqlParameter("@int",    p.InterestAmt),
                    new SqlParameter("@total",  p.TotalDue),
                    new SqlParameter("@stat",   p.Status),
                    new SqlParameter("@notes",  (object?)p.Notes ?? DBNull.Value));
                return Convert.ToInt32(id);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE tbl_InterestPledges SET
                        CustomerName=@cname, Location=@loc, MetalType=@metal, Principal=@prin,
                        PledgeDate=@pdate, ReleaseDate=@rdate, DaysElapsed=@days,
                        MonthsElapsed=@months, InterestRate=@rate, InterestAmt=@int,
                        TotalDue=@total, Status=@stat, Notes=@notes
                    WHERE PledgeID=@id",
                    new SqlParameter("@cname",  p.CustomerName),
                    new SqlParameter("@loc",    (object?)p.Location ?? DBNull.Value),
                    new SqlParameter("@metal",  p.MetalType),
                    new SqlParameter("@prin",   p.Principal),
                    new SqlParameter("@pdate",  p.PledgeDate),
                    new SqlParameter("@rdate",  (object?)p.ReleaseDate ?? DBNull.Value),
                    new SqlParameter("@days",   p.DaysElapsed),
                    new SqlParameter("@months", p.MonthsElapsed),
                    new SqlParameter("@rate",   p.InterestRate),
                    new SqlParameter("@int",    p.InterestAmt),
                    new SqlParameter("@total",  p.TotalDue),
                    new SqlParameter("@stat",   p.Status),
                    new SqlParameter("@notes",  (object?)p.Notes ?? DBNull.Value),
                    new SqlParameter("@id",     p.PledgeID));
                return p.PledgeID;
            }
        }

        private InterestPledge MapPledge(DataRow row) => new InterestPledge
        {
            PledgeID      = (int)row["PledgeID"],
            CustomerID    = row["CustomerID"] == DBNull.Value ? null : (int?)row["CustomerID"],
            CustomerName  = row["CustomerName"].ToString()!,
            Location      = row["Location"] == DBNull.Value ? null : row["Location"].ToString(),
            MetalType     = row["MetalType"].ToString()!,
            Principal     = (decimal)row["Principal"],
            PledgeDate    = (DateTime)row["PledgeDate"],
            ReleaseDate   = row["ReleaseDate"] == DBNull.Value ? null : (DateTime?)row["ReleaseDate"],
            DaysElapsed   = row["DaysElapsed"] == DBNull.Value ? 0 : (int)row["DaysElapsed"],
            MonthsElapsed = row["MonthsElapsed"] == DBNull.Value ? 0 : (int)row["MonthsElapsed"],
            InterestRate  = row["InterestRate"] == DBNull.Value ? 0 : (decimal)row["InterestRate"],
            InterestAmt   = row["InterestAmt"] == DBNull.Value ? 0 : (decimal)row["InterestAmt"],
            TotalDue      = row["TotalDue"] == DBNull.Value ? 0 : (decimal)row["TotalDue"],
            Status        = row["Status"].ToString()!,
            Notes         = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
        };
    }

    // ════════════════════════════════════════════════════════════════════════
    // StockRepository
    // ════════════════════════════════════════════════════════════════════════
    public class StockRepository
    {
        public List<CurrentStock> GetCurrentStock(string? metalType = null)
        {
            string sql = "SELECT * FROM vw_CurrentStock";
            DataTable dt;
            if (!string.IsNullOrEmpty(metalType))
            {
                sql += " WHERE MetalType=@m ORDER BY DisplayOrder";
                dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@m", metalType));
            }
            else
            {
                sql += " ORDER BY MetalType, DisplayOrder";
                dt = DatabaseHelper.ExecuteQuery(sql);
            }

            var list = new List<CurrentStock>();
            foreach (DataRow row in dt.Rows)
                list.Add(new CurrentStock
                {
                    OrnamentID     = (int)row["OrnamentID"],
                    MetalType      = row["MetalType"].ToString()!,
                    OrnamentName   = row["OrnamentName"].ToString()!,
                    ContainerLabel = row["ContainerLabel"] == DBNull.Value ? null : row["ContainerLabel"].ToString(),
                    Purity         = row["Purity"] == DBNull.Value ? null : row["Purity"].ToString(),
                    OpeningStock   = (decimal)row["OpeningStock"],
                    TotalAdded     = (decimal)row["TotalAdded"],
                    TotalSold      = (decimal)row["TotalSold"],
                    CurrentStockQty= (decimal)row["CurrentStock"],
                    LowStockAlert  = row["LowStockAlert"] == DBNull.Value ? 0 : (decimal)row["LowStockAlert"],
                    StockStatus    = row["StockStatus"].ToString()!,
                });
            return list;
        }

        public List<string> GetOrnamentNames(string? metalType = null)
        {
            string sql = "SELECT OrnamentName FROM tbl_OrnamentMaster WHERE IsActive=1";
            DataTable dt;
            if (!string.IsNullOrEmpty(metalType))
            {
                sql += " AND MetalType=@m ORDER BY DisplayOrder";
                dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@m", metalType));
            }
            else
            {
                sql += " ORDER BY MetalType, DisplayOrder";
                dt = DatabaseHelper.ExecuteQuery(sql);
            }
            var list = new List<string>();
            foreach (DataRow row in dt.Rows)
                list.Add(row["OrnamentName"].ToString()!);
            return list;
        }

        public OrnamentMaster? GetOrnamentByName(string name)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_OrnamentMaster WHERE OrnamentName=@n AND IsActive=1",
                new SqlParameter("@n", name));
            if (dt.Rows.Count == 0) return null;
            var row = dt.Rows[0];
            return new OrnamentMaster
            {
                OrnamentID    = (int)row["OrnamentID"],
                MetalType     = row["MetalType"].ToString()!,
                OrnamentName  = row["OrnamentName"].ToString()!,
                ContainerLabel= row["ContainerLabel"] == DBNull.Value ? null : row["ContainerLabel"].ToString(),
                Purity        = row["Purity"] == DBNull.Value ? null : row["Purity"].ToString(),
                OpeningStock  = (decimal)row["OpeningStock"],
                LowStockAlert = row["LowStockAlert"] == DBNull.Value ? 5 : (decimal)row["LowStockAlert"],
            };
        }

        public decimal GetCurrentStockWeight(int ornamentId)
        {
            var result = DatabaseHelper.ExecuteScalar(
                "SELECT CurrentStock FROM vw_CurrentStock WHERE OrnamentID=@id",
                new SqlParameter("@id", ornamentId));
            return result == null ? 0 : (decimal)result;
        }

        public List<StockTransaction> GetTransactions(int? ornamentId = null, DateTime? from = null, DateTime? to = null)
        {
            string sql = @"
                SELECT st.*, om.OrnamentName, om.MetalType
                FROM tbl_StockTransactions st
                JOIN tbl_OrnamentMaster om ON st.OrnamentID = om.OrnamentID
                WHERE 1=1";
            var ps = new List<SqlParameter>();
            if (ornamentId.HasValue) { sql += " AND st.OrnamentID=@oid"; ps.Add(new SqlParameter("@oid", ornamentId.Value)); }
            if (from.HasValue) { sql += " AND st.TxnDate>=@from"; ps.Add(new SqlParameter("@from", from.Value)); }
            if (to.HasValue)   { sql += " AND st.TxnDate<=@to";   ps.Add(new SqlParameter("@to",   to.Value)); }
            sql += " ORDER BY st.TxnDate DESC, st.StockTxnID DESC";

            var dt = DatabaseHelper.ExecuteQuery(sql, ps.ToArray());
            var list = new List<StockTransaction>();
            foreach (DataRow row in dt.Rows)
                list.Add(new StockTransaction
                {
                    StockTxnID   = (int)row["StockTxnID"],
                    OrnamentID   = (int)row["OrnamentID"],
                    OrnamentName = row["OrnamentName"].ToString()!,
                    MetalType    = row["MetalType"].ToString()!,
                    TxnDate      = (DateTime)row["TxnDate"],
                    TxnType      = row["TxnType"].ToString()!,
                    WeightGrams  = (decimal)row["WeightGrams"],
                    CustomerName = row["CustomerName"] == DBNull.Value ? null : row["CustomerName"].ToString(),
                    SupplierName = row["SupplierName"] == DBNull.Value ? null : row["SupplierName"].ToString(),
                    RatePerGram  = row["RatePerGram"] == DBNull.Value ? null : (decimal?)row["RatePerGram"],
                    TotalValue   = row["TotalValue"] == DBNull.Value ? null : (decimal?)row["TotalValue"],
                    Notes        = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
                });
            return list;
        }

        public int SaveTransaction(StockTransaction t)
        {
            var id = DatabaseHelper.ExecuteScalar(@"
                INSERT INTO tbl_StockTransactions
                    (OrnamentID, TxnDate, TxnType, WeightGrams, CustomerName, SupplierName, RatePerGram, TotalValue, Notes, EnteredBy)
                VALUES (@oid,@d,@type,@wt,@cust,@supp,@rate,@val,@notes,@by);
                SELECT SCOPE_IDENTITY();",
                new SqlParameter("@oid",   t.OrnamentID),
                new SqlParameter("@d",     t.TxnDate),
                new SqlParameter("@type",  t.TxnType),
                new SqlParameter("@wt",    t.WeightGrams),
                new SqlParameter("@cust",  (object?)t.CustomerName ?? DBNull.Value),
                new SqlParameter("@supp",  (object?)t.SupplierName ?? DBNull.Value),
                new SqlParameter("@rate",  (object?)t.RatePerGram ?? DBNull.Value),
                new SqlParameter("@val",   (object?)t.TotalValue ?? DBNull.Value),
                new SqlParameter("@notes", (object?)t.Notes ?? DBNull.Value),
                new SqlParameter("@by",    (object?)t.EnteredBy ?? DBNull.Value));
            return Convert.ToInt32(id);
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // UserRepository
    // ════════════════════════════════════════════════════════════════════════
    public class UserRepository
    {
        public User? Authenticate(string username, string passwordHash)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_Users WHERE Username=@u AND PasswordHash=@p AND IsActive=1",
                new SqlParameter("@u", username),
                new SqlParameter("@p", passwordHash));
            if (dt.Rows.Count == 0) return null;

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE tbl_Users SET LastLogin=GETDATE() WHERE Username=@u",
                new SqlParameter("@u", username));

            var row = dt.Rows[0];
            return new User
            {
                UserID   = (int)row["UserID"],
                Username = row["Username"].ToString()!,
                FullName = row["FullName"].ToString()!,
                Role     = row["Role"].ToString()!,
            };
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // GoldsmithRepository
    // ════════════════════════════════════════════════════════════════════════
    public class GoldsmithRepository
    {
        public List<Goldsmith> GetAll()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_Goldsmiths WHERE IsActive=1 ORDER BY SerialNo");
            var list = new List<Goldsmith>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapGoldsmith(row));
            return list;
        }

        public Goldsmith? GetById(int id)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_Goldsmiths WHERE GoldsmithID=@id",
                new SqlParameter("@id", id));
            return dt.Rows.Count > 0 ? MapGoldsmith(dt.Rows[0]) : null;
        }

        public Goldsmith? GetByName(string name)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM tbl_Goldsmiths WHERE GoldsmithName=@name AND IsActive=1",
                new SqlParameter("@name", name));
            return dt.Rows.Count > 0 ? MapGoldsmith(dt.Rows[0]) : null;
        }

        public List<string> GetAllNames()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT GoldsmithName FROM tbl_Goldsmiths WHERE IsActive=1 ORDER BY GoldsmithName");
            var list = new List<string>();
            foreach (DataRow row in dt.Rows)
                list.Add(row["GoldsmithName"].ToString()!);
            return list;
        }

        public int Save(Goldsmith g)
        {
            if (g.GoldsmithID == 0)
            {
                var id = DatabaseHelper.ExecuteScalar(@"
                    INSERT INTO tbl_Goldsmiths 
                        (SerialNo, GoldsmithName, Location, PhoneNumber, 
                         OriginalGoldGrams, OriginalSilverGrams, OriginalAmountOwed, 
                         BalanceDate, Notes, EnteredBy)
                    VALUES (@sno, @name, @loc, @phone, @gold, @silver, @amt, @bdate, @notes, @by);
                    SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@sno", g.SerialNo),
                    new SqlParameter("@name", g.GoldsmithName),
                    new SqlParameter("@loc", (object?)g.Location ?? DBNull.Value),
                    new SqlParameter("@phone", (object?)g.PhoneNumber ?? DBNull.Value),
                    new SqlParameter("@gold", g.OriginalGoldGrams),
                    new SqlParameter("@silver", g.OriginalSilverGrams),
                    new SqlParameter("@amt", g.OriginalAmountOwed),
                    new SqlParameter("@bdate", (object?)g.BalanceDate ?? DBNull.Value),
                    new SqlParameter("@notes", (object?)g.Notes ?? DBNull.Value),
                    new SqlParameter("@by", (object?)g.EnteredBy ?? DBNull.Value));
                return Convert.ToInt32(id);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE tbl_Goldsmiths SET
                        SerialNo=@sno, GoldsmithName=@name, Location=@loc, PhoneNumber=@phone,
                        BalanceDate=@bdate, Notes=@notes
                    WHERE GoldsmithID=@id",
                    new SqlParameter("@sno", g.SerialNo),
                    new SqlParameter("@name", g.GoldsmithName),
                    new SqlParameter("@loc", (object?)g.Location ?? DBNull.Value),
                    new SqlParameter("@phone", (object?)g.PhoneNumber ?? DBNull.Value),
                    new SqlParameter("@bdate", (object?)g.BalanceDate ?? DBNull.Value),
                    new SqlParameter("@notes", (object?)g.Notes ?? DBNull.Value),
                    new SqlParameter("@id", g.GoldsmithID));
                return g.GoldsmithID;
            }
        }

        public void Delete(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE tbl_Goldsmiths SET IsActive=0 WHERE GoldsmithID=@id",
                new SqlParameter("@id", id));
        }

        public List<GoldsmithOutstanding> GetOutstandingBalances(string? filter = null)
        {
            string sql = "SELECT * FROM vw_GoldsmithOutstanding";
            if (!string.IsNullOrEmpty(filter))
                sql += " WHERE Status=@filter";
            sql += " ORDER BY SerialNo";

            var dt = string.IsNullOrEmpty(filter)
                ? DatabaseHelper.ExecuteQuery(sql)
                : DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@filter", filter));

            var list = new List<GoldsmithOutstanding>();
            foreach (DataRow row in dt.Rows)
                list.Add(new GoldsmithOutstanding
                {
                    GoldsmithID = (int)row["GoldsmithID"],
                    SerialNo = (int)row["SerialNo"],
                    GoldsmithName = row["GoldsmithName"].ToString()!,
                    Location = row["Location"] == DBNull.Value ? null : row["Location"].ToString(),
                    OriginalGoldGrams = (decimal)row["OriginalGoldGrams"],
                    OriginalSilverGrams = (decimal)row["OriginalSilverGrams"],
                    OriginalAmountOwed = (decimal)row["OriginalAmountOwed"],
                    TotalGoldRepaid = (decimal)row["TotalGoldRepaid"],
                    TotalSilverRepaid = (decimal)row["TotalSilverRepaid"],
                    TotalAmountRepaid = (decimal)row["TotalAmountRepaid"],
                    OutstandingGold = (decimal)row["OutstandingGold"],
                    OutstandingSilver = (decimal)row["OutstandingSilver"],
                    OutstandingAmount = (decimal)row["OutstandingAmount"],
                    Status = row["Status"].ToString()!,
                    LastRepaymentDate = row["LastRepaymentDate"] == DBNull.Value ? null : (DateTime?)row["LastRepaymentDate"],
                    RepaymentCount = (int)row["RepaymentCount"],
                });
            return list;
        }

        public List<GoldsmithRepayment> GetRepayments(int? goldsmithId = null)
        {
            string sql = @"SELECT r.*, g.GoldsmithName 
                           FROM tbl_GoldsmithRepayments r
                           INNER JOIN tbl_Goldsmiths g ON r.GoldsmithID = g.GoldsmithID
                           WHERE 1=1";
            var ps = new List<SqlParameter>();

            if (goldsmithId.HasValue)
            {
                sql += " AND r.GoldsmithID = @gid";
                ps.Add(new SqlParameter("@gid", goldsmithId.Value));
            }
            sql += " ORDER BY r.RepaymentDate DESC, r.RepaymentID DESC";

            var dt = DatabaseHelper.ExecuteQuery(sql, ps.ToArray());
            var list = new List<GoldsmithRepayment>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapRepayment(row));
            return list;
        }

        public int SaveRepayment(GoldsmithRepayment r)
        {
            if (r.RepaymentID == 0)
            {
                var id = DatabaseHelper.ExecuteScalar(@"
                    INSERT INTO tbl_GoldsmithRepayments 
                        (GoldsmithID, RepaymentDate, GoldGrams, SilverGrams, AmountPaid,
                         Particulars, Mode, Notes, EnteredBy)
                    VALUES (@gid, @date, @gold, @silver, @amt, @part, @mode, @notes, @by);
                    SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@gid", r.GoldsmithID),
                    new SqlParameter("@date", r.RepaymentDate),
                    new SqlParameter("@gold", r.GoldGrams),
                    new SqlParameter("@silver", r.SilverGrams),
                    new SqlParameter("@amt", r.AmountPaid),
                    new SqlParameter("@part", (object?)r.Particulars ?? DBNull.Value),
                    new SqlParameter("@mode", (object?)r.Mode ?? DBNull.Value),
                    new SqlParameter("@notes", (object?)r.Notes ?? DBNull.Value),
                    new SqlParameter("@by", (object?)r.EnteredBy ?? DBNull.Value));
                return Convert.ToInt32(id);
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    UPDATE tbl_GoldsmithRepayments SET
                        RepaymentDate=@date, GoldGrams=@gold, SilverGrams=@silver, 
                        AmountPaid=@amt, Particulars=@part, Mode=@mode, Notes=@notes
                    WHERE RepaymentID=@id",
                    new SqlParameter("@date", r.RepaymentDate),
                    new SqlParameter("@gold", r.GoldGrams),
                    new SqlParameter("@silver", r.SilverGrams),
                    new SqlParameter("@amt", r.AmountPaid),
                    new SqlParameter("@part", (object?)r.Particulars ?? DBNull.Value),
                    new SqlParameter("@mode", (object?)r.Mode ?? DBNull.Value),
                    new SqlParameter("@notes", (object?)r.Notes ?? DBNull.Value),
                    new SqlParameter("@id", r.RepaymentID));
                return r.RepaymentID;
            }
        }

        public void DeleteRepayment(int id)
        {
            DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM tbl_GoldsmithRepayments WHERE RepaymentID=@id",
                new SqlParameter("@id", id));
        }

        private Goldsmith MapGoldsmith(DataRow row) => new Goldsmith
        {
            GoldsmithID = (int)row["GoldsmithID"],
            SerialNo = (int)row["SerialNo"],
            GoldsmithName = row["GoldsmithName"].ToString()!,
            Location = row["Location"] == DBNull.Value ? null : row["Location"].ToString(),
            PhoneNumber = row["PhoneNumber"] == DBNull.Value ? null : row["PhoneNumber"].ToString(),
            OriginalGoldGrams = (decimal)row["OriginalGoldGrams"],
            OriginalSilverGrams = (decimal)row["OriginalSilverGrams"],
            OriginalAmountOwed = (decimal)row["OriginalAmountOwed"],
            BalanceDate = row["BalanceDate"] == DBNull.Value ? null : (DateTime?)row["BalanceDate"],
            Notes = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
            IsActive = (bool)row["IsActive"],
        };

        private GoldsmithRepayment MapRepayment(DataRow row) => new GoldsmithRepayment
        {
            RepaymentID = (int)row["RepaymentID"],
            GoldsmithID = (int)row["GoldsmithID"],
            GoldsmithName = row["GoldsmithName"].ToString()!,
            RepaymentDate = (DateTime)row["RepaymentDate"],
            GoldGrams = (decimal)row["GoldGrams"],
            SilverGrams = (decimal)row["SilverGrams"],
            AmountPaid = (decimal)row["AmountPaid"],
            Particulars = row["Particulars"] == DBNull.Value ? null : row["Particulars"].ToString(),
            Mode = row["Mode"] == DBNull.Value ? null : row["Mode"].ToString(),
            Notes = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString(),
            EnteredBy = row["EnteredBy"] == DBNull.Value ? null : row["EnteredBy"].ToString(),
        };
    }
}
