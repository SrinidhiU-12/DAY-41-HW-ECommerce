
using ECommerce.Application.DTOs.Dashboard;

namespace ECommerce.Application.Interfaces.Repositories;

public interface IDashboardRepository
{
    Task<decimal> GetTotalSalesAsync();

    Task<int> GetTotalOrdersAsync();

    Task<int> GetTotalProductsAsync();

    Task<int> GetTotalCustomersAsync();

    Task<List<ProductSalesDto>> GetProductSalesAsync();
}
