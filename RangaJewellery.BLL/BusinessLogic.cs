// RangaJewellery.BLL/BusinessLogic.cs
// Business Logic Layer - calculations, validations, service methods

using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using RangaJewellery.DAL;
using RangaJewellery.Models;

namespace RangaJewellery.BLL
{
    // ════════════════════════════════════════════════════════════════════════
    // InterestService
    // ════════════════════════════════════════════════════════════════════════
    public class InterestService
    {
        private readonly InterestRepository _repo = new();

        /// <summary>
        /// Core interest calculation logic.
        /// Rules:
        ///   - Days <= 31: 0 months, 0 interest
        ///   - Days > 31 : Months = CEILING((days-31)/30)
        ///   - Silver    : 4% flat
        ///   - Gold <10000: 2.5%
        ///   - Gold >=10000 : 2.0%
        /// </summary>
        public InterestResult Calculate(decimal principal, string metalType,
                                        DateTime pledgeDate, DateTime releaseDate)
        {
            int days = (int)(releaseDate.Date - pledgeDate.Date).TotalDays;
            int months = days <= 31 ? 0 : (int)Math.Ceiling((days - 31) / 30.0);

            // Determine interest rate
            decimal rate;
            if (string.Equals(metalType, "Silver", StringComparison.OrdinalIgnoreCase))
            {
                rate = 4.0m;          // Silver: flat 4%
            }
            else // Gold
            {
                rate = principal < 10000m ? 2.5m : 2.0m;
            }

            decimal interest = Math.Round(principal * (rate / 100m) * months, 2);
            decimal totalDue = principal + interest;

            return new InterestResult
            {
                DaysElapsed   = days,
                MonthsElapsed = months,
                InterestRate  = rate,
                InterestAmt   = interest,
                TotalDue      = totalDue,
            };
        }

        public List<InterestPledge> GetAll(string? status = null) => _repo.GetAll(status);

        public InterestPledge SavePledge(InterestPledge pledge)
        {
            var releaseDate = pledge.ReleaseDate ?? DateTime.Today;
            var result = Calculate(pledge.Principal, pledge.MetalType, pledge.PledgeDate, releaseDate);
            pledge.DaysElapsed   = result.DaysElapsed;
            pledge.MonthsElapsed = result.MonthsElapsed;
            pledge.InterestRate  = result.InterestRate;
            pledge.InterestAmt   = result.InterestAmt;
            pledge.TotalDue      = result.TotalDue;
            pledge.ReleaseDate   = releaseDate;
            pledge.PledgeID = _repo.Save(pledge);
            return pledge;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // LedgerService
    // ════════════════════════════════════════════════════════════════════════
    public class LedgerService
    {
        private readonly LedgerRepository    _ledgerRepo   = new();
        private readonly CustomerRepository  _customerRepo = new();

        public List<LedgerTransaction> GetByMonthYear(int month, int year)
            => _ledgerRepo.GetByMonthYear(month, year);

        public List<DailyCashSummary> GetDailySummary(int month, int year)
            => _ledgerRepo.GetDailySummary(month, year);

        public List<PaymentLogEntry> GetPaymentsLog(string? customerName = null)
            => _ledgerRepo.GetPaymentsLog(customerName);

        public (bool isValid, string error) ValidateTransaction(LedgerTransaction t)
        {
            if (string.IsNullOrWhiteSpace(t.Particulars))
                return (false, "Particulars is required.");
            if (t.IN_Amount < 0 || t.OUT_Amount < 0 || t.ToLocker < 0)
                return (false, "Amounts cannot be negative.");
            if (t.Category == "Balance" && string.IsNullOrWhiteSpace(t.CustomerName))
                return (false, "Customer Name is required when Category is 'Balance'.");
            return (true, "");
        }

        public LedgerTransaction SaveTransaction(LedgerTransaction t)
        {
            // Link customer ID if customer name provided
            if (!string.IsNullOrEmpty(t.CustomerName))
            {
                var cust = _customerRepo.GetByName(t.CustomerName);
                if (cust != null) t.CustomerID = cust.CustomerID;
            }
            t.EnteredBy = AppSession.CurrentUsername;
            t.TransactionID = _ledgerRepo.Save(t);
            // Recalculate all running balances for this month in sequence
            _ledgerRepo.RecalculateBalances(t.TransDate.Month, t.TransDate.Year);
            return t;
        }

        public void RecalculateBalances(int month, int year)
            => _ledgerRepo.RecalculateBalances(month, year);

        public void DeleteTransaction(int id) => _ledgerRepo.Delete(id);

        public decimal GetLastBalance(DateTime date, int month, int year)
            => _ledgerRepo.GetLastBalance(date, month, year);
    }

    // ════════════════════════════════════════════════════════════════════════
    // CustomerService
    // ════════════════════════════════════════════════════════════════════════
    public class CustomerService
    {
        private readonly CustomerRepository _repo = new();

        public List<Customer>          GetAll()                   => _repo.GetAll();
        public List<string>            GetAllNames()              => _repo.GetAllNames();
        public Customer?               GetById(int id)            => _repo.GetById(id);
        public Customer?               GetByName(string name)     => _repo.GetByName(name);
        public List<OutstandingBalance> GetOutstandingBalances(string? filter = null)
                                                                  => _repo.GetOutstandingBalances(filter);

        public (bool isValid, string error) Validate(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.CustomerName))
                return (false, "Customer Name is required.");
            if (c.OriginalBalance < 0)
                return (false, "Original Balance cannot be negative.");
            if (c.SerialNo <= 0)
                return (false, "Serial No must be greater than 0.");
            return (true, "");
        }

