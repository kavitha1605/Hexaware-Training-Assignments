
-- DAY 5 - SET 1 - TASK 5
-- MERGE Supplier Feed into Stock

USE RetailInventoryDB;
GO

-- Create supplier feed table
IF OBJECT_ID('dbo.SupplierStockFeed', 'U') IS NOT NULL
    DROP TABLE dbo.SupplierStockFeed;
GO

CREATE TABLE SupplierStockFeed (
    SKU VARCHAR(30) NOT NULL,
    WarehouseID INT NOT NULL,
    Quantity INT NOT NULL,
    ReorderLevel INT NOT NULL
);
GO

-- Insert supplier feed records
INSERT INTO SupplierStockFeed
    (SKU, WarehouseID, Quantity, ReorderLevel)
VALUES
    ('SKU101', 1, 80, 15),
    ('SKU102', 2, 150, 25),
    ('SKU103', 4, 60, 12);
GO

-- Synchronise supplier feed with Stock
MERGE INTO Stock AS Target
USING (
    SELECT
        P.ProductID,
        F.WarehouseID,
        F.Quantity,
        F.ReorderLevel,
        F.SKU
    FROM SupplierStockFeed AS F
    INNER JOIN Product AS P
        ON F.SKU = P.SKU
) AS Source
ON Target.ProductID = Source.ProductID
AND Target.WarehouseID = Source.WarehouseID

WHEN MATCHED THEN
    UPDATE SET
        Target.Quantity = Source.Quantity,
        Target.ReorderLevel = Source.ReorderLevel

WHEN NOT MATCHED BY TARGET THEN
    INSERT (ProductID, WarehouseID, Quantity, ReorderLevel)
    VALUES (
        Source.ProductID,
        Source.WarehouseID,
        Source.Quantity,
        Source.ReorderLevel
    )

OUTPUT
    $action AS ActionType,
    inserted.ProductID,
    inserted.WarehouseID,
    deleted.Quantity AS OldQuantity,
    inserted.Quantity AS NewQuantity;
GO

-- Verify final Stock table
SELECT * FROM Stock ORDER BY StockID;
GO

--final check
USE RetailInventoryDB;
GO

SELECT 'Category' AS TableName, COUNT(*) AS Total FROM Category
UNION ALL
SELECT 'Supplier', COUNT(*) FROM Supplier
UNION ALL
SELECT 'Warehouse', COUNT(*) FROM Warehouse
UNION ALL
SELECT 'Product', COUNT(*) FROM Product
UNION ALL
SELECT 'Stock', COUNT(*) FROM Stock;
