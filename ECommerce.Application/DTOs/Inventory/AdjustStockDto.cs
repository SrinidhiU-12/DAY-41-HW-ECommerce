
namespace ECommerce.Application.DTOs.Inventory;

public class AdjustStockDto
{
    public int Quantity { get; set; }

    public string Action { get; set; } = string.Empty;

    public string? Reason { get; set; }
}
