
-- DAY 5 - SET 2 - TASK 3
-- DROP vs TRUNCATE vs DELETE

USE BankBranchDB;
GO

-- Create test table
CREATE TABLE AccountTest (
    TestID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName VARCHAR(100)
);
GO

-- Insert sample records
INSERT INTO AccountTest (CustomerName)
VALUES
('Arun'),
('Bala'),
('Charan');
GO

-- Check initial records
SELECT * FROM AccountTest;

-- DELETE demonstration
DELETE FROM AccountTest
WHERE TestID = 1;

SELECT * FROM AccountTest;

-- Check IDENTITY after DELETE
INSERT INTO AccountTest (CustomerName)
VALUES ('Divya');

SELECT * FROM AccountTest;

-- TRUNCATE demonstration
TRUNCATE TABLE AccountTest;

-- Check IDENTITY after TRUNCATE
INSERT INTO AccountTest (CustomerName)
VALUES ('Ezhil');

SELECT * FROM AccountTest;

-- DROP demonstration
DROP TABLE AccountTest;

-- Verify table no longer exists
SELECT OBJECT_ID('dbo.AccountTest', 'U') AS TableObjectID;
GO
