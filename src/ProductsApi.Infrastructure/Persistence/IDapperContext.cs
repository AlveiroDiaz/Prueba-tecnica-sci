using System.Data;

namespace ProductsApi.Infrastructure.Persistence;

public interface IDapperContext
{
    IDbConnection CreateConnection();
}
