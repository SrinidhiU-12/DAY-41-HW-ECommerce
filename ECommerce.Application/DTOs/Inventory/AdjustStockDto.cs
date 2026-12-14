
//namespace ECommerce.Application.DTOs.Inventory;

//public class AdjustStockDto
//{
//    public int Quantity { get; set; }

//    public string Action { get; set; } = string.Empty;

//    public string? Reason { get; set; }
//}


using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Inventory;

public class AdjustStockDto
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    [RegularExpression("^(Increase|Decrease)$",
        ErrorMessage = "Action must be Increase or Decrease.")]
    public string Action { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Reason { get; set; }
}
