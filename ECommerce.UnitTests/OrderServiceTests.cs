
//using ECommerce.Application.DTOs.Orders;
//using ECommerce.Application.Interfaces.Repositories;
//using ECommerce.Application.Services;
//using ECommerce.Domain.Entities;
//using Moq;

//namespace ECommerce.UnitTests;

//public class OrderServiceTests
//{
//    private readonly Mock<ICartRepository> _cartRepositoryMock;
//    private readonly Mock<IOrderRepository> _orderRepositoryMock;
//    private readonly OrderService _orderService;

//    public OrderServiceTests()
//    {
//        _cartRepositoryMock = new Mock<ICartRepository>();
//        _orderRepositoryMock = new Mock<IOrderRepository>();

//        _orderService = new OrderService(
//            _cartRepositoryMock.Object,
//            _orderRepositoryMock.Object);
//    }

//    [Fact]
//    public async Task CreateOrderAsync_ShouldCreateOrderSuccessfully()
//    {
//        // Arrange
//        var product = new Product
//        {
//            ProductId = 1,
//            ProductName = "Wireless Headphones",
//            Price = 2499,
//            StockQuantity = 50,
//            IsActive = true
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CartItems = new List<CartItem>
//            {
//                new()
//                {
//                    ProductId = 1,
//                    Quantity = 1,
//                    Product = product
//                }
//            }
//        };

//        _cartRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(cart);

//        _orderRepositoryMock
//            .Setup(r => r.CreateOrderAsync(
//                It.IsAny<Order>(), cart))
//            .ReturnsAsync((Order order, Cart _) => order);

//        var dto = new CreateOrderDto
//        {
//            DeliveryAddress = "Dindigul",
//            PaymentMethod = "Cash"
//        };

//        // Act
//        var result = await _orderService.CreateOrderAsync(1, dto);

//        // Assert
//        Assert.Equal(1, result.UserId);
//        Assert.Equal(2499, result.TotalAmount);
//        Assert.Equal("Pending", result.OrderStatus);
//        Assert.Equal("Cash", result.PaymentMethod);
//        Assert.Single(result.OrderItems);
//        Assert.Equal("Wireless Headphones", result.OrderItems[0].ProductName);

//        _orderRepositoryMock.Verify(
//            r => r.CreateOrderAsync(
//                It.IsAny<Order>(), cart),
//            Times.Once);
//    }

//    [Fact]
//    public async Task CreateOrderAsync_ShouldThrowException_WhenCartIsEmpty()
//    {
//        // Arrange
//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CartItems = new List<CartItem>()
//        };

//        _cartRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(cart);

//        // Act & Assert
//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => _orderService.CreateOrderAsync(
//                1,
//                new CreateOrderDto
//                {
//                    DeliveryAddress = "Dindigul",
//                    PaymentMethod = "Cash"
//                }));

//        _orderRepositoryMock.Verify(
//            r => r.CreateOrderAsync(
//                It.IsAny<Order>(), It.IsAny<Cart>()),
//            Times.Never);
//    }

//    [Fact]
//    public async Task CreateOrderAsync_ShouldThrowException_WhenDeliveryAddressIsEmpty()
//    {
//        // Arrange
//        var dto = new CreateOrderDto
//        {
//            DeliveryAddress = "",
//            PaymentMethod = "Cash"
//        };

//        // Act & Assert
//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => _orderService.CreateOrderAsync(1, dto));

//        _cartRepositoryMock.Verify(
//            r => r.GetByUserIdAsync(It.IsAny<int>()),
//            Times.Never);
//    }

//    [Fact]
//    public async Task GetMyOrdersAsync_ShouldReturnUserOrders()
//    {
//        // Arrange
//        var orders = new List<Order>
//        {
//            new()
//            {
//                OrderId = 1,
//                UserId = 1,
//                TotalAmount = 2499,
//                OrderStatus = "Pending",
//                OrderItems = new List<OrderItem>
//                {
//                    new()
//                    {
//                        ProductId = 1,
//                        Quantity = 1,
//                        UnitPrice = 2499,
//                        Product = new Product
//                        {
//                            ProductName = "Wireless Headphones"
//                        }
//                    }
//                },
//                Payment = new Payment
//                {
//                    PaymentMethod = "Cash",
//                    PaymentStatus = "Pending"
//                }
//            }
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(orders);

