
-- DAY 5 - SET 2 - TASK 2
-- Bank Branch Accounts Database

IF DB_ID('BankBranchDB') IS NULL
    CREATE DATABASE BankBranchDB;
GO

USE BankBranchDB;
GO

-- 1. Customer Table
CREATE TABLE Customer (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName VARCHAR(100) NOT NULL,
    Phone VARCHAR(15) NOT NULL UNIQUE,
    Address VARCHAR(250) NOT NULL
);
GO

-- 2. Customer KYC Table
CREATE TABLE CustomerKYC (
    CustomerID INT PRIMARY KEY,
    KYCDetails JSON NOT NULL,

    CONSTRAINT FK_CustomerKYC_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES Customer(CustomerID)
        ON DELETE CASCADE,

    CONSTRAINT CK_CustomerKYC_JSON
        CHECK (KYCDetails IS NOT NULL)
);
GO

-- 3. Branch Table
CREATE TABLE Branch (
    BranchID INT IDENTITY(1,1) PRIMARY KEY,
    BranchName VARCHAR(100) NOT NULL,
    BranchAddress VARCHAR(250) NOT NULL,
    IFSCCode VARCHAR(20) NOT NULL UNIQUE
);
GO

-- 4. Relationship Manager Table
CREATE TABLE RelationshipManager (
    ManagerID INT IDENTITY(1,1) PRIMARY KEY,
    ManagerName VARCHAR(100) NOT NULL,
    Phone VARCHAR(15) NOT NULL UNIQUE
);
GO

-- 5. Account Type Table
CREATE TABLE AccountType (
    AccountTypeID INT IDENTITY(1,1) PRIMARY KEY,
    AccountTypeName VARCHAR(50) NOT NULL UNIQUE
);
GO

-- 6. Account Table
CREATE TABLE Account (
    AccountID INT IDENTITY(1,1) PRIMARY KEY,
    AccountNumber VARCHAR(20) NOT NULL UNIQUE,
    CustomerID INT NOT NULL,
    BranchID INT NOT NULL,
    ManagerID INT NOT NULL,
    AccountTypeID INT NOT NULL,
    Balance DECIMAL(15,2) NOT NULL DEFAULT 0,
    OpenedDate DATE NOT NULL DEFAULT GETDATE(),

    CONSTRAINT CK_Account_Balance
        CHECK (Balance >= 0),

    CONSTRAINT FK_Account_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES Customer(CustomerID),

    CONSTRAINT FK_Account_Branch
        FOREIGN KEY (BranchID)
        REFERENCES Branch(BranchID),

    CONSTRAINT FK_Account_Manager
        FOREIGN KEY (ManagerID)
        REFERENCES RelationshipManager(ManagerID),

    CONSTRAINT FK_Account_Type
        FOREIGN KEY (AccountTypeID)
        REFERENCES AccountType(AccountTypeID)
);
GO

-- Verify tables
SELECT name
FROM sys.tables
ORDER BY name;
GO
