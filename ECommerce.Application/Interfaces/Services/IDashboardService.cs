
using ECommerce.Application.DTOs.Dashboard;

namespace ECommerce.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}
