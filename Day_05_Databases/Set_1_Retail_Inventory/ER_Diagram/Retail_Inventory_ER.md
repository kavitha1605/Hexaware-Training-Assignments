erDiagram

&#x20;   CATEGORY ||--o{ PRODUCT : contains

&#x20;   SUPPLIER ||--o{ PRODUCT : supplies

&#x20;   PRODUCT ||--o{ STOCK : has

&#x20;   WAREHOUSE ||--o{ STOCK : stores



&#x20;   CATEGORY {

&#x20;       int CategoryID PK

&#x20;       string CategoryName

&#x20;   }



&#x20;   SUPPLIER {

&#x20;       int SupplierID PK

&#x20;       string SupplierName

&#x20;       string SupplierPhone

&#x20;   }



&#x20;   PRODUCT {

&#x20;       int ProductID PK

&#x20;       string SKU UK

&#x20;       string ProductName

&#x20;       int CategoryID FK

&#x20;       int SupplierID FK

&#x20;   }



&#x20;   WAREHOUSE {

&#x20;       int WarehouseID PK

&#x20;       string WarehouseName

&#x20;   }



&#x20;   STOCK {

&#x20;       int StockID PK

&#x20;       int ProductID FK

&#x20;       int WarehouseID FK

&#x20;       int Quantity

&#x20;       int ReorderLevel

&#x20;   }

