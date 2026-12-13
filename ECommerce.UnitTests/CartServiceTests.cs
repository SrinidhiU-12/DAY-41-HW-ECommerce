
////using ECommerce.Application.Interfaces.Repositories;
////using ECommerce.Application.Services;
////using ECommerce.Domain.Entities;
////using Moq;

////namespace ECommerce.UnitTests;

////public class CartServiceTests
////{
////	private readonly Mock<ICartRepository> _cartRepositoryMock;
////	private readonly Mock<IProductRepository> _productRepositoryMock;
////	private readonly CartService _cartService;

////	public CartServiceTests()
////	{
////		_cartRepositoryMock = new Mock<ICartRepository>();
////		_productRepositoryMock = new Mock<IProductRepository>();

////		_cartService = new CartService(
////			_cartRepositoryMock.Object,
////			_productRepositoryMock.Object);
////	}

////	[Fact]
////	public async Task GetMyCartAsync_ShouldReturnCartItems()
////	{
////		// Arrange
////		var cart = new Cart
////		{
////			CartId = 1,
////			UserId = 1,
////			CartItems = new List<CartItem>
////			{
////				new()
////				{
////					CartItemId = 1,
////					ProductId = 10,
////					Quantity = 2,
////					Product = new Product
////					{
////						ProductId = 10,
////						ProductName = "Wireless Headphones",
////						Description = "Good sound quality",
////						Price = 2499,
////						StockQuantity = 50
////					}
////				}
////			}
////		};

////		_cartRepositoryMock
////			.Setup(r => r.GetByUserIdAsync(1))
////			.ReturnsAsync(cart);

////		// Act
////		var result = await _cartService.GetMyCartAsync(1);

////		// Assert
////		Assert.Equal(1, result.CartId);
////		Assert.Single(result.Items);
////		Assert.Equal("Wireless Headphones", result.Items[0].ProductName);
////		Assert.Equal(2, result.Items[0].Quantity);
////		Assert.Equal(4998, result.CartTotal);
////		Assert.Equal(2, result.TotalItems);
////	}

////	[Fact]
////	public async Task AddItemAsync_ShouldAddValidProduct()
////	{
////		// Arrange
////		var product = new Product
////		{
////			ProductId = 10,
////			ProductName = "Wireless Headphones",
////			Description = "Good sound quality",
////			Price = 2499,
////			StockQuantity = 50,
////			IsActive = true
////		};

////		var cart = new Cart
////		{
////			CartId = 1,
////			UserId = 1,
////			CartItems = new List<CartItem>()
////		};

////		_productRepositoryMock
////			.Setup(r => r.GetByIdAsync(10))
////			.ReturnsAsync(product);

////		_cartRepositoryMock
////			.Setup(r => r.GetByUserIdAsync(1))
////			.ReturnsAsync(cart);

////		_cartRepositoryMock
////			.Setup(r => r.GetItemAsync(1, 10))
////			.ReturnsAsync((CartItem?)null);

////		_cartRepositoryMock
////			.Setup(r => r.AddItemAsync(It.IsAny<CartItem>()))
////			.Callback<CartItem>(item =>
////			{
////				item.Product = product;
////				cart.CartItems.Add(item);
////			})
////			.ReturnsAsync((CartItem item) => item);

////		// Act
////		var result = await _cartService.AddItemAsync(1, 10, 2);

////		// Assert
////		Assert.Single(result.Items);
////		Assert.Equal(2, result.Items[0].Quantity);
////		Assert.Equal(4998, result.CartTotal);

////		_cartRepositoryMock.Verify(
////			r => r.AddItemAsync(It.Is<CartItem>(
////				item => item.ProductId == 10 && item.Quantity == 2)),
////			Times.Once);
////	}

////	[Theory]
////	[InlineData(0)]
////	[InlineData(-1)]
////	public async Task AddItemAsync_ShouldThrowException_WhenQuantityIsInvalid(int quantity)
////	{
////		// Act & Assert
////		await Assert.ThrowsAsync<InvalidOperationException>(
////			() => _cartService.AddItemAsync(1, 10, quantity));

////		_productRepositoryMock.Verify(
////			r => r.GetByIdAsync(It.IsAny<int>()),
////			Times.Never);
////	}

