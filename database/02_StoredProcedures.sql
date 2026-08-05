/*
    02_StoredProcedures.sql
    CRUD Stored Procedures for dbo.Products.
    Uses CREATE OR ALTER so the script is idempotent and safe to re-run.
*/

USE ProductsDb;
GO

-- ============================================================
-- sp_Product_Create
-- Inserts a new product and returns the created row.
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_Product_Create
    @Name        NVARCHAR(200),
    @Description NVARCHAR(1000) = NULL,
    @Price       DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Products (Name, Description, Price, CreatedDate)
    OUTPUT inserted.Id, inserted.Name, inserted.Description, inserted.Price, inserted.CreatedDate
    VALUES (@Name, @Description, @Price, GETDATE());
END
GO

-- ============================================================
-- sp_Product_GetAll
-- Returns all products ordered by Id.
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_Product_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, Description, Price, CreatedDate
    FROM dbo.Products
    ORDER BY Id;
END
GO

-- ============================================================
-- sp_Product_GetById
-- Returns a single product by Id (empty result set if not found).
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_Product_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, Description, Price, CreatedDate
    FROM dbo.Products
    WHERE Id = @Id;
END
GO

-- ============================================================
-- sp_Product_Update
-- Updates an existing product and returns the updated row.
-- Returns an empty result set if the Id does not exist.
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_Product_Update
    @Id          INT,
    @Name        NVARCHAR(200),
    @Description NVARCHAR(1000) = NULL,
    @Price       DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Products
    SET Name = @Name,
        Description = @Description,
        Price = @Price
    OUTPUT inserted.Id, inserted.Name, inserted.Description, inserted.Price, inserted.CreatedDate
    WHERE Id = @Id;
END
GO

-- ============================================================
-- sp_Product_Delete
-- Deletes a product by Id and returns the deleted Id.
-- Returns an empty result set if the Id does not exist.
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.sp_Product_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Products
    OUTPUT deleted.Id
    WHERE Id = @Id;
END
GO
