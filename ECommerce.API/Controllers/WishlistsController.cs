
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
    private readonly ILogger<WishlistsController> _logger;

    public WishlistsController(
        IWishlistService wishlistService,
        ILogger<WishlistsController> logger)
    {
        _wishlistService = wishlistService;
        _logger = logger;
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
        {
            _logger.LogWarning("Wishlist request failed: user identity is invalid.");
            return Unauthorized();
        }

        _logger.LogInformation("Fetching wishlist for user {UserId}.", userId.Value);

        var wishlist = await _wishlistService
            .GetMyWishlistAsync(userId.Value);

        _logger.LogInformation("Successfully fetched wishlist for user {UserId}.", userId.Value);

        return Ok(wishlist);
    }

    // POST: api/wishlists/{productId}
    [HttpPost("{productId:int}")]
    public async Task<IActionResult> AddToWishlist(int productId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
        {
            _logger.LogWarning("Add to wishlist failed: user identity is invalid.");
            return Unauthorized();
        }

        try
        {
            var wishlistItem = await _wishlistService
                .AddAsync(userId.Value, productId);

            if (wishlistItem == null)
            {
                _logger.LogWarning(
                    "Product {ProductId} not found or inactive while adding to wishlist.",
                    productId);

                return NotFound(new
                {
                    message = "Product not found or inactive."
                });
            }

            _logger.LogInformation(
                "Product {ProductId} added to wishlist for user {UserId}.",
                productId, userId.Value);

            return CreatedAtAction(
                nameof(GetMyWishlist),
                wishlistItem);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(
                ex,
                "Could not add product {ProductId} to wishlist for user {UserId}.",
                productId, userId.Value);

            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/wishlists/{productId}
    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> RemoveFromWishlist(int productId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
        {
            _logger.LogWarning("Remove from wishlist failed: user identity is invalid.");
            return Unauthorized();
        }

        var removed = await _wishlistService
            .RemoveAsync(userId.Value, productId);

        if (!removed)
        {
            _logger.LogWarning(
                "Product {ProductId} not found in wishlist for user {UserId}.",
                productId, userId.Value);

            return NotFound(new
            {
                message = "Product not found in your wishlist."
            });
        }

        _logger.LogInformation(
            "Product {ProductId} removed from wishlist for user {UserId}.",
            productId, userId.Value);

        return NoContent();
    }

    // GET: api/wishlists/{productId}/exists
    [HttpGet("{productId:int}/exists")]
    public async Task<IActionResult> CheckWishlist(int productId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
        {
            _logger.LogWarning("Wishlist check failed: user identity is invalid.");
            return Unauthorized();
        }

        var exists = await _wishlistService
            .ExistsAsync(userId.Value, productId);

        _logger.LogInformation(
            "Checked wishlist status for product {ProductId} and user {UserId}.",
            productId, userId.Value);

        return Ok(new
        {
            productId,
            exists
        });
    }
}
