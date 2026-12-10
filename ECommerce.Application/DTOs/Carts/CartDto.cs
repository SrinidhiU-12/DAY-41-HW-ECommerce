
namespace ECommerce.Application.DTOs.Carts;

public class CartDto
{
    public int CartId { get; set; }

    public List<CartItemDto> Items { get; set; } = new();

    public int TotalItems => Items.Sum(item => item.Quantity);

    public decimal CartTotal => Items.Sum(item => item.Subtotal);
}
