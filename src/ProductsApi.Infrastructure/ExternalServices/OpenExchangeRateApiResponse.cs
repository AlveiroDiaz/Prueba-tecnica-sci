using System.Text.Json.Serialization;

namespace ProductsApi.Infrastructure.ExternalServices;

/// <summary>Deserialization model for the open.er-api.com "/v6/latest/{base}" response.</summary>
internal class OpenExchangeRateApiResponse
{
    [JsonPropertyName("result")]
    public string Result { get; set; } = string.Empty;

    [JsonPropertyName("base_code")]
    public string BaseCode { get; set; } = string.Empty;

    [JsonPropertyName("time_last_update_utc")]
    public string? TimeLastUpdateUtc { get; set; }

    [JsonPropertyName("rates")]
    public Dictionary<string, decimal> Rates { get; set; } = new();
}
