// RangaJewellery.Models/Models.cs
// All entity and DTO classes for the Ranga Jewellery Management System

using System;
using System.Collections.Generic;

namespace RangaJewellery.Models
{
    // ── Customer ──────────────────────────────────────────────────────────────
    public class Customer
    {
        public int     CustomerID      { get; set; }
        public int     SerialNo        { get; set; }
        public string  CustomerName    { get; set; } = "";
        public string? Location        { get; set; }
        public decimal OriginalBalance { get; set; }
        public DateTime? BalanceDate   { get; set; }
        public string? PhoneNumber     { get; set; }
        public string? Notes           { get; set; }
        public DateTime CreatedOn      { get; set; } = DateTime.Now;
        public bool    IsActive        { get; set; } = true;
    }

    // ── Outstanding Balance (from view) ───────────────────────────────────────
    public class OutstandingBalance
    {
        public int     CustomerID      { get; set; }
        public int     SerialNo        { get; set; }
        public string  CustomerName    { get; set; } = "";
        public string? Location        { get; set; }
        public decimal OriginalBalance { get; set; }
        public decimal TotalPaid       { get; set; }
        public decimal Outstanding     { get; set; }
        public string  Status          { get; set; } = "Unpaid";
        public DateTime? LastPaymentDate { get; set; }
        public int     PaymentCount    { get; set; }
    }

    // ── Ledger Transaction ────────────────────────────────────────────────────
    public class LedgerTransaction
    {
        public int      TransactionID  { get; set; }
        public DateTime TransDate      { get; set; } = DateTime.Today;
        public int      Month          { get; set; }
        public int      Year           { get; set; }
        public string   Particulars    { get; set; } = "";
        public string   Category       { get; set; } = "Other";
        public string?  Mode           { get; set; }
        public decimal  IN_Amount      { get; set; }
        public decimal  OUT_Amount     { get; set; }
        public decimal  ToLocker       { get; set; }
        public decimal? RemainingBal   { get; set; }
        public string?  Notes          { get; set; }
        public string?  CustomerName   { get; set; }
        public int?     CustomerID     { get; set; }
        public string?  EnteredBy      { get; set; }
        public DateTime CreatedOn      { get; set; } = DateTime.Now;
    }

    // ── Daily Cash Summary (from view) ────────────────────────────────────────
    public class DailyCashSummary
    {
        public DateTime TransDate    { get; set; }
        public int      Month        { get; set; }
        public int      Year         { get; set; }
        public decimal  TotalIN      { get; set; }
        public decimal  TotalOUT     { get; set; }
        public decimal  TotalLocker  { get; set; }
        public decimal  NetCash      { get; set; }
        public int      TxnCount     { get; set; }
    }

    // ── Payment Log Entry (from view) ─────────────────────────────────────────
    public class PaymentLogEntry
    {
        public int      TransactionID   { get; set; }
        public DateTime PaymentDate     { get; set; }
        public string   CustomerName    { get; set; } = "";
        public string?  Location        { get; set; }
        public decimal  OriginalBalance { get; set; }
        public decimal  AmountPaid      { get; set; }
        public string?  Particulars     { get; set; }
        public string?  MonthSource     { get; set; }
        public decimal  OutstandingAfter { get; set; } // computed client-side
    }

    // ── Locker Register ───────────────────────────────────────────────────────
    public class LockerTransaction
    {
        public int      LockerTxnID    { get; set; }
        public DateTime TxnDate        { get; set; } = DateTime.Today;
        public string   TxnType        { get; set; } = "Deposit"; // Deposit, Withdraw
        public decimal  Amount         { get; set; }
        public decimal  RunningBalance { get; set; }
        public string?  Reference      { get; set; }
        public string?  Notes          { get; set; }
        public string?  EnteredBy      { get; set; }
        public DateTime CreatedOn      { get; set; } = DateTime.Now;
    }

    // ── Interest Pledge ───────────────────────────────────────────────────────
    public class InterestPledge
    {
        public int      PledgeID       { get; set; }
        public int?     CustomerID     { get; set; }
        public string   CustomerName   { get; set; } = "";
        public string?  Location       { get; set; }
        public string   MetalType      { get; set; } = "Gold"; // Gold, Silver
        public decimal  Principal      { get; set; }
        public DateTime PledgeDate     { get; set; } = DateTime.Today;
        public DateTime? ReleaseDate   { get; set; }
        public int      DaysElapsed    { get; set; }
        public int      MonthsElapsed  { get; set; }
        public decimal  InterestRate   { get; set; }
        public decimal  InterestAmt    { get; set; }
        public decimal  TotalDue       { get; set; }
        public string   Status         { get; set; } = "Active";
        public string?  Notes          { get; set; }
        public DateTime CreatedOn      { get; set; } = DateTime.Now;
    }

    // ── Ornament Master ───────────────────────────────────────────────────────
    public class OrnamentMaster
    {
        public int     OrnamentID     { get; set; }
        public string  MetalType      { get; set; } = "Gold";
        public string  OrnamentName   { get; set; } = "";
        public string? ContainerLabel { get; set; }
        public string? Purity         { get; set; }
        public decimal OpeningStock   { get; set; }
        public decimal LowStockAlert  { get; set; } = 5;
        public int     DisplayOrder   { get; set; }
        public string? Notes          { get; set; }
        public bool    IsActive       { get; set; } = true;
    }