//        // Act
//        var result = await _orderService.GetMyOrdersAsync(1);

//        // Assert
//        Assert.Single(result);
//        Assert.Equal(2499, result[0].TotalAmount);
//        Assert.Equal("Wireless Headphones",
//            result[0].OrderItems[0].ProductName);
//    }

//    [Fact]
//    public async Task CancelOrderAsync_ShouldCancelPendingOrder()
//    {
//        // Arrange
//        var product = new Product
//        {
//            ProductId = 1,
//            ProductName = "Wireless Headphones",
//            StockQuantity = 49
//        };

//        var order = new Order
//        {
//            OrderId = 1,
//            UserId = 1,
//            OrderStatus = "Pending",
//            OrderItems = new List<OrderItem>
//            {
//                new()
//                {
//                    ProductId = 1,
//                    Quantity = 1,
//                    Product = product
//                }
//            }
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(1, 1))
//            .ReturnsAsync(order);

//        // Act
//        var result = await _orderService.CancelOrderAsync(1, 1);

//        // Assert
//        Assert.True(result);
//        Assert.Equal("Cancelled", order.OrderStatus);
//        Assert.Equal(50, product.StockQuantity);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(),
//            Times.Once);
//    }

//    [Fact]
//    public async Task CancelOrderAsync_ShouldNotCancel_WhenOrderIsNotFound()
//    {
//        // Arrange
//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(1, 99))
//            .ReturnsAsync((Order?)null);

//        // Act
//        var result = await _orderService.CancelOrderAsync(1, 99);

//        // Assert
//        Assert.False(result);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(),
//            Times.Never);
//    }
//    [Fact]
//    public async Task GetOrderByIdAsync_ShouldThrowException_WhenOrderBelongsToAnotherUser()
//    {
//        // Arrange
//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(2, 1))
//            .ReturnsAsync((Order?)null);

//        // Act & Assert
//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => _orderService.GetOrderByIdAsync(2, 1));

//        _orderRepositoryMock.Verify(
//            r => r.GetByIdAsync(2, 1),
//            Times.Once);
//    }
//    [Fact]
//    public async Task CancelOrderAsync_ShouldNotCancel_WhenOrderIsCompleted()
//    {
//        // Arrange
//        var order = new Order
//        {
//            OrderId = 1,
//            UserId = 1,
//            OrderStatus = "Completed"
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(1, 1))
//            .ReturnsAsync(order);

//        // Act
//        var result = await _orderService.CancelOrderAsync(1, 1);

//        // Assert
//        Assert.False(result);
//        Assert.Equal("Completed", order.OrderStatus);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(),
//            Times.Never);
//    }
//    [Fact]
//    public async Task UpdateOrderStatusAsync_ShouldConfirmPendingOrder()
//    {
//        // Arrange
//        var order = new Order
//        {
//            OrderId = 1,
//            OrderStatus = "Pending"
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByOrderIdAsync(1))
//            .ReturnsAsync(order);

//        // Act
//        var result = await _orderService.UpdateOrderStatusAsync(
//            1, "Confirmed");

//        // Assert
//        Assert.True(result);
//        Assert.Equal("Confirmed", order.OrderStatus);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(),
//            Times.Once);
//    }
//    [Theory]
//    [InlineData("Confirmed", "Processing")]
//    [InlineData("Processing", "Shipped")]
//    [InlineData("Shipped", "Delivered")]
//    public async Task UpdateOrderStatusAsync_ShouldAllowValidTransitions(
//    string currentStatus, string newStatus)
//    {
//        // Arrange
//        var order = new Order
//        {
//            OrderId = 1,
//            OrderStatus = currentStatus
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByOrderIdAsync(1))
//            .ReturnsAsync(order);

//        // Act
//        var result = await _orderService.UpdateOrderStatusAsync(
//            1, newStatus);

//        // Assert
//        Assert.True(result);
//        Assert.Equal(newStatus, order.OrderStatus);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(),
//            Times.Once);
//    }

