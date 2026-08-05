using ProductsApi.Application.DTOs;
using ProductsApi.Domain.Entities;

namespace ProductsApi.Application.Mapping;

/// <summary>Explicit mapping between the Product domain entity and its Application DTOs.</summary>
public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CreatedDate = product.CreatedDate
    };

    public static IEnumerable<ProductDto> ToDto(this IEnumerable<Product> products) =>
        products.Select(p => p.ToDto());

    public static Product ToEntity(this CreateProductDto dto) => new()
    {
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price
    };

    public static Product ToEntity(this UpdateProductDto dto, int id) => new()
    {
        Id = id,
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price
    };
}