////	[Fact]
////	public async Task AddItemAsync_ShouldThrowException_WhenProductDoesNotExist()
////	{
////		// Arrange
////		_productRepositoryMock
////			.Setup(r => r.GetByIdAsync(10))
////			.ReturnsAsync((Product?)null);

////		// Act & Assert
////		await Assert.ThrowsAsync<InvalidOperationException>(
////			() => _cartService.AddItemAsync(1, 10, 1));

////		_cartRepositoryMock.Verify(
////			r => r.AddItemAsync(It.IsAny<CartItem>()),
////			Times.Never);
////	}

////	[Fact]
////	public async Task AddItemAsync_ShouldThrowException_WhenProductIsInactive()
////	{
////		// Arrange
////		var product = new Product
////		{
////			ProductId = 10,
////			ProductName = "Inactive Product",
////			IsActive = false,
////			StockQuantity = 50
////		};

////		_productRepositoryMock
////			.Setup(r => r.GetByIdAsync(10))
////			.ReturnsAsync(product);

////		// Act & Assert
////		await Assert.ThrowsAsync<InvalidOperationException>(
////			() => _cartService.AddItemAsync(1, 10, 1));

////		_cartRepositoryMock.Verify(
////			r => r.AddItemAsync(It.IsAny<CartItem>()),
////			Times.Never);
////	}

////	[Fact]
////	public async Task AddItemAsync_ShouldThrowException_WhenQuantityExceedsStock()
////	{
////		// Arrange
////		var product = new Product
////		{
////			ProductId = 10,
////			ProductName = "Wireless Headphones",
////			IsActive = true,
////			StockQuantity = 50
////		};

////		var cart = new Cart
////		{
////			CartId = 1,
////			UserId = 1,
////			CartItems = new List<CartItem>()
////		};

////		_productRepositoryMock
////			.Setup(r => r.GetByIdAsync(10))
////			.ReturnsAsync(product);

////		_cartRepositoryMock
////			.Setup(r => r.GetByUserIdAsync(1))
////			.ReturnsAsync(cart);

////		_cartRepositoryMock
////			.Setup(r => r.GetItemAsync(1, 10))
////			.ReturnsAsync((CartItem?)null);

////		// Act & Assert
////		await Assert.ThrowsAsync<InvalidOperationException>(
////			() => _cartService.AddItemAsync(1, 10, 51));

////		_cartRepositoryMock.Verify(
////			r => r.AddItemAsync(It.IsAny<CartItem>()),
////			Times.Never);
////	}

////	[Fact]
////	public async Task UpdateItemAsync_ShouldUpdateQuantity()
////	{
////		// Arrange
////		var product = new Product
////		{
////			ProductId = 10,
////			ProductName = "Wireless Headphones",
////			Price = 2499,
////			StockQuantity = 50
////		};

////		var cart = new Cart
////		{
////			CartId = 1,
////			UserId = 1,
////			CartItems = new List<CartItem>
////			{
////				new()
////				{
////					CartItemId = 1,
////					ProductId = 10,
////					Quantity = 2,
////					Product = product
////				}
////			}
////		};

////		_cartRepositoryMock
////			.Setup(r => r.GetByUserIdAsync(1))
////			.ReturnsAsync(cart);

////		// Act
////		var result = await _cartService.UpdateItemAsync(1, 10, 3);

////		// Assert
////		Assert.Equal(3, result.Items[0].Quantity);
////		Assert.Equal(7497, result.CartTotal);

////		_cartRepositoryMock.Verify(
////			r => r.UpdateItemAsync(It.Is<CartItem>(
////				item => item.Quantity == 3)),
////			Times.Once);
////	}

////	[Fact]
////	public async Task RemoveItemAsync_ShouldReturnTrue_WhenItemIsRemoved()
////	{
////		// Arrange
////		var cart = new Cart
////		{
////			CartId = 1,
////			UserId = 1
////		};

////		_cartRepositoryMock
////			.Setup(r => r.GetByUserIdAsync(1))
////			.ReturnsAsync(cart);

////		_cartRepositoryMock
////			.Setup(r => r.RemoveItemAsync(1, 10))
////			.ReturnsAsync(true);

////		// Act
////		var result = await _cartService.RemoveItemAsync(1, 10);

////		// Assert
////		Assert.True(result);

////		_cartRepositoryMock.Verify(
////			r => r.RemoveItemAsync(1, 10),
////			Times.Once);
////	}
////}    



