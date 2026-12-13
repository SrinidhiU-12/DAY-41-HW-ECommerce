
using ECommerce.Application.DTOs.Dashboard;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> GetTotalSalesAsync()
    {
        return await _context.Orders
            .Where(o => o.OrderStatus != "Cancelled" &&
                        o.Payment != null &&
                        o.Payment.PaymentStatus == "Paid")
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
    }

    public async Task<int> GetTotalOrdersAsync()
    {
        return await _context.Orders
            .CountAsync(o => o.OrderStatus != "Cancelled");
    }

    public async Task<int> GetTotalProductsAsync()
    {
        return await _context.Products.CountAsync();
    }

    public async Task<int> GetTotalCustomersAsync()
    {
        return await _context.Users
            .CountAsync(u => u.Role == "Customer");
    }

    public async Task<List<ProductSalesDto>> GetProductSalesAsync()
    {
        return await _context.OrderItems
            .Where(oi =>
                oi.Order.OrderStatus != "Cancelled" &&
                oi.Order.Payment != null &&
                oi.Order.Payment.PaymentStatus == "Paid")
            .GroupBy(oi => new
            {
                oi.ProductId,
                oi.Product.ProductName
            })
            .Select(group => new ProductSalesDto
            {
                ProductId = group.Key.ProductId,
                ProductName = group.Key.ProductName,
                TotalQuantitySold = group.Sum(oi => oi.Quantity),
                TotalRevenue = group.Sum(
                    oi => oi.Quantity * oi.UnitPrice)
            })
            .OrderByDescending(item => item.TotalRevenue)
            .ToListAsync();
    }
}
