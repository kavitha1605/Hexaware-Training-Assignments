USE RetailInventoryDB;

CREATE SEQUENCE dbo.PurchaseOrderSequence
    START WITH 1001
    INCREMENT BY 1;

SELECT NEXT VALUE FOR dbo.PurchaseOrderSequence AS PurchaseOrderNumber;

SELECT NEXT VALUE FOR dbo.PurchaseOrderSequence AS PurchaseOrderNumber;