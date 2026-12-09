
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

public interface IWishlistRepository
{
    Task<List<Wishlist>> GetByUserIdAsync(int userId);

    Task<Wishlist?> GetByIdAsync(int wishlistId);

    Task<bool> ExistsAsync(int userId, int productId);

    Task<Wishlist> AddAsync(Wishlist wishlist);

    Task<bool> RemoveAsync(int userId, int productId);
}
