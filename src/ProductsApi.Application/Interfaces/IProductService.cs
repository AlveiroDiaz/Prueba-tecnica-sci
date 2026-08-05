using ProductsApi.Application.Common;
using ProductsApi.Application.DTOs;

namespace ProductsApi.Application.Interfaces;

public interface IProductService
{
    Task<Result<IEnumerable<ProductDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<ProductDto>> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);

    Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Gets a product with its price converted to <paramref name="targetCurrency"/> using a live exchange rate.</summary>
    Task<Result<ProductWithConvertedPriceDto>> GetConvertedPriceAsync(int id, string targetCurrency, CancellationToken cancellationToken = default);
}
