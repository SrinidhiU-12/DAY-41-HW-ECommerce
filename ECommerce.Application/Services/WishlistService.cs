
using ECommerce.Application.DTOs.Wishlists;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IWishlistRepository _wishlistRepository;
    private readonly IProductRepository _productRepository;

    public WishlistService(
        IWishlistRepository wishlistRepository,
        IProductRepository productRepository)
    {
        _wishlistRepository = wishlistRepository;
        _productRepository = productRepository;
    }

    public async Task<List<WishlistDto>> GetMyWishlistAsync(int userId)
    {
        var wishlistItems = await _wishlistRepository
            .GetByUserIdAsync(userId);

        return wishlistItems.Select(MapToDto).ToList();
    }

    public async Task<WishlistDto?> AddAsync(int userId, int productId)
    {
        // Check whether the product exists
        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null || !product.IsActive)
            return null;

        // Prevent duplicate wishlist entries
        var alreadyExists = await _wishlistRepository
            .ExistsAsync(userId, productId);

        if (alreadyExists)
            throw new InvalidOperationException(
                "Product is already in your wishlist.");

        var wishlist = new Wishlist
        {
            UserId = userId,
            ProductId = productId
        };

        await _wishlistRepository.AddAsync(wishlist);

        return new WishlistDto
        {
            WishlistId = wishlist.WishlistId,
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.CategoryName,
            AddedAt = wishlist.AddedAt
        };
    }

    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        return await _wishlistRepository
            .RemoveAsync(userId, productId);
    }

    public async Task<bool> ExistsAsync(int userId, int productId)
    {
        return await _wishlistRepository
            .ExistsAsync(userId, productId);
    }

    private static WishlistDto MapToDto(Wishlist wishlist)
    {
        return new WishlistDto
        {
            WishlistId = wishlist.WishlistId,
            ProductId = wishlist.ProductId,
            ProductName = wishlist.Product.ProductName,
            Description = wishlist.Product.Description,
            ImageUrl = wishlist.Product.ImageUrl,
            Price = wishlist.Product.Price,
            CategoryId = wishlist.Product.CategoryId,
            CategoryName = wishlist.Product.Category.CategoryName,
            AddedAt = wishlist.AddedAt
        };
    }
}
