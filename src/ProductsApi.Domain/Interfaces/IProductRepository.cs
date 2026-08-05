using ProductsApi.Domain.Entities;

namespace ProductsApi.Domain.Interfaces;

/// <summary>
/// Persistence abstraction for Products. Implementations must perform all
/// data access through SQL Server Stored Procedures.
/// </summary>
public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Returns the updated product, or null if no product with the given Id exists.</summary>
    Task<Product?> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>Returns true if a product was deleted, false if no product with the given Id existed.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
