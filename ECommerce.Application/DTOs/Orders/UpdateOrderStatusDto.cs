//namespace ECommerce.Application.DTOs.Orders;

//public class UpdateOrderStatusDto
//{
//    public string OrderStatus { get; set; } = string.Empty;
//} 


using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Orders;

public class UpdateOrderStatusDto
{
    [Required]
    [RegularExpression(
        "^(?i:Confirmed|Processing|Shipped|Delivered)$",
        ErrorMessage = "Invalid order status.")]
    public string OrderStatus { get; set; } = string.Empty;
}