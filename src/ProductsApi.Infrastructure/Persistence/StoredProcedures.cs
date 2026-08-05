namespace ProductsApi.Infrastructure.Persistence;

/// <summary>Names of the SQL Server Stored Procedures used for Product persistence.</summary>
internal static class StoredProcedures
{
    public const string GetAll = "dbo.sp_Product_GetAll";
    public const string GetById = "dbo.sp_Product_GetById";
    public const string Create = "dbo.sp_Product_Create";
    public const string Update = "dbo.sp_Product_Update";
    public const string Delete = "dbo.sp_Product_Delete";
}