        public Customer Save(Customer c)
        {
            c.CustomerID = _repo.Save(c);
            return c;
        }

        public void Delete(int id) => _repo.Delete(id);

        public int GetNextSerialNo()
        {
            var all = _repo.GetAll();
            return all.Count > 0 ? all.Count + 1 : 1;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // LockerService
    // ════════════════════════════════════════════════════════════════════════
    public class LockerService
    {
        private readonly LockerRepository _repo = new();
        private readonly LedgerRepository _ledgerRepo = new();

        public List<LockerTransaction> GetAll(DateTime? from = null, DateTime? to = null)
        {
            // Get direct locker transactions
            var lockerTxns = _repo.GetAll(from, to);

            // Get ledger entries with Category = 'Locker' or ToLocker > 0
            var ledgerTxns = GetLockerEntriesFromLedger(from, to);

            // Merge and sort by date
            var combined = lockerTxns.Concat(ledgerTxns)
                .OrderBy(t => t.TxnDate)
                .ThenBy(t => t.LockerTxnID)
                .ToList();

            // Recalculate running balances for display
            decimal runningBal = 0;
            foreach (var txn in combined)
            {
                runningBal += txn.TxnType == "Deposit" ? txn.Amount : -txn.Amount;
                txn.RunningBalance = runningBal;
            }

            return combined;
        }

        private List<LockerTransaction> GetLockerEntriesFromLedger(DateTime? from, DateTime? to)
        {
            var ledgerTxns = new List<LockerTransaction>();

            // Query ledger entries where Category = 'Locker' OR ToLocker > 0
            string sql = @"SELECT * FROM tbl_LedgerTransactions 
                           WHERE (Category = 'Locker' OR ToLocker > 0)";
            var ps = new List<SqlParameter>();

            if (from.HasValue) { sql += " AND TransDate >= @from"; ps.Add(new SqlParameter("@from", from.Value)); }
            if (to.HasValue)   { sql += " AND TransDate <= @to";   ps.Add(new SqlParameter("@to", to.Value)); }
            sql += " ORDER BY TransDate, TransactionID";

            var dt = DatabaseHelper.ExecuteQuery(sql, ps.ToArray());

            foreach (DataRow row in dt.Rows)
            {
                decimal toLocker = (decimal)row["ToLocker"];
                decimal inAmt = (decimal)row["IN_Amount"];
                decimal outAmt = (decimal)row["OUT_Amount"];
                string category = row["Category"].ToString()!;

                // Determine amount and type based on ledger data
                decimal amount = 0;
                string txnType = "Deposit";

                if (category == "Locker")
                {
                    // Category Locker: IN_Amount = Deposit, OUT_Amount = Withdraw
                    if (inAmt > 0)
                    {
                        amount = inAmt;
                        txnType = "Deposit";
                    }
                    else if (outAmt > 0)
                    {
                        amount = outAmt;
                        txnType = "Withdraw";
                    }
                }
                else if (toLocker > 0)
                {
                    // ToLocker field used - always a deposit to locker
                    amount = toLocker;
                    txnType = "Deposit";
                }

                if (amount > 0)
                {
                    ledgerTxns.Add(new LockerTransaction
                    {
                        LockerTxnID    = -((int)row["TransactionID"]), // Negative ID to indicate ledger source
                        TxnDate        = (DateTime)row["TransDate"],
                        TxnType        = txnType,
                        Amount         = amount,
                        RunningBalance = 0, // Will be recalculated
                        Reference      = $"Ledger #{row["TransactionID"]}",
                        Notes          = row["Particulars"].ToString(),
                        EnteredBy      = row["EnteredBy"] == DBNull.Value ? null : row["EnteredBy"].ToString(),
                    });
                }
            }

            return ledgerTxns;
        }

        public decimal GetCurrentBalance()
        {
            // Include both direct locker transactions AND ledger-sourced locker amounts
            decimal lockerBal = _repo.GetCurrentBalance();

            // Add ToLocker amounts from ledger (these are always deposits)
            var toLockFromLedger = DatabaseHelper.ExecuteScalar(@"
                SELECT ISNULL(SUM(ToLocker), 0) FROM tbl_LedgerTransactions WHERE ToLocker > 0");
            decimal toLockerSum = toLockFromLedger == null ? 0 : (decimal)toLockFromLedger;

            // Add Category='Locker' entries (IN = Deposit, OUT = Withdraw)
            var catLockerResult = DatabaseHelper.ExecuteScalar(@"
                SELECT ISNULL(SUM(CASE WHEN IN_Amount > 0 THEN IN_Amount ELSE -OUT_Amount END), 0)
                FROM tbl_LedgerTransactions WHERE Category = 'Locker'");
            decimal catLockerSum = catLockerResult == null ? 0 : (decimal)catLockerResult;

            return lockerBal + toLockerSum + catLockerSum;
        }

        public (bool isValid, string error) Validate(LockerTransaction t)
        {
            if (t.Amount <= 0)
                return (false, "Amount must be greater than zero.");
            if (t.TxnType == "Withdraw" && t.Amount > GetCurrentBalance())
                return (false, $"Insufficient locker balance. Current balance: ₹{GetCurrentBalance():N2}");
            return (true, "");
        }

        public LockerTransaction Save(LockerTransaction t)
        {
            t.EnteredBy = AppSession.CurrentUsername;
            t.LockerTxnID = _repo.Save(t);
            return t;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // StockService
    // ════════════════════════════════════════════════════════════════════════
    public class StockService
    {
        private readonly StockRepository _repo = new();

        public List<CurrentStock>      GetCurrentStock(string? metalType = null) => _repo.GetCurrentStock(metalType);
        public List<string>            GetOrnamentNames(string? metalType = null) => _repo.GetOrnamentNames(metalType);
        public OrnamentMaster?         GetOrnamentByName(string name) => _repo.GetOrnamentByName(name);
        public List<StockTransaction>  GetTransactions(int? ornamentId = null, DateTime? from = null, DateTime? to = null)
            => _repo.GetTransactions(ornamentId, from, to);

        public (bool isValid, string error) ValidateTransaction(StockTransaction t)
        {
            if (t.WeightGrams <= 0)
                return (false, "Weight must be greater than zero.");
            if (t.TxnType == "Sell")
            {
                var current = _repo.GetCurrentStockWeight(t.OrnamentID);
                if (t.WeightGrams > current)
                    return (false, $"Insufficient stock. Current: {current:F3}g, Requested: {t.WeightGrams:F3}g");
            }
            return (true, "");
        }

        public StockTransaction SaveTransaction(StockTransaction t)
        {
            if (t.RatePerGram.HasValue && t.WeightGrams > 0)
                t.TotalValue = Math.Round(t.WeightGrams * t.RatePerGram.Value, 2);
            t.EnteredBy = AppSession.CurrentUsername;
            t.StockTxnID = _repo.SaveTransaction(t);
            return t;
        }

        public decimal GetTotalGoldWeight()
        {
            var stock = _repo.GetCurrentStock("Gold");
            decimal total = 0;
            foreach (var s in stock) total += s.CurrentStockQty;
            return total;
        }

        public decimal GetTotalSilverWeight()
        {
            var stock = _repo.GetCurrentStock("Silver");
            decimal total = 0;
            foreach (var s in stock) total += s.CurrentStockQty;
            return total;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // AuthService
    // ════════════════════════════════════════════════════════════════════════
    public class AuthService
    {
        private readonly UserRepository _repo = new();

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public User? Login(string username, string password)
        {
            var hash = HashPassword(password);
            return _repo.Authenticate(username, hash);
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // DashboardService
    // ════════════════════════════════════════════════════════════════════════
    public class DashboardService
    {
        private readonly CustomerService _custSvc  = new();
        private readonly LockerService   _lockSvc  = new();
        private readonly StockService    _stockSvc = new();
        private readonly LedgerService   _ledgSvc  = new();

        public DashboardData GetDashboardData()
        {
            var outstanding = _custSvc.GetOutstandingBalances();
            decimal totalOutstanding = 0, totalPaid = 0;
            int unpaidCount = 0, partialCount = 0, settledCount = 0;

            foreach (var o in outstanding)
            {
                totalOutstanding += o.Outstanding;
                totalPaid        += o.TotalPaid;
                if (o.Status == "Unpaid")   unpaidCount++;
                else if (o.Status == "Partial") partialCount++;
                else settledCount++;
            }

            // Today's cash (last remaining balance for today)
            var today = DateTime.Today;
            var todayTxns = _ledgSvc.GetByMonthYear(today.Month, today.Year);
            decimal todayCash = 0;
            foreach (var t in todayTxns)
                if (t.TransDate.Date == today && t.RemainingBal.HasValue)
                    todayCash = t.RemainingBal.Value;

            return new DashboardData
            {
                TotalOutstanding = totalOutstanding,
                TotalPaid        = totalPaid,
                TotalCustomers   = outstanding.Count,
                UnpaidCount      = unpaidCount,
                PartialCount     = partialCount,
                SettledCount     = settledCount,
                LockerBalance    = _lockSvc.GetCurrentBalance(),
                TotalGoldGrams   = _stockSvc.GetTotalGoldWeight(),
                TotalSilverGrams = _stockSvc.GetTotalSilverWeight(),
                TodayCashInHand  = todayCash,
            };
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // GoldsmithService
    // ════════════════════════════════════════════════════════════════════════
    public class GoldsmithService
    {
        private readonly GoldsmithRepository _repo = new();

        public List<Goldsmith> GetAll() => _repo.GetAll();
        public List<string> GetAllNames() => _repo.GetAllNames();
        public Goldsmith? GetById(int id) => _repo.GetById(id);
        public Goldsmith? GetByName(string name) => _repo.GetByName(name);
        public List<GoldsmithOutstanding> GetOutstandingBalances(string? filter = null)
                                                                  => _repo.GetOutstandingBalances(filter);
        public List<GoldsmithRepayment> GetRepayments(int? goldsmithId = null)
                                                                  => _repo.GetRepayments(goldsmithId);

        public (bool isValid, string error) Validate(Goldsmith g)
        {
            if (string.IsNullOrWhiteSpace(g.GoldsmithName))
                return (false, "Goldsmith Name is required.");
            if (g.OriginalGoldGrams < 0 || g.OriginalSilverGrams < 0 || g.OriginalAmountOwed < 0)
                return (false, "Original balances cannot be negative.");
            if (g.SerialNo <= 0)
                return (false, "Serial No must be greater than 0.");
            if (g.OriginalGoldGrams == 0 && g.OriginalSilverGrams == 0 && g.OriginalAmountOwed == 0)
                return (false, "At least one outstanding balance (Gold, Silver, or Amount) is required.");
            return (true, "");
        }

        public (bool isValid, string error) ValidateRepayment(GoldsmithRepayment r)
        {
            if (r.GoldsmithID <= 0)
                return (false, "Please select a goldsmith.");
            if (r.GoldGrams == 0 && r.SilverGrams == 0 && r.AmountPaid == 0)
                return (false, "At least one repayment value (Gold, Silver, or Amount) is required.");
            if (r.GoldGrams < 0 || r.SilverGrams < 0 || r.AmountPaid < 0)
                return (false, "Repayment values cannot be negative.");
            return (true, "");
        }

        public Goldsmith Save(Goldsmith g)
        {
            g.EnteredBy = AppSession.CurrentUsername;
            g.GoldsmithID = _repo.Save(g);
            return g;
        }

        public void Delete(int id) => _repo.Delete(id);

        public GoldsmithRepayment SaveRepayment(GoldsmithRepayment r)
        {
            r.EnteredBy = AppSession.CurrentUsername;
            r.RepaymentID = _repo.SaveRepayment(r);
            return r;
        }

        public void DeleteRepayment(int id) => _repo.DeleteRepayment(id);

        public int GetNextSerialNo()
        {
            var all = _repo.GetAll();
            return all.Count > 0 ? all.Max(x => x.SerialNo) + 1 : 1;
        }

        public (decimal TotalGoldOwed, decimal TotalSilverOwed, decimal TotalAmountOwed) GetTotals()
        {
            var data = _repo.GetOutstandingBalances();
            return (
                data.Sum(x => x.OutstandingGold),
                data.Sum(x => x.OutstandingSilver),
                data.Sum(x => x.OutstandingAmount)
            );
        }
    }
    public class DashboardData
    {
        public decimal TotalOutstanding  { get; set; }
        public decimal TotalPaid         { get; set; }
        public int     TotalCustomers    { get; set; }
        public int     UnpaidCount       { get; set; }
        public int     PartialCount      { get; set; }
        public int     SettledCount      { get; set; }
        public decimal LockerBalance     { get; set; }
        public decimal TotalGoldGrams    { get; set; }
        public decimal TotalSilverGrams  { get; set; }
        public decimal TodayCashInHand   { get; set; }
    }
}
