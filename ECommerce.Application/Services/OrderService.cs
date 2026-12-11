
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderService(
        ICartRepository cartRepository,
        IOrderRepository orderRepository)
    {
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto> CreateOrderAsync(
        int userId, CreateOrderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.DeliveryAddress))
            throw new InvalidOperationException("Delivery address is required.");

        if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
            throw new InvalidOperationException("Payment method is required.");

        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart == null || cart.CartItems.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            OrderStatus = "Pending",
            DeliveryAddress = dto.DeliveryAddress.Trim(),
            OrderItems = cart.CartItems.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Product = item.Product,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price
            }).ToList()
        };

        order.TotalAmount = order.OrderItems.Sum(
            item => item.Quantity * item.UnitPrice);

        order.Payment = new Payment
        {
            Amount = order.TotalAmount,
            PaymentMethod = dto.PaymentMethod.Trim(),
            PaymentStatus = "Pending",
            PaymentDate = DateTime.UtcNow
        };

        var createdOrder =
            await _orderRepository.CreateOrderAsync(order, cart);

        return MapToDto(createdOrder);
    }

    public async Task<List<OrderDto>> GetMyOrdersAsync(int userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto> GetOrderByIdAsync(
        int userId, int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(userId, orderId);

        if (order == null)
            throw new InvalidOperationException("Order not found.");

        return MapToDto(order);
    }

    public async Task<bool> CancelOrderAsync(int userId, int orderId)
    {
        var order = await _orderRepository.GetByIdAsync(userId, orderId);

        if (order == null || order.OrderStatus != "Pending")
            return false;

        foreach (var item in order.OrderItems)
        {
            item.Product.StockQuantity += item.Quantity;
        }

        order.OrderStatus = "Cancelled";

        await _orderRepository.SaveChangesAsync();

        return true;
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            OrderId = order.OrderId,
            UserId = order.UserId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            DeliveryAddress = order.DeliveryAddress,
            PaymentMethod = order.Payment?.PaymentMethod ?? string.Empty,
            PaymentStatus = order.Payment?.PaymentStatus ?? string.Empty,

            OrderItems = order.OrderItems.Select(item => new OrderItemDto
            {
                OrderItemId = item.OrderItemId,
                ProductId = item.ProductId,
                ProductName = item.Product.ProductName,
                ImageUrl = item.Product.ImageUrl,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
    }
}
