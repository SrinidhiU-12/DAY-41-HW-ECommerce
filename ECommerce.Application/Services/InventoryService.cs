
using ECommerce.Application.DTOs.Inventory;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<List<InventoryDto>> GetAllAsync()
    {
        var inventories = await _inventoryRepository.GetAllAsync();

        return inventories.Select(MapToDto).ToList();
    }

    public async Task<List<InventoryDto>> GetLowStockAsync()
    {
        var inventories = await _inventoryRepository.GetAllAsync();

        return inventories
            .Where(i => i.AvailableStock > 0 &&
                        i.AvailableStock <= i.ReorderLevel)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<List<InventoryDto>> GetOutOfStockAsync()
    {
        var inventories = await _inventoryRepository.GetAllAsync();

        return inventories
            .Where(i => i.AvailableStock == 0)
            .Select(MapToDto)
            .ToList();
    }

    public async Task<InventoryDto> AdjustStockAsync(
        int productId,
        AdjustStockDto dto)
    {
        if (dto.Quantity <= 0)
            throw new InvalidOperationException(
                "Adjustment quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(dto.Action))
            throw new InvalidOperationException(
                "Adjustment action is required.");

        var inventory = await _inventoryRepository
            .GetByProductIdAsync(productId);

        if (inventory == null)
            throw new InvalidOperationException(
                "Inventory record not found.");

        switch (dto.Action.Trim().ToLowerInvariant())
        {
            case "increase":
                inventory.AvailableStock += dto.Quantity;
                break;

            case "decrease":
                if (dto.Quantity > inventory.AvailableStock)
                    throw new InvalidOperationException(
                        "Insufficient stock available for this adjustment.");

                inventory.AvailableStock -= dto.Quantity;
                break;

            default:
                throw new InvalidOperationException(
                    "Invalid adjustment action. Use Increase or Decrease.");
        }

        inventory.LastUpdated = DateTime.UtcNow;

        await _inventoryRepository.SaveChangesAsync();

        return MapToDto(inventory);
    }

    private static InventoryDto MapToDto(Inventory inventory)
    {
        return new InventoryDto
        {
            InventoryId = inventory.InventoryId,
            ProductId = inventory.ProductId,
            ProductName = inventory.Product?.ProductName ?? string.Empty,
            CategoryName = inventory.Product?.Category?.CategoryName
                           ?? string.Empty,
            Price = inventory.Product?.Price ?? 0,
            AvailableStock = inventory.AvailableStock,
            ReorderLevel = inventory.ReorderLevel,
            LastUpdated = inventory.LastUpdated
        };
    }
}
