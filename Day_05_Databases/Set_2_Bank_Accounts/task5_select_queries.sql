
-- DAY 5 - SET 2 - TASK 5
-- Filtering Bank Accounts

USE BankBranchDB;
GO

-- 1. AND
SELECT
    AccountNumber AS [Account Number],
    Balance AS [Account Balance],
    OpenedDate AS [Date Opened]
FROM Account
WHERE Balance > 10000
  AND OpenedDate >= '2026-07-01';
GO

-- 2. OR
SELECT AccountNumber, Balance
FROM Account
WHERE Balance > 20000
   OR AccountTypeID = 1;
GO

-- 3. IN
SELECT AccountNumber, AccountTypeID, Balance
FROM Account
WHERE AccountTypeID IN (1, 2);
GO

-- 4. BETWEEN
SELECT AccountNumber, Balance
FROM Account
WHERE Balance BETWEEN 10000 AND 50000;
GO

-- 5. LIKE
SELECT AccountNumber, Balance
FROM Account
WHERE AccountNumber LIKE 'ACC%';
GO

-- 6. Last quarter accounts with balance above threshold
SELECT
    AccountNumber AS [Account Number],
    Balance AS [Account Balance],
    OpenedDate AS [Date Opened]
FROM Account
WHERE OpenedDate >= DATEADD(QUARTER, DATEDIFF(QUARTER, 0, GETDATE()) - 1, 0)
  AND OpenedDate < DATEADD(QUARTER, DATEDIFF(QUARTER, 0, GETDATE()), 0)
  AND Balance > 10000;
GO
