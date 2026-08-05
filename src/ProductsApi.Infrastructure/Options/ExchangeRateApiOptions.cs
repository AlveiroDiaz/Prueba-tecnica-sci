namespace ProductsApi.Infrastructure.Options;

public class ExchangeRateApiOptions
{
    public const string SectionName = "ExchangeRateApi";

    public string BaseUrl { get; set; } = "https://open.er-api.com/v6/";
}
