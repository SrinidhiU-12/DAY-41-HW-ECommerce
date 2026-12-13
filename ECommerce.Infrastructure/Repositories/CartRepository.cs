
//using ECommerce.Application.Interfaces.Repositories;
//using ECommerce.Domain.Entities;
//using ECommerce.Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;

//namespace ECommerce.Infrastructure.Repositories;

//public class CartRepository : ICartRepository
//{
//    private readonly AppDbContext _context;

//    public CartRepository(AppDbContext context)
//    {
//        _context = context;
//    }

//    public async Task<Cart?> GetByUserIdAsync(int userId)
//    {
//        return await _context.Carts
//            .Include(c => c.CartItems)
//                .ThenInclude(ci => ci.Product)
//                    .ThenInclude(p => p.Category)
//            .FirstOrDefaultAsync(c => c.UserId == userId);
//    }

//    public async Task<Cart> AddAsync(Cart cart)
//    {
//        await _context.Carts.AddAsync(cart);
//        await _context.SaveChangesAsync();

//        return cart;
//    }

//    public async Task<CartItem?> GetItemAsync(int cartId, int productId)
//    {
//        return await _context.CartItems
//            .FirstOrDefaultAsync(ci =>
//                ci.CartId == cartId &&
//                ci.ProductId == productId);
//    }

//    public async Task<CartItem> AddItemAsync(CartItem cartItem)
//    {
//        await _context.CartItems.AddAsync(cartItem);
//        await _context.SaveChangesAsync();

//        return cartItem;
//    }

//    public async Task UpdateItemAsync(CartItem cartItem)
//    {
//        _context.CartItems.Update(cartItem);
//        await _context.SaveChangesAsync();
//    }

//    public async Task<bool> RemoveItemAsync(int cartId, int productId)
//    {
//        var item = await GetItemAsync(cartId, productId);

//        if (item is null)
//            return false;

//        _context.CartItems.Remove(item);
//        await _context.SaveChangesAsync();

//        return true;
//    }

//    public async Task SaveChangesAsync()
//    {
//        await _context.SaveChangesAsync();
//    }
//}



using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetByUserIdAsync(int userId)
    {
        return await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Category)
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<Cart> AddAsync(Cart cart)
    {
        await _context.Carts.AddAsync(cart);
        await _context.SaveChangesAsync();

        return cart;
    }

    public async Task<CartItem?> GetItemAsync(int cartId, int productId)
    {
        return await _context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.CartId == cartId &&
                ci.ProductId == productId);
    }

    public async Task<CartItem> AddItemAsync(CartItem cartItem)
    {
        await _context.CartItems.AddAsync(cartItem);
        await _context.SaveChangesAsync();

        return cartItem;
    }

    public async Task UpdateItemAsync(CartItem cartItem)
    {
        _context.CartItems.Update(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> RemoveItemAsync(int cartId, int productId)
    {
        var item = await GetItemAsync(cartId, productId);

        if (item is null)
            return false;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
