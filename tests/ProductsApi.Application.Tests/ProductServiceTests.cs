using FluentAssertions;
using Moq;
using ProductsApi.Application.Common;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;
using ProductsApi.Application.Services;
using ProductsApi.Application.Validators;
using ProductsApi.Domain.Entities;
using ProductsApi.Domain.Interfaces;
using Xunit;

namespace ProductsApi.Application.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock = new();
    private readonly Mock<ICurrencyExchangeService> _exchangeServiceMock = new();
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _sut = new ProductService(
            _repositoryMock.Object,
            _exchangeServiceMock.Object,
            new CreateProductDtoValidator(),
            new UpdateProductDtoValidator());
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsSuccessWithMappedDto()
    {
        var product = new Product { Id = 1, Name = "Mouse", Description = "Wireless", Price = 19.99m, CreatedDate = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var result = await _sut.GetByIdAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Mouse");
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        var result = await _sut.GetByIdAsync(99);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidDto_ReturnsValidationError_AndDoesNotCallRepository()
    {
        var dto = new CreateProductDto { Name = "", Price = -5 };

        var result = await _sut.CreateAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.Validation);
        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithValidDto_CreatesAndReturnsMappedProduct()
    {
        var dto = new CreateProductDto { Name = "Keyboard", Description = "Mechanical", Price = 59.90m };
        var createdEntity = new Product { Id = 10, Name = dto.Name, Description = dto.Description, Price = dto.Price, CreatedDate = DateTime.UtcNow };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.Is<Product>(p => p.Name == dto.Name), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdEntity);

        var result = await _sut.CreateAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(10);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var dto = new UpdateProductDto { Name = "Updated", Price = 10m };
        _repositoryMock
            .Setup(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _sut.UpdateAsync(1, dto);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_ReturnsSuccess()
    {
        _repositoryMock.Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.DeleteAsync(1);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        _repositoryMock.Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await _sut.DeleteAsync(1);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task GetConvertedPriceAsync_WhenProductAndCurrencyExist_ReturnsConvertedPrice()
    {
        var product = new Product { Id = 1, Name = "Mouse", Price = 100m, CreatedDate = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _exchangeServiceMock
            .Setup(e => e.GetRatesAsync("USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExchangeRatesDto
            {
                BaseCurrency = "USD",
                RetrievedAt = DateTime.UtcNow,
                Rates = new Dictionary<string, decimal> { ["EUR"] = 0.9m }
            });

        var result = await _sut.GetConvertedPriceAsync(1, "eur");

        result.IsSuccess.Should().BeTrue();
        result.Value!.ConvertedPrice.Should().Be(90m);
        result.Value.TargetCurrency.Should().Be("EUR");
    }

    [Fact]
    public async Task GetConvertedPriceAsync_WhenCurrencyIsNotSupported_ReturnsFailure()
    {
        var product = new Product { Id = 1, Name = "Mouse", Price = 100m, CreatedDate = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        _exchangeServiceMock
            .Setup(e => e.GetRatesAsync("USD", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ExchangeRatesDto { BaseCurrency = "USD", Rates = new Dictionary<string, decimal>() });

        var result = await _sut.GetConvertedPriceAsync(1, "XXX");

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ErrorType.Unexpected);
    }
}