//using ECommerce.Application.Interfaces.Repositories;
//using ECommerce.Application.Services;
//using ECommerce.Domain.Entities;
//using Moq;

//namespace ECommerce.UnitTests;

//public class CartServiceTests
//{
//    private readonly Mock<ICartRepository> _cartRepositoryMock;
//    private readonly Mock<IProductRepository> _productRepositoryMock;
//    private readonly CartService _cartService;

//    public CartServiceTests()
//    {
//        _cartRepositoryMock = new Mock<ICartRepository>();
//        _productRepositoryMock = new Mock<IProductRepository>();

//        _cartService = new CartService(
//            _cartRepositoryMock.Object,
//            _productRepositoryMock.Object);
//    }

//    [Fact]
//    public async Task GetMyCartAsync_ShouldReturnCartItems()
//    {
//        // Arrange
//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CartItems = new List<CartItem>
//            {
//                new()
//                {
//                    CartItemId = 1,
//                    ProductId = 10,
//                    Quantity = 2,
//                    Product = new Product
//                    {
//                        ProductId = 10,
//                        ProductName = "Wireless Headphones",
//                        Description = "Good sound quality",
//                        Price = 2499,
//                        StockQuantity = 50,
//                        Inventory = new Inventory
//                        {
//                            AvailableStock = 50,
//                            ReorderLevel = 5,
//                            LastUpdated = DateTime.UtcNow
//                        }
//                    }
//                }
//            }
//        };

//        _cartRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(cart);

//        // Act
//        var result = await _cartService.GetMyCartAsync(1);

//        // Assert
//        Assert.Equal(1, result.CartId);
//        Assert.Single(result.Items);
//        Assert.Equal("Wireless Headphones", result.Items[0].ProductName);
//        Assert.Equal(2, result.Items[0].Quantity);
//        Assert.Equal(4998, result.CartTotal);
//        Assert.Equal(2, result.TotalItems);
//    }

//    [Fact]
//    public async Task AddItemAsync_ShouldAddValidProduct()
//    {
//        // Arrange
//        var product = new Product
//        {
//            ProductId = 10,
//            ProductName = "Wireless Headphones",
//            Description = "Good sound quality",
//            Price = 2499,
//            StockQuantity = 50,
//            IsActive = true,
//            Inventory = new Inventory
//            {
//                AvailableStock = 50,
//                ReorderLevel = 5,
//                LastUpdated = DateTime.UtcNow
//            }
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CartItems = new List<CartItem>()
//        };

//        _productRepositoryMock
//            .Setup(r => r.GetByIdAsync(10))
//            .ReturnsAsync(product);

//        _cartRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(cart);

//        _cartRepositoryMock
//            .Setup(r => r.GetItemAsync(1, 10))
//            .ReturnsAsync((CartItem?)null);

//        _cartRepositoryMock
//            .Setup(r => r.AddItemAsync(It.IsAny<CartItem>()))
//            .Callback<CartItem>(item =>
//            {
//                item.Product = product;
//                cart.CartItems.Add(item);
//            })
//            .ReturnsAsync((CartItem item) => item);

//        // Act
//        var result = await _cartService.AddItemAsync(1, 10, 2);

//        // Assert
//        Assert.Single(result.Items);
//        Assert.Equal(2, result.Items[0].Quantity);
//        Assert.Equal(4998, result.CartTotal);

//        _cartRepositoryMock.Verify(
//            r => r.AddItemAsync(It.Is<CartItem>(
//                item => item.ProductId == 10 && item.Quantity == 2)),
//            Times.Once);
//    }

//    [Theory]
//    [InlineData(0)]
//    [InlineData(-1)]
//    public async Task AddItemAsync_ShouldThrowException_WhenQuantityIsInvalid(int quantity)
//    {
//        // Act & Assert
//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => _cartService.AddItemAsync(1, 10, quantity));

//        _productRepositoryMock.Verify(
//            r => r.GetByIdAsync(It.IsAny<int>()),
//            Times.Never);
//    }

//    [Fact]
//    public async Task AddItemAsync_ShouldThrowException_WhenProductDoesNotExist()
//    {
//        // Arrange
//        _productRepositoryMock
//            .Setup(r => r.GetByIdAsync(10))
//            .ReturnsAsync((Product?)null);

