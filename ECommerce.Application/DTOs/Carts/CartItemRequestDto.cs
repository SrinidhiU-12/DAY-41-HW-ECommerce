//namespace ECommerce.Application.DTOs.Carts;

//public class CartItemRequestDto
//{
//    public int ProductId { get; set; }

//    public int Quantity { get; set; }
//} 

using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.DTOs.Carts;

public class CartItemRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}