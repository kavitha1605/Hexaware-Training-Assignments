erDiagram

&#x20;   CUSTOMER ||--|| CUSTOMER\_KYC : has

&#x20;   CUSTOMER ||--o{ ACCOUNT : owns

&#x20;   BRANCH ||--o{ ACCOUNT : maintains

&#x20;   RELATIONSHIP\_MANAGER ||--o{ ACCOUNT : manages

&#x20;   ACCOUNT\_TYPE ||--o{ ACCOUNT : classifies



&#x20;   CUSTOMER {

&#x20;       int CustomerID PK

&#x20;       string CustomerName

&#x20;       string Phone

&#x20;       string Address

&#x20;   }



&#x20;   CUSTOMER\_KYC {

&#x20;       int CustomerID PK, FK

&#x20;       string KYCDetails

&#x20;   }



&#x20;   BRANCH {

&#x20;       int BranchID PK

&#x20;       string BranchName

&#x20;       string BranchAddress

&#x20;   }



&#x20;   RELATIONSHIP\_MANAGER {

&#x20;       int ManagerID PK

&#x20;       string ManagerName

&#x20;   }



&#x20;   ACCOUNT\_TYPE {

&#x20;       int AccountTypeID PK

&#x20;       string AccountTypeName

&#x20;   }



&#x20;   ACCOUNT {

&#x20;       int AccountID PK

&#x20;       string AccountNumber UK

&#x20;       int CustomerID FK

&#x20;       int BranchID FK

&#x20;       int ManagerID FK

&#x20;       int AccountTypeID FK

&#x20;       decimal Balance

&#x20;   }

