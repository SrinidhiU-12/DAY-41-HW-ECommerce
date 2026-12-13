//using ECommerce.Application.Interfaces.Repositories;
//using ECommerce.Domain.Entities;
//using ECommerce.Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;

//namespace ECommerce.Infrastructure.Repositories;

//public class ProductRepository : IProductRepository
//{
//    private readonly AppDbContext _context;

//    public ProductRepository(AppDbContext context)
//    {
//        _context = context;
//    }

//    public async Task<List<Product>> GetAllAsync()
//    {
//        return await _context.Products
//            .Include(p => p.Category)
//            .ToListAsync();
//    }

//    public async Task<Product?> GetByIdAsync(int id)
//    {
//        return await _context.Products
//            .Include(p => p.Category)
//            .FirstOrDefaultAsync(p => p.ProductId == id);
//    }

//    public async Task AddAsync(Product product)
//    {
//        await _context.Products.AddAsync(product);
//    }

//    public void Update(Product product)
//    {
//        _context.Products.Update(product);
//    }

//    public void Delete(Product product)
//    {
//        _context.Products.Remove(product);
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

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
    .Include(p => p.Category)
    .Include(p => p.Inventory)
    .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
        .Include(p => p.Category)
        .Include(p => p.Inventory)
        .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<(List<Product> Products, int TotalCount)> GetFilteredAsync(
        string? search,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortBy,
        int pageNumber,
        int pageSize)
    {
       
            var query = _context.Products
    .AsNoTracking()
    .Include(p => p.Category)
    .Include(p => p.Inventory)
    .AsQueryable();

        // Search by product name or description
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.ProductName.Contains(search) ||
                p.Description.Contains(search));
        }

        // Filter by category
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        // Filter by minimum price
        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        // Filter by maximum price
        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        // Count matching products before pagination
        var totalCount = await query.CountAsync();

        // Sorting
        query = sortBy?.Trim().ToLowerInvariant() switch
        {
            "price-low-to-high" or "price-asc" =>
                query.OrderBy(p => p.Price),

            "price-high-to-low" or "price-desc" =>
                query.OrderByDescending(p => p.Price),

            "newest-first" or "newest" =>
                query.OrderByDescending(p => p.CreatedAt),

            _ => query.OrderBy(p => p.ProductId)
        };

        // Pagination
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var products = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (products, totalCount);
    }
}
