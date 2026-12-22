
-- DAY 5 - SET 1 - TASK 2
-- Retail Inventory Management Database

IF DB_ID('RetailInventoryDB') IS NULL
    CREATE DATABASE RetailInventoryDB;
GO

USE RetailInventoryDB;
GO

-- 1. Category Table
CREATE TABLE Category (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL UNIQUE
);
GO

-- 2. Supplier Table
CREATE TABLE Supplier (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName VARCHAR(100) NOT NULL,
    SupplierPhone VARCHAR(15) NOT NULL UNIQUE
);
GO

-- 3. Warehouse Table
CREATE TABLE Warehouse (
    WarehouseID INT IDENTITY(1,1) PRIMARY KEY,
    WarehouseName VARCHAR(100) NOT NULL UNIQUE
);
GO

-- 4. Product Table
CREATE TABLE Product (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    SKU VARCHAR(30) NOT NULL UNIQUE,
    ProductName VARCHAR(100) NOT NULL,
    CategoryID INT NOT NULL,
    SupplierID INT NOT NULL,

    CONSTRAINT FK_Product_Category
        FOREIGN KEY (CategoryID)
        REFERENCES Category(CategoryID),

    CONSTRAINT FK_Product_Supplier
        FOREIGN KEY (SupplierID)
        REFERENCES Supplier(SupplierID)
);
GO

-- 5. Stock Table
CREATE TABLE Stock (
    StockID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL,
    WarehouseID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    ReorderLevel INT NOT NULL DEFAULT 10,

    CONSTRAINT CK_Stock_Quantity
        CHECK (Quantity >= 0),

    CONSTRAINT CK_Stock_ReorderLevel
        CHECK (ReorderLevel >= 0),

    CONSTRAINT UQ_Stock_Product_Warehouse
        UNIQUE (ProductID, WarehouseID),

    CONSTRAINT FK_Stock_Product
        FOREIGN KEY (ProductID)
        REFERENCES Product(ProductID),

    CONSTRAINT FK_Stock_Warehouse
        FOREIGN KEY (WarehouseID)
        REFERENCES Warehouse(WarehouseID)
);
GO

USE RetailInventoryDB;

SELECT name FROM sys.tables;

CREATE TABLE Product (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    SKU VARCHAR(30) NOT NULL UNIQUE,
    ProductName VARCHAR(100) NOT NULL,
    CategoryID INT NOT NULL,
    SupplierID INT NOT NULL,

    FOREIGN KEY (CategoryID) REFERENCES Category(CategoryID),
    FOREIGN KEY (SupplierID) REFERENCES Supplier(SupplierID)
);

CREATE TABLE Stock (
    StockID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL,
    WarehouseID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    ReorderLevel INT NOT NULL DEFAULT 10,

    CHECK (Quantity >= 0),
    CHECK (ReorderLevel >= 0),
    UNIQUE (ProductID, WarehouseID),

    FOREIGN KEY (ProductID) REFERENCES Product(ProductID),
    FOREIGN KEY (WarehouseID) REFERENCES Warehouse(WarehouseID)
);
SELECT name FROM sys.tables;

CREATE SEQUENCE dbo.PurchaseOrderSequence
    START WITH 1001
    INCREMENT BY 1;

SELECT NEXT VALUE FOR dbo.PurchaseOrderSequence AS PurchaseOrderNumber;

SELECT NEXT VALUE FOR dbo.PurchaseOrderSequence AS PurchaseOrderNumber;