    // ── Current Stock (from view) ─────────────────────────────────────────────
    public class CurrentStock
    {
        public int     OrnamentID     { get; set; }
        public string  MetalType      { get; set; } = "";
        public string  OrnamentName   { get; set; } = "";
        public string? ContainerLabel { get; set; }
        public string? Purity         { get; set; }
        public decimal OpeningStock   { get; set; }
        public decimal TotalAdded     { get; set; }
        public decimal TotalSold      { get; set; }
        public decimal CurrentStockQty { get; set; }
        public decimal LowStockAlert  { get; set; }
        public string  StockStatus    { get; set; } = "OK";
    }

    // ── Stock Transaction ─────────────────────────────────────────────────────
    public class StockTransaction
    {
        public int      StockTxnID    { get; set; }
        public int      OrnamentID    { get; set; }
        public string   OrnamentName  { get; set; } = "";
        public string   MetalType     { get; set; } = "";
        public DateTime TxnDate       { get; set; } = DateTime.Today;
        public string   TxnType       { get; set; } = "Sell"; // Sell, Add
        public decimal  WeightGrams   { get; set; }
        public string?  CustomerName  { get; set; }
        public string?  SupplierName  { get; set; }
        public decimal? RatePerGram   { get; set; }
        public decimal? TotalValue    { get; set; }
        public string?  Notes         { get; set; }
        public string?  EnteredBy     { get; set; }
        public DateTime CreatedOn     { get; set; } = DateTime.Now;
    }

    // ── User ──────────────────────────────────────────────────────────────────
    public class User
    {
        public int     UserID       { get; set; }
        public string  Username     { get; set; } = "";
        public string  PasswordHash { get; set; } = "";
        public string  FullName     { get; set; } = "";
        public string  Role         { get; set; } = "Operator";
        public bool    IsActive     { get; set; } = true;
        public DateTime? LastLogin  { get; set; }
    }

    // ── App Session (current logged in user) ──────────────────────────────────
    public static class AppSession
    {
        public static User?   CurrentUser     { get; set; }
        public static string  CurrentUsername => CurrentUser?.Username ?? "System";
        public static bool    IsAdmin         => CurrentUser?.Role == "Admin";
        public static bool    IsOperator      => CurrentUser?.Role is "Admin" or "Operator";
    }

    // ── Interest Calculation Result ───────────────────────────────────────────
    public class InterestResult
    {
        public int     DaysElapsed   { get; set; }
        public int     MonthsElapsed { get; set; }
        public decimal InterestRate  { get; set; }
        public decimal InterestAmt   { get; set; }
        public decimal TotalDue      { get; set; }
    }
    // ── Goldsmith ─────────────────────────────────────────────────────────────
    public class Goldsmith
    {
        public int GoldsmithID { get; set; }
        public int SerialNo { get; set; }
        public string GoldsmithName { get; set; } = "";
        public string? Location { get; set; }
        public string? PhoneNumber { get; set; }
        public decimal OriginalGoldGrams { get; set; }  // Gold I owe (grams)
        public decimal OriginalSilverGrams { get; set; }  // Silver I owe (grams)
        public decimal OriginalAmountOwed { get; set; }  // Cash I owe (₹)
        public DateTime? BalanceDate { get; set; }
        public string? Notes { get; set; }
        public string? EnteredBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }

    // ── Goldsmith Outstanding (from view) ─────────────────────────────────────
    public class GoldsmithOutstanding
    {
        public int GoldsmithID { get; set; }
        public int SerialNo { get; set; }
        public string GoldsmithName { get; set; } = "";
        public string? Location { get; set; }
        public decimal OriginalGoldGrams { get; set; }
        public decimal OriginalSilverGrams { get; set; }
        public decimal OriginalAmountOwed { get; set; }
        public decimal TotalGoldRepaid { get; set; }
        public decimal TotalSilverRepaid { get; set; }
        public decimal TotalAmountRepaid { get; set; }
        public decimal OutstandingGold { get; set; }
        public decimal OutstandingSilver { get; set; }
        public decimal OutstandingAmount { get; set; }
        public string Status { get; set; } = "Unpaid";
        public DateTime? LastRepaymentDate { get; set; }
        public int RepaymentCount { get; set; }
    }

    // ── Goldsmith Repayment Transaction ───────────────────────────────────────
    public class GoldsmithRepayment
    {
        public int RepaymentID { get; set; }
        public int GoldsmithID { get; set; }
        public string GoldsmithName { get; set; } = "";
        public DateTime RepaymentDate { get; set; } = DateTime.Today;
        public decimal GoldGrams { get; set; }   // Gold repaid
        public decimal SilverGrams { get; set; }   // Silver repaid
        public decimal AmountPaid { get; set; }   // Cash repaid
        public string? Particulars { get; set; }
        public string? Mode { get; set; }   // Cash, UPI, Bank Transfer
        public string? Notes { get; set; }
        public string? EnteredBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}
