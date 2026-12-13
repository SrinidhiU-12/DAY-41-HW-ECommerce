
using ECommerce.Application.DTOs.Inventory;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Moq;
using Xunit;

namespace ECommerce.UnitTests;

public class InventoryServiceTests
{
    private readonly Mock<IInventoryRepository> _repositoryMock;
    private readonly InventoryService _inventoryService;

    public InventoryServiceTests()
    {
        _repositoryMock = new Mock<IInventoryRepository>();
        _inventoryService = new InventoryService(_repositoryMock.Object);
    }

    private static Inventory CreateInventory(
        int productId = 1,
        int availableStock = 20,
        int reorderLevel = 5)
    {
        return new Inventory
        {
            InventoryId = productId,
            ProductId = productId,
            AvailableStock = availableStock,
            ReorderLevel = reorderLevel,
            LastUpdated = DateTime.UtcNow,
            Product = new Product
            {
                ProductId = productId,
                ProductName = "Test Product",
                Price = 100,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            }
        };
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllInventory()
    {
        var inventories = new List<Inventory>
        {
            CreateInventory(1, 20),
            CreateInventory(2, 30)
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(inventories);

        var result = await _inventoryService.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal(20, result[0].AvailableStock);
        Assert.Equal("Test Product", result[0].ProductName);
    }

    [Fact]
    public async Task GetLowStockAsync_ReturnsOnlyLowStockProducts()
    {
        var inventories = new List<Inventory>
        {
            CreateInventory(1, 3, 5),
            CreateInventory(2, 20, 5),
            CreateInventory(3, 0, 5)
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(inventories);

        var result = await _inventoryService.GetLowStockAsync();

        Assert.Single(result);
        Assert.Equal(3, result[0].AvailableStock);
    }

    [Fact]
    public async Task GetOutOfStockAsync_ReturnsOnlyOutOfStockProducts()
    {
        var inventories = new List<Inventory>
        {
            CreateInventory(1, 0),
            CreateInventory(2, 20),
            CreateInventory(3, 0)
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(inventories);

        var result = await _inventoryService.GetOutOfStockAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.Equal(0, item.AvailableStock));
    }

    [Fact]
    public async Task AdjustStockAsync_Increase_AddsStock()
    {
        var inventory = CreateInventory(1, 20);

        _repositoryMock
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(inventory);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var dto = new AdjustStockDto
        {
            Quantity = 10,
            Action = "Increase",
            Reason = "New stock received"
        };

        var result = await _inventoryService.AdjustStockAsync(1, dto);

        Assert.Equal(30, result.AvailableStock);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_Decrease_SubtractsStock()
    {
        var inventory = CreateInventory(1, 20);

        _repositoryMock
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(inventory);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var dto = new AdjustStockDto
        {
            Quantity = 5,
            Action = "Decrease"
        };

        var result = await _inventoryService.AdjustStockAsync(1, dto);

        Assert.Equal(15, result.AvailableStock);
    }

    [Fact]
    public async Task AdjustStockAsync_WhenDecreaseExceedsAvailableStock_ThrowsException()
    {
        var inventory = CreateInventory(1, 5);

        _repositoryMock
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(inventory);

        var dto = new AdjustStockDto
        {
            Quantity = 10,
            Action = "Decrease"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _inventoryService.AdjustStockAsync(1, dto));

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_WhenQuantityIsZero_ThrowsException()
    {
        var dto = new AdjustStockDto
        {
            Quantity = 0,
            Action = "Increase"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _inventoryService.AdjustStockAsync(1, dto));
    }

    [Fact]
    public async Task AdjustStockAsync_WhenActionIsInvalid_ThrowsException()
    {
        var inventory = CreateInventory(1, 20);

        _repositoryMock
            .Setup(r => r.GetByProductIdAsync(1))
            .ReturnsAsync(inventory);

        var dto = new AdjustStockDto
        {
            Quantity = 5,
            Action = "Invalid"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _inventoryService.AdjustStockAsync(1, dto));
    }

    [Fact]
    public async Task AdjustStockAsync_WhenInventoryDoesNotExist_ThrowsException()
    {
        _repositoryMock
            .Setup(r => r.GetByProductIdAsync(99))
            .ReturnsAsync((Inventory?)null);

        var dto = new AdjustStockDto
        {
            Quantity = 5,
            Action = "Increase"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _inventoryService.AdjustStockAsync(99, dto));
    }
}
