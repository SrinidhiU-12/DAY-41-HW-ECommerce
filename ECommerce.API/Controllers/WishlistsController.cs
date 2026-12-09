
using System.Security.Claims;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WishlistsController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistsController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userId, out var id))
            return id;

        return null;
    }

    // GET: api/wishlists
    [HttpGet]
    public async Task<IActionResult> GetMyWishlist()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var wishlist = await _wishlistService
            .GetMyWishlistAsync(userId.Value);

        return Ok(wishlist);
    }

    // POST: api/wishlists/{productId}
    [HttpPost("{productId:int}")]
    public async Task<IActionResult> AddToWishlist(int productId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var wishlistItem = await _wishlistService
                .AddAsync(userId.Value, productId);

            if (wishlistItem == null)
                return NotFound(new
                {
                    message = "Product not found or inactive."
                });

            return CreatedAtAction(
                nameof(GetMyWishlist),
                wishlistItem);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/wishlists/{productId}
    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> RemoveFromWishlist(int productId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var removed = await _wishlistService
            .RemoveAsync(userId.Value, productId);

        if (!removed)
            return NotFound(new
            {
                message = "Product not found in your wishlist."
            });

        return NoContent();
    }

    // GET: api/wishlists/{productId}/exists
    [HttpGet("{productId:int}/exists")]
    public async Task<IActionResult> CheckWishlist(int productId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var exists = await _wishlistService
            .ExistsAsync(userId.Value, productId);

        return Ok(new
        {
            productId,
            exists
        });
    }
}