//        // Act & Assert
//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => _cartService.AddItemAsync(1, 10, 1));

//        _cartRepositoryMock.Verify(
//            r => r.AddItemAsync(It.IsAny<CartItem>()),
//            Times.Never);
//    }

//    [Fact]
//    public async Task AddItemAsync_ShouldThrowException_WhenProductIsInactive()
//    {
//        // Arrange
//        var product = new Product
//        {
//            ProductId = 10,
//            ProductName = "Inactive Product",
//            IsActive = false,
//            StockQuantity = 50,
//            Inventory = new Inventory
//            {
//                AvailableStock = 50,
//                ReorderLevel = 5,
//                LastUpdated = DateTime.UtcNow
//            }
//        };

//        _productRepositoryMock
//            .Setup(r => r.GetByIdAsync(10))
//            .ReturnsAsync(product);

//        // Act & Assert
//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => _cartService.AddItemAsync(1, 10, 1));

//        _cartRepositoryMock.Verify(
//            r => r.AddItemAsync(It.IsAny<CartItem>()),
//            Times.Never);
//    }

//    [Fact]
//    public async Task AddItemAsync_ShouldThrowException_WhenQuantityExceedsStock()
//    {
//        // Arrange
//        var product = new Product
//        {
//            ProductId = 10,
//            ProductName = "Wireless Headphones",
//            IsActive = true,
//            StockQuantity = 50,
//            Inventory = new Inventory
//            {
//                AvailableStock = 50,
//                ReorderLevel = 5,
//                LastUpdated = DateTime.UtcNow
//            }
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CartItems = new List<CartItem>()
//        };

//        _productRepositoryMock
//            .Setup(r => r.GetByIdAsync(10))
//            .ReturnsAsync(product);

//        _cartRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(cart);

//        _cartRepositoryMock
//            .Setup(r => r.GetItemAsync(1, 10))
//            .ReturnsAsync((CartItem?)null);

//        // Act & Assert
//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => _cartService.AddItemAsync(1, 10, 51));

//        _cartRepositoryMock.Verify(
//            r => r.AddItemAsync(It.IsAny<CartItem>()),
//            Times.Never);
//    }

//    [Fact]
//    public async Task UpdateItemAsync_ShouldUpdateQuantity()
//    {
//        // Arrange
//        var product = new Product
//        {
//            ProductId = 10,
//            ProductName = "Wireless Headphones",
//            Price = 2499,
//            StockQuantity = 50,
//            Inventory = new Inventory
//            {
//                AvailableStock = 50,
//                ReorderLevel = 5,
//                LastUpdated = DateTime.UtcNow
//            }
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CartItems = new List<CartItem>
//            {
//                new()
//                {
//                    CartItemId = 1,
//                    ProductId = 10,
//                    Quantity = 2,
//                    Product = product
//                }
//            }
//        };

//        _cartRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(cart);

//        // Act
//        var result = await _cartService.UpdateItemAsync(1, 10, 3);

//        // Assert
//        Assert.Equal(3, result.Items[0].Quantity);
//        Assert.Equal(7497, result.CartTotal);

//        _cartRepositoryMock.Verify(
//            r => r.UpdateItemAsync(It.Is<CartItem>(
//                item => item.Quantity == 3)),
//            Times.Once);
//    }

//    [Fact]
//    public async Task RemoveItemAsync_ShouldReturnTrue_WhenItemIsRemoved()
//    {
//        // Arrange
//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1
//        };

//        _cartRepositoryMock
//            .Setup(r => r.GetByUserIdAsync(1))
//            .ReturnsAsync(cart);

//        _cartRepositoryMock
//            .Setup(r => r.RemoveItemAsync(1, 10))
//            .ReturnsAsync(true);

//        // Act
//        var result = await _cartService.RemoveItemAsync(1, 10);

//        // Assert
//        Assert.True(result);

//        _cartRepositoryMock.Verify(
//            r => r.RemoveItemAsync(1, 10),
//            Times.Once);
//    }
//}    


using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Moq;

