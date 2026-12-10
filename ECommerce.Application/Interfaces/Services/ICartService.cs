
using ECommerce.Application.DTOs.Carts;

namespace ECommerce.Application.Interfaces.Services;

public interface ICartService
{
	Task<CartDto> GetMyCartAsync(int userId);

	Task<CartDto> AddItemAsync(int userId, int productId, int quantity);

	Task<CartDto> UpdateItemAsync(int userId, int productId, int quantity);

	Task<bool> RemoveItemAsync(int userId, int productId);
}
