using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ProductsApi.Infrastructure.Persistence;

public class DapperContext : IDapperContext
{
    private readonly string _connectionString;

    public DapperContext(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("ProductsDb")
            ?? throw new InvalidOperationException("Connection string 'ProductsDb' was not found in configuration.");
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
