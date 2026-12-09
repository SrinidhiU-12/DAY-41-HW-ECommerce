
using ECommerce.Application.DTOs.Wishlists;

namespace ECommerce.Application.Interfaces.Services;

public interface IWishlistService
{
    Task<List<WishlistDto>> GetMyWishlistAsync(int userId);

    Task<WishlistDto?> AddAsync(int userId, int productId);

    Task<bool> RemoveAsync(int userId, int productId);

    Task<bool> ExistsAsync(int userId, int productId);
}
