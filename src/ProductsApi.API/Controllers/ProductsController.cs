using Microsoft.AspNetCore.Mvc;
using ProductsApi.Application.Common;
using ProductsApi.Application.DTOs;
using ProductsApi.Application.Interfaces;

namespace ProductsApi.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _productService.GetAllAsync(cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : ToErrorResponse(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _productService.CreateAsync(dto, cancellationToken);
        if (!result.IsSuccess)
            return ToErrorResponse(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var result = await _productService.UpdateAsync(id, dto, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : ToErrorResponse(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : ToErrorResponse(result);
    }

    /// <summary>Real-world API consumption use case: converts a product's price to another currency using a live exchange rate.</summary>
    [HttpGet("{id:int}/converted-price")]
    [ProducesResponseType(typeof(ProductWithConvertedPriceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetConvertedPrice(int id, [FromQuery] string targetCurrency, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(targetCurrency))
            return BadRequest(new { message = "targetCurrency query parameter is required (e.g. ?targetCurrency=EUR)." });

        var result = await _productService.GetConvertedPriceAsync(id, targetCurrency, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : ToErrorResponse(result);
    }

    private IActionResult ToErrorResponse<T>(Result<T> result) => result.ErrorType switch
    {
        ErrorType.NotFound => NotFound(new { message = result.ErrorMessage }),
        ErrorType.Validation => BadRequest(new { message = result.ErrorMessage, errors = result.ValidationErrors }),
        ErrorType.ExternalServiceError => StatusCode(StatusCodes.Status502BadGateway, new { message = result.ErrorMessage }),
        _ => StatusCode(StatusCodes.Status500InternalServerError, new { message = result.ErrorMessage })
    };
}
