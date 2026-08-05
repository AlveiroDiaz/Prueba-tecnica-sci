/*
    01_CreateDatabase.sql
    Creates the ProductsDb database and the Products table.
    Safe to re-run: uses existence checks before creating objects.
*/

IF DB_ID(N'ProductsDb') IS NULL
BEGIN
    CREATE DATABASE ProductsDb;
END
GO

USE ProductsDb;
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = N'Products' AND schema_id = SCHEMA_ID(N'dbo'))
BEGIN
    CREATE TABLE dbo.Products
    (
        Id            INT             IDENTITY(1,1)   NOT NULL,
        Name          NVARCHAR(200)                   NOT NULL,
        Description   NVARCHAR(1000)                  NULL,
        Price         DECIMAL(18,2)                   NOT NULL,
        CreatedDate   DATETIME                         NOT NULL
            CONSTRAINT DF_Products_CreatedDate DEFAULT (GETDATE()),

        CONSTRAINT PK_Products PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT CK_Products_Price CHECK (Price >= 0)
    );
END
GO
