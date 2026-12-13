
using ECommerce.Application.DTOs.Inventory;

namespace ECommerce.Application.Interfaces.Services;

public interface IInventoryService
{
    Task<List<InventoryDto>> GetAllAsync();

    Task<List<InventoryDto>> GetLowStockAsync();

    Task<List<InventoryDto>> GetOutOfStockAsync();

    Task<InventoryDto> AdjustStockAsync(
        int productId,
        AdjustStockDto dto);
}
