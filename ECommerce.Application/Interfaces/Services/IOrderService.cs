
using ECommerce.Application.DTOs.Orders;

namespace ECommerce.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto);

    Task<List<OrderDto>> GetMyOrdersAsync(int userId);

    Task<List<OrderDto>> GetAllOrdersAsync();

    Task<OrderDto> GetOrderByIdAsync(int userId, int orderId);

    Task<bool> CancelOrderAsync(int userId, int orderId);

    Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus);

    Task<bool> ProcessPaymentAsync(
    int userId, int orderId, bool isSuccessful);
} 
