
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Orders;

public class CreateOrderDto
{
    [Required]
    [StringLength(500)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = "Cash";
}
