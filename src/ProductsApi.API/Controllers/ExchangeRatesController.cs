using Microsoft.AspNetCore.Mvc;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;

namespace ProductsApi.API.Controllers;

[ApiController]
[Route("api/exchangerates")]
public class ExchangeRatesController : ControllerBase
{
    private readonly ICurrencyExchangeService _exchangeService;

    public ExchangeRatesController(ICurrencyExchangeService exchangeService)
    {
        _exchangeService = exchangeService;
    }

    [HttpGet("{baseCurrency}")]
    [ProducesResponseType(typeof(ExchangeRatesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetRates(string baseCurrency, CancellationToken cancellationToken)
    {
        try
        {
            var rates = await _exchangeService.GetRatesAsync(baseCurrency, cancellationToken);
            return Ok(rates);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { message = ex.Message });
        }
    }
}
