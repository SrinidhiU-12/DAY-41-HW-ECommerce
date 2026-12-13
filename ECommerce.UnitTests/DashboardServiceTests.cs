
using ECommerce.Application.DTOs.Dashboard;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Services;
using Moq;
using Xunit;

namespace ECommerce.UnitTests;

public class DashboardServiceTests
{
    private readonly Mock<IDashboardRepository> _repositoryMock;
    private readonly DashboardService _dashboardService;

    public DashboardServiceTests()
    {
        _repositoryMock = new Mock<IDashboardRepository>();
        _dashboardService = new DashboardService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetDashboardAsync_ReturnsCorrectDashboardStatistics()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetTotalSalesAsync())
            .ReturnsAsync(25000m);

        _repositoryMock
            .Setup(r => r.GetTotalOrdersAsync())
            .ReturnsAsync(15);

        _repositoryMock
            .Setup(r => r.GetTotalProductsAsync())
            .ReturnsAsync(35);

        _repositoryMock
            .Setup(r => r.GetTotalCustomersAsync())
            .ReturnsAsync(10);

        var productSales = new List<ProductSalesDto>
        {
            new()
            {
                ProductId = 1,
                ProductName = "Wireless Headphones",
                TotalQuantitySold = 5,
                TotalRevenue = 12495m
            },
            new()
            {
                ProductId = 2,
                ProductName = "Smart Watch",
                TotalQuantitySold = 3,
                TotalRevenue = 8997m
            }
        };

        _repositoryMock
            .Setup(r => r.GetProductSalesAsync())
            .ReturnsAsync(productSales);

        // Act
        var result = await _dashboardService.GetDashboardAsync();

        // Assert
        Assert.Equal(25000m, result.TotalSales);
        Assert.Equal(15, result.TotalOrders);
        Assert.Equal(35, result.TotalProducts);
        Assert.Equal(10, result.TotalCustomers);

        Assert.Equal(2, result.ProductSales.Count);
        Assert.Equal("Wireless Headphones", result.ProductSales[0].ProductName);
        Assert.Equal(5, result.ProductSales[0].TotalQuantitySold);
        Assert.Equal(12495m, result.ProductSales[0].TotalRevenue);
    }

    [Fact]
    public async Task GetDashboardAsync_WhenNoData_ReturnsZeroStatistics()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetTotalSalesAsync())
            .ReturnsAsync(0m);

        _repositoryMock
            .Setup(r => r.GetTotalOrdersAsync())
            .ReturnsAsync(0);

        _repositoryMock
            .Setup(r => r.GetTotalProductsAsync())
            .ReturnsAsync(0);

        _repositoryMock
            .Setup(r => r.GetTotalCustomersAsync())
            .ReturnsAsync(0);

        _repositoryMock
            .Setup(r => r.GetProductSalesAsync())
            .ReturnsAsync(new List<ProductSalesDto>());

        // Act
        var result = await _dashboardService.GetDashboardAsync();

        // Assert
        Assert.Equal(0m, result.TotalSales);
        Assert.Equal(0, result.TotalOrders);
        Assert.Equal(0, result.TotalProducts);
        Assert.Equal(0, result.TotalCustomers);
        Assert.Empty(result.ProductSales);
    }

    [Fact]
    public async Task GetDashboardAsync_CallsAllRepositoryMethods()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetTotalSalesAsync())
            .ReturnsAsync(0m);

        _repositoryMock
            .Setup(r => r.GetTotalOrdersAsync())
            .ReturnsAsync(0);

        _repositoryMock
            .Setup(r => r.GetTotalProductsAsync())
            .ReturnsAsync(0);

        _repositoryMock
            .Setup(r => r.GetTotalCustomersAsync())
            .ReturnsAsync(0);

        _repositoryMock
            .Setup(r => r.GetProductSalesAsync())
            .ReturnsAsync(new List<ProductSalesDto>());

        // Act
        await _dashboardService.GetDashboardAsync();

        // Assert
        _repositoryMock.Verify(r => r.GetTotalSalesAsync(), Times.Once);
        _repositoryMock.Verify(r => r.GetTotalOrdersAsync(), Times.Once);
        _repositoryMock.Verify(r => r.GetTotalProductsAsync(), Times.Once);
        _repositoryMock.Verify(r => r.GetTotalCustomersAsync(), Times.Once);
        _repositoryMock.Verify(r => r.GetProductSalesAsync(), Times.Once);
    }
}