//    [Theory]
//    [InlineData("Pending", "Shipped")]
//    [InlineData("Pending", "Delivered")]
//    [InlineData("Confirmed", "Delivered")]
//    [InlineData("Delivered", "Processing")]
//    [InlineData("Cancelled", "Confirmed")]
//    public async Task UpdateOrderStatusAsync_ShouldRejectInvalidTransitions(
//    string currentStatus, string newStatus)
//    {
//        // Arrange
//        var order = new Order
//        {
//            OrderId = 1,
//            OrderStatus = currentStatus
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByOrderIdAsync(1))
//            .ReturnsAsync(order);

//        // Act
//        var result = await _orderService.UpdateOrderStatusAsync(
//            1, newStatus);

//        // Assert
//        Assert.False(result);
//        Assert.Equal(currentStatus, order.OrderStatus);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(),
//            Times.Never);
//    }

//    [Fact]
//    public async Task UpdateOrderStatusAsync_ShouldReturnFalse_WhenOrderNotFound()
//    {
//        // Arrange
//        _orderRepositoryMock
//            .Setup(r => r.GetByOrderIdAsync(99))
//            .ReturnsAsync((Order?)null);

//        // Act
//        var result = await _orderService.UpdateOrderStatusAsync(
//            99, "Confirmed");

//        // Assert
//        Assert.False(result);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(),
//            Times.Never);
//    }

//    [Fact]
//    public async Task ProcessPaymentAsync_ShouldMarkPaymentAsPaid_WhenSuccessful()
//    {
//        var order = new Order
//        {
//            OrderId = 1,
//            UserId = 1,
//            OrderStatus = "Pending",
//            Payment = new Payment
//            {
//                PaymentStatus = "Pending"
//            }
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(1, 1))
//            .ReturnsAsync(order);

//        var result = await _orderService.ProcessPaymentAsync(1, 1, true);

//        Assert.True(result);
//        Assert.Equal("Paid", order.Payment.PaymentStatus);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(), Times.Once);
//    }

//    [Fact]
//    public async Task ProcessPaymentAsync_ShouldMarkPaymentAsFailed_WhenUnsuccessful()
//    {
//        var order = new Order
//        {
//            OrderId = 1,
//            UserId = 1,
//            OrderStatus = "Pending",
//            Payment = new Payment
//            {
//                PaymentStatus = "Pending"
//            }
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(1, 1))
//            .ReturnsAsync(order);

//        var result = await _orderService.ProcessPaymentAsync(1, 1, false);

//        Assert.True(result);
//        Assert.Equal("Failed", order.Payment.PaymentStatus);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(), Times.Once);
//    }

//    [Fact]
//    public async Task ProcessPaymentAsync_ShouldReject_WhenOrderDoesNotBelongToUser()
//    {
//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(2, 1))
//            .ReturnsAsync((Order?)null);

//        var result = await _orderService.ProcessPaymentAsync(2, 1, true);

//        Assert.False(result);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(), Times.Never);
//    }

//    [Fact]
//    public async Task ProcessPaymentAsync_ShouldReject_WhenPaymentAlreadyProcessed()
//    {
//        var order = new Order
//        {
//            OrderId = 1,
//            UserId = 1,
//            OrderStatus = "Pending",
//            Payment = new Payment
//            {
//                PaymentStatus = "Paid"
//            }
//        };

//        _orderRepositoryMock
//            .Setup(r => r.GetByIdAsync(1, 1))
//            .ReturnsAsync(order);

//        var result = await _orderService.ProcessPaymentAsync(1, 1, true);

//        Assert.False(result);

//        _orderRepositoryMock.Verify(
//            r => r.SaveChangesAsync(), Times.Never);
//    }
//}     





using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Moq;

namespace ECommerce.UnitTests;

public class OrderServiceTests
{
    private readonly Mock<ICartRepository> _cartRepositoryMock;
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _cartRepositoryMock = new Mock<ICartRepository>();
        _orderRepositoryMock = new Mock<IOrderRepository>();

