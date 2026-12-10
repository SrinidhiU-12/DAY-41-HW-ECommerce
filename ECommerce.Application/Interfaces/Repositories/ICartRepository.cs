
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(int userId);

    Task<Cart> AddAsync(Cart cart);

    Task<CartItem?> GetItemAsync(int cartId, int productId);

    Task<CartItem> AddItemAsync(CartItem cartItem);

    Task UpdateItemAsync(CartItem cartItem);

    Task<bool> RemoveItemAsync(int cartId, int productId);

    Task SaveChangesAsync();
}
