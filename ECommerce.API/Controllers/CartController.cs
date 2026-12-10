
using System.Security.Claims;
using ECommerce.Application.DTOs.Carts;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CartsController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartsController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userId, out var id))
            return id;

        return null;
    }

    // GET: api/carts
    [HttpGet]
    public async Task<IActionResult> GetMyCart()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var cart = await _cartService.GetMyCartAsync(userId.Value);

        return Ok(cart);
    }

    // POST: api/carts/items
    [HttpPost("items")]
    public async Task<IActionResult> AddItem(CartItemRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var cart = await _cartService.AddItemAsync(
                userId.Value,
                request.ProductId,
                request.Quantity);

            return Ok(cart);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/carts/items/{productId}
    [HttpPut("items/{productId:int}")]
    public async Task<IActionResult> UpdateItem(
        int productId,
        CartItemRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        if (productId != request.ProductId)
            return BadRequest(new
            {
                message = "Product ID in the URL and request body must match."
            });

        try
        {
            var cart = await _cartService.UpdateItemAsync(
                userId.Value,
                productId,
                request.Quantity);

            return Ok(cart);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/carts/items/{productId}
    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var removed = await _cartService.RemoveItemAsync(
            userId.Value,
            productId);

        if (!removed)
            return NotFound(new
            {
                message = "Product not found in your cart."
            });

        return NoContent();
    }
}