        _orderService = new OrderService(
            _cartRepositoryMock.Object,
            _orderRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_ShouldCreateOrderSuccessfully()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Wireless Headphones",
            Price = 2499,
            StockQuantity = 50,
            IsActive = true,
            Inventory = new Inventory
            {
                AvailableStock = 50,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        var cart = new Cart
        {
            CartId = 1,
            UserId = 1,
            CartItems = new List<CartItem>
            {
                new()
                {
                    ProductId = 1,
                    Quantity = 1,
                    Product = product
                }
            }
        };

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _orderRepositoryMock
            .Setup(r => r.CreateOrderAsync(
                It.IsAny<Order>(), cart))
            .ReturnsAsync((Order order, Cart _) => order);

        var dto = new CreateOrderDto
        {
            DeliveryAddress = "Dindigul",
            PaymentMethod = "Cash"
        };

        // Act
        var result = await _orderService.CreateOrderAsync(1, dto);

        // Assert
        Assert.Equal(1, result.UserId);
        Assert.Equal(2499, result.TotalAmount);
        Assert.Equal("Pending", result.OrderStatus);
        Assert.Equal("Cash", result.PaymentMethod);
        Assert.Single(result.OrderItems);
        Assert.Equal("Wireless Headphones", result.OrderItems[0].ProductName);

        _orderRepositoryMock.Verify(
            r => r.CreateOrderAsync(
                It.IsAny<Order>(), cart),
            Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_ShouldThrowException_WhenCartIsEmpty()
    {
        // Arrange
        var cart = new Cart
        {
            CartId = 1,
            UserId = 1,
            CartItems = new List<CartItem>()
        };

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateOrderAsync(
                1,
                new CreateOrderDto
                {
                    DeliveryAddress = "Dindigul",
                    PaymentMethod = "Cash"
                }));

        _orderRepositoryMock.Verify(
            r => r.CreateOrderAsync(
                It.IsAny<Order>(), It.IsAny<Cart>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateOrderAsync_ShouldThrowException_WhenDeliveryAddressIsEmpty()
    {
        // Arrange
        var dto = new CreateOrderDto
        {
            DeliveryAddress = "",
            PaymentMethod = "Cash"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateOrderAsync(1, dto));

        _cartRepositoryMock.Verify(
            r => r.GetByUserIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetMyOrdersAsync_ShouldReturnUserOrders()
    {
        // Arrange
        var orders = new List<Order>
        {
            new()
            {
                OrderId = 1,
                UserId = 1,
                TotalAmount = 2499,
                OrderStatus = "Pending",
                OrderItems = new List<OrderItem>
                {
                    new()
                    {
                        ProductId = 1,
                        Quantity = 1,
                        UnitPrice = 2499,
                        Product = new Product
                        {
                            ProductName = "Wireless Headphones"
                        }
                    }
                },
                Payment = new Payment
                {
                    PaymentMethod = "Cash",
                    PaymentStatus = "Pending"
                }
            }
        };

        _orderRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(orders);

        // Act
        var result = await _orderService.GetMyOrdersAsync(1);

        // Assert
        Assert.Single(result);
        Assert.Equal(2499, result[0].TotalAmount);
        Assert.Equal("Wireless Headphones",
            result[0].OrderItems[0].ProductName);
    }

    [Fact]
    public async Task CancelOrderAsync_ShouldCancelPendingOrder()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Wireless Headphones",
            StockQuantity = 49,
            Inventory = new Inventory
            {
                AvailableStock = 49,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        var order = new Order
        {
            OrderId = 1,
            UserId = 1,
            OrderStatus = "Pending",
            OrderItems = new List<OrderItem>
            {
                new()
                {
                    ProductId = 1,
                    Quantity = 1,
                    Product = product
                }
            }
        };

        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(1, 1))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.CancelOrderAsync(1, 1);

        // Assert
        Assert.True(result);
        Assert.Equal("Cancelled", order.OrderStatus);
        Assert.Equal(50, product.Inventory.AvailableStock);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_ShouldNotCancel_WhenOrderIsNotFound()
    {
        // Arrange
        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(1, 99))
            .ReturnsAsync((Order?)null);

        // Act
        var result = await _orderService.CancelOrderAsync(1, 99);

        // Assert
        Assert.False(result);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task GetOrderByIdAsync_ShouldThrowException_WhenOrderBelongsToAnotherUser()
    {
        // Arrange
        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(2, 1))
            .ReturnsAsync((Order?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.GetOrderByIdAsync(2, 1));

        _orderRepositoryMock.Verify(
            r => r.GetByIdAsync(2, 1),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_ShouldNotCancel_WhenOrderIsCompleted()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            UserId = 1,
            OrderStatus = "Completed"
        };

        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(1, 1))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.CancelOrderAsync(1, 1);

        // Assert
        Assert.False(result);
        Assert.Equal("Completed", order.OrderStatus);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldConfirmPendingOrder()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            OrderStatus = "Pending"
        };

        _orderRepositoryMock
            .Setup(r => r.GetByOrderIdAsync(1))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.UpdateOrderStatusAsync(
            1, "Confirmed");

        // Assert
        Assert.True(result);
        Assert.Equal("Confirmed", order.OrderStatus);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Theory]
    [InlineData("Confirmed", "Processing")]
    [InlineData("Processing", "Shipped")]
    [InlineData("Shipped", "Delivered")]
    public async Task UpdateOrderStatusAsync_ShouldAllowValidTransitions(
        string currentStatus, string newStatus)
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            OrderStatus = currentStatus
        };

        _orderRepositoryMock
            .Setup(r => r.GetByOrderIdAsync(1))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.UpdateOrderStatusAsync(
            1, newStatus);

        // Assert
        Assert.True(result);
        Assert.Equal(newStatus, order.OrderStatus);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    [Theory]
    [InlineData("Pending", "Shipped")]
    [InlineData("Pending", "Delivered")]
    [InlineData("Confirmed", "Delivered")]
    [InlineData("Delivered", "Processing")]
    [InlineData("Cancelled", "Confirmed")]
    public async Task UpdateOrderStatusAsync_ShouldRejectInvalidTransitions(
        string currentStatus, string newStatus)
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            OrderStatus = currentStatus
        };

        _orderRepositoryMock
            .Setup(r => r.GetByOrderIdAsync(1))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.UpdateOrderStatusAsync(
            1, newStatus);

        // Assert
        Assert.False(result);
        Assert.Equal(currentStatus, order.OrderStatus);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldReturnFalse_WhenOrderNotFound()
    {
        // Arrange
        _orderRepositoryMock
            .Setup(r => r.GetByOrderIdAsync(99))
            .ReturnsAsync((Order?)null);

        // Act
        var result = await _orderService.UpdateOrderStatusAsync(
            99, "Confirmed");

        // Assert
        Assert.False(result);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldMarkPaymentAsPaid_WhenSuccessful()
    {
        var order = new Order
        {
            OrderId = 1,
            UserId = 1,
            OrderStatus = "Pending",
            Payment = new Payment
            {
                PaymentStatus = "Pending"
            }
        };

        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(1, 1))
            .ReturnsAsync(order);

        var result = await _orderService.ProcessPaymentAsync(1, 1, true);

        Assert.True(result);
        Assert.Equal("Paid", order.Payment.PaymentStatus);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldMarkPaymentAsFailed_WhenUnsuccessful()
    {
        var order = new Order
        {
            OrderId = 1,
            UserId = 1,
            OrderStatus = "Pending",
            Payment = new Payment
            {
                PaymentStatus = "Pending"
            }
        };

        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(1, 1))
            .ReturnsAsync(order);

        var result = await _orderService.ProcessPaymentAsync(1, 1, false);

        Assert.True(result);
        Assert.Equal("Failed", order.Payment.PaymentStatus);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldReject_WhenOrderDoesNotBelongToUser()
    {
        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(2, 1))
            .ReturnsAsync((Order?)null);

        var result = await _orderService.ProcessPaymentAsync(2, 1, true);

        Assert.False(result);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldReject_WhenPaymentAlreadyProcessed()
    {
        var order = new Order
        {
            OrderId = 1,
            UserId = 1,
            OrderStatus = "Pending",
            Payment = new Payment
            {
                PaymentStatus = "Paid"
            }
        };

        _orderRepositoryMock
            .Setup(r => r.GetByIdAsync(1, 1))
            .ReturnsAsync(order);

        var result = await _orderService.ProcessPaymentAsync(1, 1, true);

        Assert.False(result);

        _orderRepositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }
}

