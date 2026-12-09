
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using ECommerce.Application.Interfaces.Repositories;

namespace ECommerce.Infrastructure.Repositories;

public class WishlistRepository : IWishlistRepository
{
    private readonly AppDbContext _context;

    public WishlistRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Wishlist>> GetByUserIdAsync(int userId)
    {
        return await _context.Wishlists
            .Include(w => w.Product)
            .ThenInclude(p => p.Category)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAt)
            .ToListAsync();
    }

    public async Task<Wishlist?> GetByIdAsync(int wishlistId)
    {
        return await _context.Wishlists
            .FirstOrDefaultAsync(w => w.WishlistId == wishlistId);
    }

    public async Task<bool> ExistsAsync(int userId, int productId)
    {
        return await _context.Wishlists
            .AnyAsync(w =>
                w.UserId == userId &&
                w.ProductId == productId);
    }

    public async Task<Wishlist> AddAsync(Wishlist wishlist)
    {
        await _context.Wishlists.AddAsync(wishlist);
        await _context.SaveChangesAsync();

        return wishlist;
    }

    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        var wishlist = await _context.Wishlists
            .FirstOrDefaultAsync(w =>
                w.UserId == userId &&
                w.ProductId == productId);

        if (wishlist is null)
            return false;

        _context.Wishlists.Remove(wishlist);
        await _context.SaveChangesAsync();

        return true;
    }
}
