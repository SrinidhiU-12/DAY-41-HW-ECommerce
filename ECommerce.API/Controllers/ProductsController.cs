
using Microsoft.AspNetCore.Authorization;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Fetching all products.");

        var products = await _productService.GetAllAsync();

        _logger.LogInformation("Successfully fetched all products.");

        return Ok(products);
    }

    [HttpGet("catalog")]
    public async Task<IActionResult> GetCatalog(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? sortBy,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            _logger.LogInformation(
                "Fetching product catalog. Page: {PageNumber}, PageSize: {PageSize}",
                pageNumber, pageSize);

            var catalog = await _productService.GetCatalogAsync(
                search, categoryId, minPrice, maxPrice, sortBy, pageNumber, pageSize);

            return Ok(catalog);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid product catalog request.");

            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
        {
            _logger.LogWarning("Product {ProductId} not found.", id);

            return NotFound(new { message = "Product not found." });
        }

        _logger.LogInformation("Successfully retrieved product {ProductId}.", id);

        return Ok(product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        try
        {
            var product = await _productService.CreateAsync(dto);

            _logger.LogInformation(
                "Product {ProductId} created successfully.",
                product!.ProductId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.ProductId },
                product);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid product creation request.");

            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Referenced resource not found during product creation.");

            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateProductDto dto)
    {
        try
        {
            var product = await _productService.UpdateAsync(id, dto);

            if (product == null)
            {
                _logger.LogWarning("Product {ProductId} not found for update.", id);

                return NotFound(new { message = "Product not found." });
            }

            _logger.LogInformation("Product {ProductId} updated successfully.", id);

            return Ok(product);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid update request for product {ProductId}.", id);

            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Referenced resource not found while updating product {ProductId}.", id);

            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogWarning("Product {ProductId} not found for deletion.", id);

            return NotFound(new { message = "Product not found." });
        }

        _logger.LogInformation("Product {ProductId} deleted successfully.", id);

        return NoContent();
    }
}
