using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;

namespace ProductsApi.Infrastructure.ExternalServices;

/// <summary>
/// Adapter for the open.er-api.com public exchange rate API. Consumers depend
/// only on <see cref="ICurrencyExchangeService"/>, so the provider can be
/// swapped without touching Application or API layers.
/// </summary>
public class ExchangeRateService : ICurrencyExchangeService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExchangeRateService> _logger;

    public ExchangeRateService(HttpClient httpClient, ILogger<ExchangeRateService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ExchangeRatesDto> GetRatesAsync(string baseCurrency, CancellationToken cancellationToken = default)
    {
        var normalizedBase = baseCurrency.Trim().ToUpperInvariant();

        var response = await _httpClient.GetFromJsonAsync<OpenExchangeRateApiResponse>(
            $"latest/{normalizedBase}", cancellationToken);

        if (response is null || !string.Equals(response.Result, "success", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Exchange rate provider returned an unsuccessful response for base currency {BaseCurrency}", normalizedBase);
            throw new InvalidOperationException($"Exchange rate provider did not return valid rates for '{normalizedBase}'.");
        }

        return new ExchangeRatesDto
        {
            BaseCurrency = response.BaseCode,
            RetrievedAt = DateTime.UtcNow,
            Rates = response.Rates
        };
    }
}
