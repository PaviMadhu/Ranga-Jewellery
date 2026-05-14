-- ============================================================
-- Ranga Jewellery Management System
-- Database Creation Script v2.0
-- Run this script in SQL Server Management Studio (SSMS)
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'RangaJewellery')
    DROP DATABASE RangaJewellery;
GO

CREATE DATABASE RangaJewellery;
GO

USE RangaJewellery;
GO

-- ============================================================
-- TABLE: tbl_Customers
-- ============================================================
CREATE TABLE tbl_Customers (
    CustomerID      INT IDENTITY(1,1) PRIMARY KEY,
    SerialNo        INT NOT NULL,
    CustomerName    NVARCHAR(150) NOT NULL,
    Location        NVARCHAR(200) NULL,
    OriginalBalance DECIMAL(12,2) NOT NULL DEFAULT 0,
    BalanceDate     DATE NULL,
    PhoneNumber     NVARCHAR(20) NULL,
    Notes           NVARCHAR(500) NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE(),
    IsActive        BIT NOT NULL DEFAULT 1
);
GO

-- ============================================================
-- TABLE: tbl_LedgerTransactions (Cash Ledger - core table)
-- ============================================================
CREATE TABLE tbl_LedgerTransactions (
    TransactionID   INT IDENTITY(1,1) PRIMARY KEY,
    TransDate       DATE NOT NULL,
    Month           INT NOT NULL,   -- 1-12
    Year            INT NOT NULL,
    Particulars     NVARCHAR(300) NOT NULL,
    Category        NVARCHAR(50) NOT NULL DEFAULT 'Other',
        -- Values: Balance, Sales, Expense, Purchase, Locker, Other
    Mode            NVARCHAR(50) NULL,
        -- Cash, UPI, Bank Transfer, Cheque, Other
    IN_Amount       DECIMAL(12,2) NULL DEFAULT 0,
    OUT_Amount      DECIMAL(12,2) NULL DEFAULT 0,
    ToLocker        DECIMAL(12,2) NULL DEFAULT 0,
    RemainingBal    DECIMAL(12,2) NULL,
    Notes           NVARCHAR(500) NULL,
    CustomerName    NVARCHAR(150) NULL,  -- Only when Category='Balance'
    CustomerID      INT NULL REFERENCES tbl_Customers(CustomerID),
    EnteredBy       NVARCHAR(100) NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: tbl_LockerRegister (NEW - Locker/Vault)
-- ============================================================
CREATE TABLE tbl_LockerRegister (
    LockerTxnID     INT IDENTITY(1,1) PRIMARY KEY,
    TxnDate         DATE NOT NULL,
    TxnType         NVARCHAR(10) NOT NULL, -- Deposit, Withdraw
    Amount          DECIMAL(12,2) NOT NULL,
    RunningBalance  DECIMAL(12,2) NULL,
    Reference       NVARCHAR(100) NULL,
    Notes           NVARCHAR(300) NULL,
    EnteredBy       NVARCHAR(100) NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: tbl_InterestPledges
-- ============================================================
CREATE TABLE tbl_InterestPledges (
    PledgeID        INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID      INT NULL REFERENCES tbl_Customers(CustomerID),
    CustomerName    NVARCHAR(150) NOT NULL,
    Location        NVARCHAR(200) NULL,
    MetalType       NVARCHAR(10) NOT NULL, -- Gold, Silver
    Principal       DECIMAL(12,2) NOT NULL,
    PledgeDate      DATE NOT NULL,
    ReleaseDate     DATE NULL,
    DaysElapsed     INT NULL,
    MonthsElapsed   INT NULL,
    InterestRate    DECIMAL(5,2) NULL,
    InterestAmt     DECIMAL(12,2) NULL,
    TotalDue        DECIMAL(12,2) NULL,
    Status          NVARCHAR(20) NOT NULL DEFAULT 'Active',
        -- Active, Released, Defaulted
    Notes           NVARCHAR(500) NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: tbl_OrnamentMaster
-- ============================================================
CREATE TABLE tbl_OrnamentMaster (
    OrnamentID      INT IDENTITY(1,1) PRIMARY KEY,
    MetalType       NVARCHAR(10) NOT NULL, -- Gold, Silver
    OrnamentName    NVARCHAR(150) NOT NULL,
    ContainerLabel  NVARCHAR(50) NULL,
    Purity          NVARCHAR(20) NULL,
    OpeningStock    DECIMAL(10,3) NOT NULL DEFAULT 0,
    LowStockAlert   DECIMAL(10,3) NULL DEFAULT 5,
    DisplayOrder    INT NULL,
    Notes           NVARCHAR(300) NULL,
    IsActive        BIT NOT NULL DEFAULT 1
);
GO

-- ============================================================
-- TABLE: tbl_StockTransactions
-- ============================================================
CREATE TABLE tbl_StockTransactions (
    StockTxnID      INT IDENTITY(1,1) PRIMARY KEY,
    OrnamentID      INT NOT NULL REFERENCES tbl_OrnamentMaster(OrnamentID),
    TxnDate         DATE NOT NULL,
    TxnType         NVARCHAR(10) NOT NULL, -- Sell, Add
    WeightGrams     DECIMAL(10,3) NOT NULL,
    CustomerName    NVARCHAR(150) NULL,
    SupplierName    NVARCHAR(150) NULL,
    RatePerGram     DECIMAL(10,2) NULL,
    TotalValue      DECIMAL(12,2) NULL,
    Notes           NVARCHAR(300) NULL,
    EnteredBy       NVARCHAR(100) NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: tbl_Users
-- ============================================================
CREATE TABLE tbl_Users (
    UserID          INT IDENTITY(1,1) PRIMARY KEY,
    Username        NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(256) NOT NULL,
    FullName        NVARCHAR(150) NOT NULL,
    Role            NVARCHAR(20) NOT NULL DEFAULT 'Operator',
        -- Admin, Operator, Viewer
    IsActive        BIT NOT NULL DEFAULT 1,
    LastLogin       DATETIME NULL,
    CreatedOn       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: tbl_AuditLog
-- ============================================================
CREATE TABLE tbl_AuditLog (
    AuditID         INT IDENTITY(1,1) PRIMARY KEY,
    TableName       NVARCHAR(100) NOT NULL,
    Action          NVARCHAR(10) NOT NULL, -- INSERT, UPDATE, DELETE
    RecordID        INT NULL,
    OldValues       NVARCHAR(MAX) NULL,
    NewValues       NVARCHAR(MAX) NULL,
    ChangedBy       NVARCHAR(100) NULL,
    ChangedOn       DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- VIEW: vw_PaymentsLog
-- ============================================================
CREATE VIEW vw_PaymentsLog AS
SELECT
    lt.TransactionID,
    lt.TransDate        AS PaymentDate,
    lt.CustomerName,
    c.Location,
    c.OriginalBalance,
    lt.IN_Amount        AS AmountPaid,
    lt.Particulars,
    DATENAME(MONTH, DATEFROMPARTS(lt.Year, lt.Month, 1)) AS MonthSource,
    lt.Year,
    lt.Month
FROM tbl_LedgerTransactions lt
LEFT JOIN tbl_Customers c ON lt.CustomerName = c.CustomerName AND c.IsActive = 1
WHERE lt.Category = 'Balance'
  AND lt.CustomerName IS NOT NULL
  AND lt.CustomerName <> '';
GO

-- ============================================================
-- VIEW: vw_OutstandingBalance
-- ============================================================
CREATE VIEW vw_OutstandingBalance AS
SELECT
    c.CustomerID,
    c.SerialNo,
    c.CustomerName,
    c.Location,
    c.OriginalBalance,
    ISNULL(p.TotalPaid, 0)                              AS TotalPaid,
    c.OriginalBalance - ISNULL(p.TotalPaid, 0)          AS Outstanding,
    CASE
        WHEN ISNULL(p.TotalPaid, 0) = 0 THEN 'Unpaid'
        WHEN c.OriginalBalance - ISNULL(p.TotalPaid, 0) <= 0 THEN 'Settled'
        ELSE 'Partial'
    END                                                  AS Status,
    p.LastPaymentDate,
    ISNULL(p.PaymentCount, 0)                           AS PaymentCount
FROM tbl_Customers c
LEFT JOIN (
    SELECT
        CustomerName,
        SUM(IN_Amount)   AS TotalPaid,
        MAX(TransDate)   AS LastPaymentDate,
        COUNT(*)         AS PaymentCount
    FROM tbl_LedgerTransactions
    WHERE Category = 'Balance'
      AND CustomerName IS NOT NULL
      AND CustomerName <> ''
    GROUP BY CustomerName
) p ON c.CustomerName = p.CustomerName
WHERE c.IsActive = 1;
GO

-- ============================================================
-- VIEW: vw_CurrentStock
-- ============================================================
CREATE VIEW vw_CurrentStock AS
SELECT
    o.OrnamentID,
    o.MetalType,
    o.OrnamentName,
    o.ContainerLabel,
    o.Purity,
    o.OpeningStock,
    o.DisplayOrder,
    ISNULL(a.TotalAdded, 0)                                          AS TotalAdded,
    ISNULL(s.TotalSold, 0)                                           AS TotalSold,
    o.OpeningStock + ISNULL(a.TotalAdded,0) - ISNULL(s.TotalSold,0) AS CurrentStock,
    o.LowStockAlert,
    CASE
        WHEN o.OpeningStock + ISNULL(a.TotalAdded,0) - ISNULL(s.TotalSold,0) <= 0
            THEN 'Out of Stock'
        WHEN o.OpeningStock + ISNULL(a.TotalAdded,0) - ISNULL(s.TotalSold,0) <= o.LowStockAlert
            THEN 'Low Stock'
        ELSE 'OK'
    END AS StockStatus
FROM tbl_OrnamentMaster o
LEFT JOIN (SELECT OrnamentID, SUM(WeightGrams) AS TotalAdded
           FROM tbl_StockTransactions WHERE TxnType='Add' GROUP BY OrnamentID) a
    ON o.OrnamentID = a.OrnamentID
LEFT JOIN (SELECT OrnamentID, SUM(WeightGrams) AS TotalSold
           FROM tbl_StockTransactions WHERE TxnType='Sell' GROUP BY OrnamentID) s
    ON o.OrnamentID = s.OrnamentID
WHERE o.IsActive = 1;
GO

-- ============================================================
-- VIEW: vw_DailyCashSummary
-- ============================================================
CREATE VIEW vw_DailyCashSummary AS
SELECT
    TransDate,
    Month,
    Year,
    SUM(ISNULL(IN_Amount, 0))   AS TotalIN,
    SUM(ISNULL(OUT_Amount, 0))  AS TotalOUT,
    SUM(ISNULL(ToLocker, 0))    AS TotalLocker,
    SUM(ISNULL(IN_Amount,0)) - SUM(ISNULL(OUT_Amount,0)) - SUM(ISNULL(ToLocker,0)) AS NetCash,
    COUNT(*)                    AS TxnCount
FROM tbl_LedgerTransactions
GROUP BY TransDate, Month, Year;
GO

-- ============================================================
-- STORED PROCEDURES
-- ============================================================

-- Get outstanding balance for a customer
CREATE PROCEDURE usp_GetOutstandingBalance
    @CustomerName NVARCHAR(150)
AS
BEGIN
    SELECT * FROM vw_OutstandingBalance WHERE CustomerName = @CustomerName;
END
GO

-- Compute interest
CREATE PROCEDURE usp_ComputeInterest
    @Principal      DECIMAL(12,2),
    @MetalType      NVARCHAR(10),
    @PledgeDate     DATE,
    @ReleaseDate    DATE,
    @DaysElapsed    INT OUTPUT,
    @MonthsElapsed  INT OUTPUT,
    @InterestRate   DECIMAL(5,2) OUTPUT,
    @InterestAmt    DECIMAL(12,2) OUTPUT,
    @TotalDue       DECIMAL(12,2) OUTPUT
AS
BEGIN
    SET @DaysElapsed = DATEDIFF(DAY, @PledgeDate, @ReleaseDate);

    -- 31-day free period rule
    IF @DaysElapsed <= 31
        SET @MonthsElapsed = 0
    ELSE
        SET @MonthsElapsed = CEILING(CAST(@DaysElapsed - 31 AS FLOAT) / 30);

    -- Rate rules
    IF @MetalType = 'Silver'
        SET @InterestRate = 4.0
    ELSE IF @Principal <= 10000
        SET @InterestRate = 2.5
    ELSE
        SET @InterestRate = 2.0;

    SET @InterestAmt = @Principal * (@InterestRate / 100) * @MonthsElapsed;
    SET @TotalDue = @Principal + @InterestAmt;
END
GO

-- Default admin user (password: admin123)
INSERT INTO tbl_Users (Username, PasswordHash, FullName, Role)
VALUES ('admin',
        'JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=', -- SHA256 of 'admin123'
        'Administrator', 'Admin');
GO

PRINT 'Database RangaJewellery created successfully!';
GO
