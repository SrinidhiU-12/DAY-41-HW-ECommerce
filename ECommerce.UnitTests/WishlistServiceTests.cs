
using ECommerce.Application.DTOs.Wishlists;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Moq;

namespace ECommerce.UnitTests;

public class WishlistServiceTests
{
    private readonly Mock<IWishlistRepository> _wishlistRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly WishlistService _wishlistService;

    public WishlistServiceTests()
    {
        _wishlistRepositoryMock = new Mock<IWishlistRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();

        _wishlistService = new WishlistService(
            _wishlistRepositoryMock.Object,
            _productRepositoryMock.Object);
    }

    [Fact]
    public async Task GetMyWishlistAsync_ShouldReturnWishlistItems()
    {
        // Arrange
        var userId = 1;

        var wishlist = new List<Wishlist>
        {
            new()
            {
                WishlistId = 1,
                UserId = userId,
                ProductId = 10,
                AddedAt = DateTime.UtcNow,
                Product = new Product
                {
                    ProductId = 10,
                    ProductName = "Wireless Headphones",
                    Description = "Good sound quality",
                    Price = 2499,
                    CategoryId = 1,
                    Category = new Category
                    {
                        CategoryId = 1,
                        CategoryName = "Electronics"
                    }
                }
            }
        };

        _wishlistRepositoryMock
            .Setup(r => r.GetByUserIdAsync(userId))
            .ReturnsAsync(wishlist);

        // Act
        var result = await _wishlistService.GetMyWishlistAsync(userId);

        // Assert
        Assert.Single(result);
        Assert.Equal("Wireless Headphones", result[0].ProductName);
        Assert.Equal(2499, result[0].Price);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task AddAsync_ShouldAddValidProductToWishlist()
    {
        // Arrange
        var userId = 1;
        var productId = 10;

        var product = new Product
        {
            ProductId = productId,
            ProductName = "Wireless Headphones",
            Description = "Good sound quality",
            Price = 2499,
            CategoryId = 1,
            IsActive = true,
            Category = new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            }
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(productId))
            .ReturnsAsync(product);

        _wishlistRepositoryMock
            .Setup(r => r.ExistsAsync(userId, productId))
            .ReturnsAsync(false);

        _wishlistRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Wishlist>()))
            .ReturnsAsync((Wishlist w) =>
            {
                w.WishlistId = 1;
                return w;
            });

        // Act
        var result = await _wishlistService.AddAsync(userId, productId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(productId, result.ProductId);
        Assert.Equal("Wireless Headphones", result.ProductName);

        _wishlistRepositoryMock.Verify(
            r => r.AddAsync(It.Is<Wishlist>(
                w => w.UserId == userId && w.ProductId == productId)),
            Times.Once);
    }

    [Fact]
    public async Task AddAsync_ShouldReturnNull_WhenProductDoesNotExist()
    {
        // Arrange
        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync((Product?)null);

        // Act
        var result = await _wishlistService.AddAsync(1, 10);

        // Assert
        Assert.Null(result);

        _wishlistRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Wishlist>()),
            Times.Never);
    }

    [Fact]
    public async Task AddAsync_ShouldReturnNull_WhenProductIsInactive()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 10,
            ProductName = "Inactive Product",
            IsActive = false
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync(product);

        // Act
        var result = await _wishlistService.AddAsync(1, 10);

        // Assert
        Assert.Null(result);

        _wishlistRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Wishlist>()),
            Times.Never);
    }

    [Fact]
    public async Task AddAsync_ShouldThrowException_WhenProductAlreadyExists()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 10,
            ProductName = "Wireless Headphones",
            IsActive = true
        };

        _productRepositoryMock
            .Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync(product);

        _wishlistRepositoryMock
            .Setup(r => r.ExistsAsync(1, 10))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _wishlistService.AddAsync(1, 10));

        _wishlistRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Wishlist>()),
            Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_ShouldReturnTrue_WhenItemIsRemoved()
    {
        // Arrange
        _wishlistRepositoryMock
            .Setup(r => r.RemoveAsync(1, 10))
            .ReturnsAsync(true);

        // Act
        var result = await _wishlistService.RemoveAsync(1, 10);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RemoveAsync_ShouldReturnFalse_WhenItemDoesNotExist()
    {
        // Arrange
        _wishlistRepositoryMock
            .Setup(r => r.RemoveAsync(1, 10))
            .ReturnsAsync(false);

        // Act
        var result = await _wishlistService.RemoveAsync(1, 10);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrue_WhenProductExists()
    {
        // Arrange
        _wishlistRepositoryMock
            .Setup(r => r.ExistsAsync(1, 10))
            .ReturnsAsync(true);

        // Act
        var result = await _wishlistService.ExistsAsync(1, 10);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnFalse_WhenProductDoesNotExist()
    {
        // Arrange
        _wishlistRepositoryMock
            .Setup(r => r.ExistsAsync(1, 10))
            .ReturnsAsync(false);

        // Act
        var result = await _wishlistService.ExistsAsync(1, 10);

        // Assert
        Assert.False(result);
    }
}
