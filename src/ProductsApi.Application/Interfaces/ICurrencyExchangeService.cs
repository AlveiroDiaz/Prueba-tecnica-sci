using ProductsApi.Application.DTOs;

namespace ProductsApi.Application.Interfaces;

/// <summary>
/// Adapter abstraction over the external currency exchange rate provider.
/// Keeps the rest of the application decoupled from the concrete API used.
/// </summary>
public interface ICurrencyExchangeService
{
    Task<ExchangeRatesDto> GetRatesAsync(string baseCurrency, CancellationToken cancellationToken = default);
}
