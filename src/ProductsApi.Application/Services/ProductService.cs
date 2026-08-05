using FluentValidation;
using FluentValidation.Results;
using ProductsApi.Application.Common;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using ProductsApi.Application.Mapping;
using ProductsApi.Domain.Interfaces;

namespace ProductsApi.Application.Services;

public class ProductService : IProductService
{
    private const string BaseCurrency = "USD";

    private readonly IProductRepository _repository;
    private readonly ICurrencyExchangeService _exchangeService;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductService(
        IProductRepository repository,
        ICurrencyExchangeService exchangeService,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _repository = repository;
        _exchangeService = exchangeService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<Result<IEnumerable<ProductDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        return Result<IEnumerable<ProductDto>>.Success(products.ToDto());
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return Result<ProductDto>.NotFound($"Product with Id {id} was not found.");

        return Result<ProductDto>.Success(product.ToDto());
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<ProductDto>.ValidationFailed(ToErrorDictionary(validation));

        var created = await _repository.CreateAsync(dto.ToEntity(), cancellationToken);
        return Result<ProductDto>.Success(created.ToDto());
    }

    public async Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<ProductDto>.ValidationFailed(ToErrorDictionary(validation));

        var updated = await _repository.UpdateAsync(dto.ToEntity(id), cancellationToken);
        if (updated is null)
            return Result<ProductDto>.NotFound($"Product with Id {id} was not found.");

        return Result<ProductDto>.Success(updated.ToDto());
    }

    public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return Result<bool>.NotFound($"Product with Id {id} was not found.");

        return Result<bool>.Success(true);
    }

    public async Task<Result<ProductWithConvertedPriceDto>> GetConvertedPriceAsync(int id, string targetCurrency, CancellationToken cancellationToken = default)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return Result<ProductWithConvertedPriceDto>.NotFound($"Product with Id {id} was not found.");

        ExchangeRatesDto rates;
        try
        {
            rates = await _exchangeService.GetRatesAsync(BaseCurrency, cancellationToken);
        }
        catch (Exception ex)
        {
            return Result<ProductWithConvertedPriceDto>.ExternalError($"Could not retrieve exchange rates: {ex.Message}");
        }

        var normalizedTarget = targetCurrency.Trim().ToUpperInvariant();
        if (!rates.Rates.TryGetValue(normalizedTarget, out var rate))
            return Result<ProductWithConvertedPriceDto>.Failure($"Currency '{normalizedTarget}' is not supported by the exchange rate provider.");

        var dto = new ProductWithConvertedPriceDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            BaseCurrency = BaseCurrency,
            TargetCurrency = normalizedTarget,
            ExchangeRate = rate,
            ConvertedPrice = Math.Round(product.Price * rate, 2),
            CreatedDate = product.CreatedDate
        };

        return Result<ProductWithConvertedPriceDto>.Success(dto);
    }

    private static IReadOnlyDictionary<string, string[]> ToErrorDictionary(ValidationResult validationResult) =>
        validationResult.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
}
