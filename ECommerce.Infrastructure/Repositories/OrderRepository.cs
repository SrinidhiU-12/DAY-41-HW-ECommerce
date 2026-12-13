
//using ECommerce.Application.Interfaces.Repositories;
//using ECommerce.Domain.Entities;
//using ECommerce.Infrastructure.Data;
//using Microsoft.EntityFrameworkCore;

//namespace ECommerce.Infrastructure.Repositories;

//public class OrderRepository : IOrderRepository
//{
//    private readonly AppDbContext _context;

//    public OrderRepository(AppDbContext context)
//    {
//        _context = context;
//    }

//    public async Task<Order> CreateOrderAsync(Order order, Cart cart)
//    {
//        if (cart.CartItems.Count == 0)
//            throw new InvalidOperationException("Cart is empty.");

//        await using var transaction =
//            await _context.Database.BeginTransactionAsync();

//        try
//        {
//            foreach (var item in cart.CartItems)
//            {
//                var product = item.Product;

//                if (!product.IsActive)
//                    throw new InvalidOperationException(
//                        $"{product.ProductName} is unavailable.");

//                if (item.Quantity <= 0 ||
//                    item.Quantity > product.StockQuantity)
//                {
//                    throw new InvalidOperationException(
//                        $"Insufficient stock for {product.ProductName}.");
//                }

//                product.StockQuantity -= item.Quantity;
//            }

//            await _context.Orders.AddAsync(order);

//            _context.CartItems.RemoveRange(cart.CartItems);

//            await _context.SaveChangesAsync();

//            await transaction.CommitAsync();

//            return order;
//        }
//        catch
//        {
//            await transaction.RollbackAsync();
//            throw;
//        }
//    }

//    public async Task<List<Order>> GetByUserIdAsync(int userId)
//    {
//        return await _context.Orders
//            .AsNoTracking()
//            .Include(o => o.OrderItems)
//                .ThenInclude(oi => oi.Product)
//            .Include(o => o.Payment)
//            .Where(o => o.UserId == userId)
//            .OrderByDescending(o => o.OrderDate)
//            .ToListAsync();
//    }

//    public async Task<Order?> GetByIdAsync(int userId, int orderId)
//    {
//        return await _context.Orders
//            .Include(o => o.OrderItems)
//                .ThenInclude(oi => oi.Product)
//            .Include(o => o.Payment)
//            .FirstOrDefaultAsync(o =>
//                o.OrderId == orderId &&
//                o.UserId == userId);
//    }

//    public async Task<Order?> GetByOrderIdAsync(int orderId)
//    {
//        return await _context.Orders
//            .Include(o => o.OrderItems)
//                .ThenInclude(oi => oi.Product)
//            .Include(o => o.Payment)
//            .FirstOrDefaultAsync(o => o.OrderId == orderId);
//    }

//    public async Task SaveChangesAsync()
//    {
//        await _context.SaveChangesAsync();
//    }
//    public async Task<List<Order>> GetAllAsync()
//    {
//        return await _context.Orders
//            .AsNoTracking()
//            .Include(o => o.OrderItems)
//                .ThenInclude(oi => oi.Product)
//            .Include(o => o.Payment)
//            .OrderByDescending(o => o.OrderDate)
//            .ToListAsync();
//    }
//}    



using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Order> CreateOrderAsync(Order order, Cart cart)
    {
        if (cart.CartItems.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var item in cart.CartItems)
            {
                var product = item.Product;
                var inventory = product.Inventory;

                if (!product.IsActive)
                    throw new InvalidOperationException(
                        $"{product.ProductName} is unavailable.");

                if (inventory == null)
                    throw new InvalidOperationException(
                        $"Inventory record not found for {product.ProductName}.");

                if (item.Quantity <= 0 ||
                    item.Quantity > inventory.AvailableStock)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {product.ProductName}.");
                }

                inventory.AvailableStock -= item.Quantity;
                inventory.LastUpdated = DateTime.UtcNow;
            }

            await _context.Orders.AddAsync(order);

            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return order;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<Order>> GetByUserIdAsync(int userId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payment)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int userId, int orderId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.Inventory)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o =>
                o.OrderId == orderId &&
                o.UserId == userId);
    }

    public async Task<Order?> GetByOrderIdAsync(int orderId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<Order>> GetAllAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payment)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }
}

