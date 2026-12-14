
using System.Security.Claims;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
      IOrderService orderService,
      ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(userId, out var id))
            return id;

        return null;
    }

    // POST: api/orders
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var order = await _orderService.CreateOrderAsync(
                userId.Value, request);

            _logger.LogInformation(
    "Order {OrderId} created successfully for User {UserId}",
    order.OrderId,
    userId.Value);

            return CreatedAtAction(
                nameof(GetOrderById),
                new { orderId = order.OrderId },
                order);
        }
        catch (InvalidOperationException ex)
        {

            _logger.LogWarning(
    ex,
    "Order creation failed for User {UserId}",
    userId.Value);

            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/orders
    [HttpGet]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var orders = await _orderService.GetMyOrdersAsync(userId.Value);

        return Ok(orders);
    }

    // GET: api/orders/all
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();

        return Ok(orders);
    }

    // GET: api/orders/{orderId}
    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetOrderById(int orderId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        try
        {
            var order = await _orderService.GetOrderByIdAsync(
                userId.Value, orderId);

            return Ok(order);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // DELETE: api/orders/{orderId}
    [HttpDelete("{orderId:int}")]
    public async Task<IActionResult> CancelOrder(int orderId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var cancelled = await _orderService.CancelOrderAsync(
            userId.Value, orderId);

        if (!cancelled)
            return Conflict(new
            {
                message = "Order cannot be cancelled or was not found."
            });

        _logger.LogInformation(
    "Order {OrderId} cancelled successfully by User {UserId}",
    orderId,
    userId.Value);


        return Ok(new { message = "Order cancelled successfully." });
    }

    // POST: api/orders/{orderId}/payment
    [HttpPost("{orderId:int}/payment")]
    public async Task<IActionResult> ProcessPayment(
        int orderId, [FromBody] ProcessPaymentDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var processed = await _orderService.ProcessPaymentAsync(
            userId.Value, orderId, request.IsSuccessful);

        if (!processed)
        {
            return BadRequest(new
            {
                message = "Payment cannot be processed or order was not found."
            });
        }

        _logger.LogInformation(
    "Payment processing result for Order {OrderId}, User {UserId}: {PaymentStatus}",
    orderId,
    userId.Value,
    request.IsSuccessful ? "Paid" : "Failed");

        return Ok(new
        {
            message = request.IsSuccessful
                ? "Payment completed successfully."
                : "Payment failed.",
            paymentStatus = request.IsSuccessful ? "Paid" : "Failed"
        });
    }

    // PUT: api/orders/{orderId}/status
    [HttpPut("{orderId:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(
        int orderId, [FromBody] UpdateOrderStatusDto request)
    {
        var updated = await _orderService.UpdateOrderStatusAsync(
            orderId, request.OrderStatus);

        if (!updated)
        {
            return BadRequest(new
            {
                message = "Order not found or invalid status transition."
            });
        }

        _logger.LogInformation(
    "Order {OrderId} status updated to {OrderStatus} by Admin {AdminUserId}",
    orderId,
    request.OrderStatus,
    User.FindFirstValue(ClaimTypes.NameIdentifier));


        return Ok(new
        {
            message = "Order status updated successfully."
        });
    }
}
