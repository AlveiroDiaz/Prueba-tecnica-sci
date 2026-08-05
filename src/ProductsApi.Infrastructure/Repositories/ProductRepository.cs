using System.Data;
using Dapper;
using ProductsApi.Domain.Entities;
using ProductsApi.Domain.Interfaces;
using ProductsApi.Infrastructure.Persistence;

namespace ProductsApi.Infrastructure.Repositories;

/// <summary>
/// Product persistence implemented exclusively through SQL Server Stored Procedures,
/// using Dapper to map result sets to <see cref="Product"/> instances.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly IDapperContext _context;

    public ProductRepository(IDapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _context.CreateConnection();

        var command = new CommandDefinition(
            StoredProcedures.GetAll,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QueryAsync<Product>(command);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _context.CreateConnection();

        var command = new CommandDefinition(
            StoredProcedures.GetById,
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Product>(command);
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = _context.CreateConnection();

        var command = new CommandDefinition(
            StoredProcedures.Create,
            new { product.Name, product.Description, product.Price },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleAsync<Product>(command);
    }

    public async Task<Product?> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = _context.CreateConnection();

        var command = new CommandDefinition(
            StoredProcedures.Update,
            new { product.Id, product.Name, product.Description, product.Price },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Product>(command);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = _context.CreateConnection();

        var command = new CommandDefinition(
            StoredProcedures.Delete,
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        var deletedId = await connection.QuerySingleOrDefaultAsync<int?>(command);
        return deletedId.HasValue;
    }
}
