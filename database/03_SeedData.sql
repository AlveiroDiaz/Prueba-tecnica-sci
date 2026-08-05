/*
    03_SeedData.sql
    Optional sample data for manual testing / demos.
*/

USE ProductsDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    EXEC dbo.sp_Product_Create @Name = N'Wireless Mouse',      @Description = N'Ergonomic 2.4GHz wireless mouse', @Price = 19.99;
    EXEC dbo.sp_Product_Create @Name = N'Mechanical Keyboard', @Description = N'RGB backlit mechanical keyboard', @Price = 59.90;
    EXEC dbo.sp_Product_Create @Name = N'27" Monitor',         @Description = N'4K UHD IPS monitor',              @Price = 299.00;
END
GO
