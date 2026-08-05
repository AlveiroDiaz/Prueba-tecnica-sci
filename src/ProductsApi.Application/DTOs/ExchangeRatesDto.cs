namespace ProductsApi.Application.DTOs;

/// <summary>Snapshot of exchange rates for a base currency, as returned by the external provider.</summary>
public class ExchangeRatesDto
{
    public string BaseCurrency { get; set; } = string.Empty;
    public DateTime RetrievedAt { get; set; }
    public IReadOnlyDictionary<string, decimal> Rates { get; set; } = new Dictionary<string, decimal>();
}
