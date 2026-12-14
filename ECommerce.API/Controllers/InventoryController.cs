
using ECommerce.Application.DTOs.Inventory;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    private readonly ILogger<InventoryController> _logger;

    public InventoryController(
      IInventoryService inventoryService,
      ILogger<InventoryController> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    // GET: api/inventory
    [HttpGet]
    public async Task<IActionResult> GetAllInventory()
    {
        var inventory = await _inventoryService.GetAllAsync();
        return Ok(inventory);
    }

    // GET: api/inventory/low-stock
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var inventory = await _inventoryService.GetLowStockAsync();
        return Ok(inventory);
    }

    // GET: api/inventory/out-of-stock
    [HttpGet("out-of-stock")]
    public async Task<IActionResult> GetOutOfStock()
    {
        var inventory = await _inventoryService.GetOutOfStockAsync();
        return Ok(inventory);
    }

    // PUT: api/inventory/product/{productId}/adjust
    [HttpPut("product/{productId:int}/adjust")]
    public async Task<IActionResult> AdjustStock(
        int productId,
        [FromBody] AdjustStockDto request)
    {
        try
        {
            var inventory = await _inventoryService.AdjustStockAsync(
                productId, request);

            _logger.LogInformation(
    "Inventory adjusted for Product {ProductId} by Admin {AdminUserId}",
    productId,
    User.FindFirst(
        System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

            return Ok(inventory);
        }
        catch (InvalidOperationException ex)
        {

            _logger.LogWarning(
    ex,
    "Inventory adjustment failed for Product {ProductId}",
    productId);


            return BadRequest(new { message = ex.Message });
        }
    }
}
