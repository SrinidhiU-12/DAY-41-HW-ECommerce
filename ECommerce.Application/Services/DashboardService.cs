
using ECommerce.Application.DTOs.Dashboard;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;

namespace ECommerce.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var totalSales = await _dashboardRepository.GetTotalSalesAsync();
        var totalOrders = await _dashboardRepository.GetTotalOrdersAsync();
        var totalProducts = await _dashboardRepository.GetTotalProductsAsync();
        var totalCustomers = await _dashboardRepository.GetTotalCustomersAsync();
        var productSales = await _dashboardRepository.GetProductSalesAsync();

        return new DashboardDto
        {
            TotalSales = totalSales,
            TotalOrders = totalOrders,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers,
            ProductSales = productSales
        };
    }
}
