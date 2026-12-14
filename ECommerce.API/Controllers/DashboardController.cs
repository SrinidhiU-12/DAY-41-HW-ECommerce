
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    private readonly ILogger<DashboardController> _logger;

    public DashboardController(
      IDashboardService dashboardService,
      ILogger<DashboardController> logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var dashboard = await _dashboardService.GetDashboardAsync();

        _logger.LogInformation(
            "Admin {AdminUserId} accessed the dashboard",
            User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

        return Ok(dashboard);
    }
}