namespace ECommerce.UnitTests;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _cartRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _cartRepositoryMock = new Mock<ICartRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();

        _cartService = new CartService(
            _cartRepositoryMock.Object,
            _productRepositoryMock.Object);
    }

    [Fact]
    public async Task GetMyCartAsync_ShouldReturnCartItems()
    {
        // Arrange
        var cart = new Cart
        {
            CartId = 1,
            UserId = 1,
            CartItems = new List<CartItem>
            {
                new()
                {
                    CartItemId = 1,
                    ProductId = 10,
                    Quantity = 2,
                    Product = new Product
                    {
                        ProductId = 10,
                        ProductName = "Wireless Headphones",
                        Description = "Good sound quality",
                        Price = 2499,
                        StockQuantity = 50,
                        Inventory = new Inventory
                        {
                            AvailableStock = 50,
                            ReorderLevel = 5,
                            LastUpdated = DateTime.UtcNow
                        }
                    }
                }
            }
        };

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        // Act
        var result = await _cartService.GetMyCartAsync(1);

        // Assert
        Assert.Equal(1, result.CartId);
        Assert.Single(result.Items);
        Assert.Equal("Wireless Headphones", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(50, result.Items[0].StockQuantity);
        Assert.Equal(4998, result.CartTotal);
        Assert.Equal(2, result.TotalItems);
    }

    [Fact]
    public async Task AddItemAsync_ShouldAddValidProduct()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 10,
            ProductName = "Wireless Headphones",
            Description = "Good sound quality",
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
            CartItems = new List<CartItem>()
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetItemAsync(1, 10))
            .ReturnsAsync((CartItem?)null);

        _cartRepositoryMock
            .Setup(r => r.AddItemAsync(It.IsAny<CartItem>()))
            .Callback<CartItem>(item =>
            {
                item.Product = product;
                cart.CartItems.Add(item);
            })
            .ReturnsAsync((CartItem item) => item);

        // Act
        var result = await _cartService.AddItemAsync(1, 10, 2);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(4998, result.CartTotal);

        _cartRepositoryMock.Verify(
            r => r.AddItemAsync(It.Is<CartItem>(
                item => item.ProductId == 10 && item.Quantity == 2)),
            Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task AddItemAsync_ShouldThrowException_WhenQuantityIsInvalid(
        int quantity)
    {
        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(1, 10, quantity));

        _productRepositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenProductDoesNotExist()
    {
        // Arrange
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync((Product?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(1, 10, 1));

        _cartRepositoryMock.Verify(
            r => r.AddItemAsync(It.IsAny<CartItem>()),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenProductIsInactive()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 10,
            ProductName = "Inactive Product",
            IsActive = false,
            StockQuantity = 50,
            Inventory = new Inventory
            {
                AvailableStock = 50,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync(product);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(1, 10, 1));

        _cartRepositoryMock.Verify(
            r => r.AddItemAsync(It.IsAny<CartItem>()),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenQuantityExceedsStock()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 10,
            ProductName = "Wireless Headphones",
            IsActive = true,
            StockQuantity = 50,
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
            CartItems = new List<CartItem>()
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync(product);

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.GetItemAsync(1, 10))
            .ReturnsAsync((CartItem?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _cartService.AddItemAsync(1, 10, 51));

        _cartRepositoryMock.Verify(
            r => r.AddItemAsync(It.IsAny<CartItem>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldUpdateQuantity()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 10,
            ProductName = "Wireless Headphones",
            Price = 2499,
            StockQuantity = 50,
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
                    CartItemId = 1,
                    ProductId = 10,
                    Quantity = 2,
                    Product = product
                }
            }
        };

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        // Act
        var result = await _cartService.UpdateItemAsync(1, 10, 3);

        // Assert
        Assert.Equal(3, result.Items[0].Quantity);
        Assert.Equal(7497, result.CartTotal);

        _cartRepositoryMock.Verify(
            r => r.UpdateItemAsync(It.Is<CartItem>(
                item => item.Quantity == 3)),
            Times.Once);
    }

    [Fact]
    public async Task RemoveItemAsync_ShouldReturnTrue_WhenItemIsRemoved()
    {
        // Arrange
        var cart = new Cart
        {
            CartId = 1,
            UserId = 1
        };

        _cartRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _cartRepositoryMock
            .Setup(r => r.RemoveItemAsync(1, 10))
            .ReturnsAsync(true);

        // Act
        var result = await _cartService.RemoveItemAsync(1, 10);

        // Assert
        Assert.True(result);

        _cartRepositoryMock.Verify(
            r => r.RemoveItemAsync(1, 10),
            Times.Once);
    }
}



