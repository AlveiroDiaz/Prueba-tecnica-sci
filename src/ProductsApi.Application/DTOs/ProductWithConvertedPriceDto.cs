namespace ProductsApi.Application.DTOs;

/// <summary>
/// A product whose price has been converted to a target currency using a
/// live exchange rate obtained from the external currency API.
/// </summary>
public class ProductWithConvertedPriceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string BaseCurrency { get; set; } = "USD";
    public string TargetCurrency { get; set; } = string.Empty;
    public decimal ExchangeRate { get; set; }
    public decimal ConvertedPrice { get; set; }
    public DateTime CreatedDate { get; set; }
}
