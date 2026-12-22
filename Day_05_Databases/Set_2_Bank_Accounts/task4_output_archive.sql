
USE BankBranchDB;
GO

-- INSERT with OUTPUT
INSERT INTO Account (
    AccountNumber, CustomerID, BranchID,
    ManagerID, AccountTypeID, Balance
)
OUTPUT
    inserted.AccountNumber,
    inserted.Balance,
    'INSERT'
INTO AccountArchive (
    AccountNumber, Balance, ActionType
)
VALUES
('ACC1001', 1, 1, 1, 1, 25000),
('ACC1002', 2, 2, 2, 2, 50000);
GO

-- UPDATE with OUTPUT
UPDATE Account
SET Balance = 30000
OUTPUT
    deleted.AccountNumber,
    deleted.Balance,
    'UPDATE'
INTO AccountArchive (
    AccountNumber, Balance, ActionType
)
WHERE AccountNumber = 'ACC1001';
GO

-- DELETE with OUTPUT
DELETE FROM Account
OUTPUT
    deleted.AccountNumber,
    deleted.Balance,
    'DELETE'
INTO AccountArchive (
    AccountNumber, Balance, ActionType
)
WHERE AccountNumber = 'ACC1002';
GO

-- Check archive
SELECT * FROM AccountArchive;

-- Check remaining accounts
SELECT * FROM Account;
GO

SELECT * FROM AccountArchive;
