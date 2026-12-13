
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<Order> CreateOrderAsync(Order order, Cart cart);

    Task<List<Order>> GetByUserIdAsync(int userId);

    Task<List<Order>> GetAllAsync();

    Task<Order?> GetByIdAsync(int userId, int orderId);

    Task<Order?> GetByOrderIdAsync(int orderId);

    Task SaveChangesAsync();
}
