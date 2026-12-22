
-- DAY 5 - SET 1 - TASK 4
-- Insert records and test constraints

USE RetailInventoryDB;

INSERT INTO Category (CategoryName)
VALUES
('Electronics'),
('Groceries'),
('Clothing'),
('Furniture'),
('Stationery'),
('Sports'),
('Kitchen'),
('Toys'),
('Books'),
('Footwear');

INSERT INTO Supplier (SupplierName, SupplierPhone)
VALUES
('ABC Suppliers', '9000000001'),
('Global Traders', '9000000002'),
('Fresh Mart', '9000000003'),
('City Distributors', '9000000004'),
('Metro Supplies', '9000000005'),
('Prime Wholesale', '9000000006'),
('National Traders', '9000000007'),
('Smart Suppliers', '9000000008'),
('Universal Stores', '9000000009'),
('Super Distributors', '9000000010');

-- 3. Insert 10 Warehouses
INSERT INTO Warehouse (WarehouseName)
VALUES
('Chennai Warehouse'),
('Coimbatore Warehouse'),
('Madurai Warehouse'),
('Bangalore Warehouse'),
('Mumbai Warehouse'),
('Delhi Warehouse'),
('Hyderabad Warehouse'),
('Kochi Warehouse'),
('Pune Warehouse'),
('Salem Warehouse');

-- 4. Insert 10 Products
INSERT INTO Product (SKU, ProductName, CategoryID, SupplierID)
VALUES
('SKU101', 'Laptop', 1, 1),
('SKU102', 'Rice Bag', 2, 2),
('SKU103', 'T-Shirt', 3, 3),
('SKU104', 'Office Chair', 4, 4),
('SKU105', 'Notebook', 5, 5),
('SKU106', 'Football', 6, 6),
('SKU107', 'Cooking Pan', 7, 7),
('SKU108', 'Toy Car', 8, 8),
('SKU109', 'Story Book', 9, 9),
('SKU110', 'Running Shoes', 10, 10);
GO

-- 5. Insert 10 Stock Records
INSERT INTO Stock (ProductID, WarehouseID, Quantity, ReorderLevel)
VALUES
(1, 1, 50, 10),
(2, 2, 100, 20),
(3, 3, 75, 15),
(4, 4, 40, 10),
(5, 5, 200, 30),
(6, 6, 60, 10),
(7, 7, 90, 20),
(8, 8, 120, 25),
(9, 9, 80, 15),
(10, 10, 45, 10);


SELECT * FROM Category;
SELECT * FROM Supplier;
SELECT * FROM Warehouse;
SELECT * FROM Product;
SELECT * FROM Stock;

-- TEST 1: Duplicate SKU
BEGIN TRY
    INSERT INTO Product (SKU, ProductName, CategoryID, SupplierID)
    VALUES ('SKU101', 'Duplicate Laptop', 1, 1);
END TRY
BEGIN CATCH
    PRINT 'Test 1 - Duplicate SKU rejected: ' + ERROR_MESSAGE();
END CATCH;
GO

-- TEST 2: Missing parent Supplier
BEGIN TRY
    INSERT INTO Product (SKU, ProductName, CategoryID, SupplierID)
    VALUES ('SKU111', 'New Product', 1, 9999);
END TRY
BEGIN CATCH
    PRINT 'Test 2 - Missing supplier rejected: ' + ERROR_MESSAGE();
END CATCH;
GO

-- TEST 3: Negative quantity
BEGIN TRY
    INSERT INTO Stock (ProductID, WarehouseID, Quantity, ReorderLevel)
    VALUES (1, 2, -50, 10);
END TRY
BEGIN CATCH
    PRINT 'Test 3 - Negative quantity rejected: ' + ERROR_MESSAGE();
END CATCH;
GO

-- TEST 4: NULL mandatory column
BEGIN TRY
    INSERT INTO Category (CategoryName)
    VALUES (NULL);
END TRY
BEGIN CATCH
    PRINT 'Test 4 - NULL category name rejected: ' + ERROR_MESSAGE();
END CATCH;
GO
