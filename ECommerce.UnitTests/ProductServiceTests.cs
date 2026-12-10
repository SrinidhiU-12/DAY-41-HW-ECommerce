
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using Moq;
using Xunit;

namespace ECommerce.UnitTests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<ICategoryRepository> _categoryRepo = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(
            _productRepo.Object,
            _categoryRepo.Object);
    }

    private static Category GetCategory(int id = 1)
    {
        return new Category
        {
            CategoryId = id,
            CategoryName = "Electronics"
        };
    }

    private static Product GetProduct()
    {
        return new Product
        {
            ProductId = 1,
            ProductName = "Headphones",
            Description = "Wireless headphones",
            Price = 2499,
            CategoryId = 1,
            IsActive = true,
            Category = GetCategory()
        };
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        var products = new List<Product> { GetProduct() };

        _productRepo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Headphones", result[0].ProductName);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingProduct_ReturnsProduct()
    {
        _productRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetProduct());

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Headphones", result.ProductName);
    }

    [Fact]
    public async Task GetByIdAsync_MissingProduct_ReturnsNull()
    {
        _productRepo.Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_CreatesProduct()
    {
        var category = GetCategory();

        _categoryRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        _productRepo.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Returns(Task.CompletedTask);

        _productRepo.Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var dto = new CreateProductDto
        {
            ProductName = "  Smart Watch  ",
            Description = "  Fitness tracking watch  ",
            Price = 3999,
            CategoryId = 1
        };

        var result = await _service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal("Smart Watch", result.ProductName);
        Assert.Equal("Fitness tracking watch", result.Description);
        Assert.Equal(3999, result.Price);
        Assert.Equal("Electronics", result.CategoryName);

        _productRepo.Verify(
            r => r.AddAsync(It.IsAny<Product>()), Times.Once);

        _productRepo.Verify(
            r => r.SaveChangesAsync(), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public async Task CreateAsync_InvalidPrice_ThrowsArgumentException(
        decimal price)
    {
        var dto = new CreateProductDto
        {
            ProductName = "Test Product",
            Description = "Test Description",
            Price = price,
            CategoryId = 1
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_MissingCategory_ThrowsKeyNotFoundException()
    {
        _categoryRepo.Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        var dto = new CreateProductDto
        {
            ProductName = "Test Product",
            Description = "Test Description",
            Price = 100,
            CategoryId = 99
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ExistingProduct_UpdatesProduct()
    {
        var product = GetProduct();
        var category = GetCategory();

        _productRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _categoryRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        _productRepo.Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var dto = new UpdateProductDto
        {
            ProductName = "Updated Headphones",
            Description = "Updated description",
            Price = 2999,
            CategoryId = 1,
            IsActive = true
        };

        var result = await _service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Updated Headphones", result.ProductName);
        Assert.Equal(2999, result.Price);

        _productRepo.Verify(
            r => r.Update(It.IsAny<Product>()), Times.Once);

        _productRepo.Verify(
            r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MissingProduct_ReturnsNull()
    {
        _productRepo.Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var dto = new UpdateProductDto
        {
            ProductName = "Test",
            Description = "Test",
            Price = 100,
            CategoryId = 1,
            IsActive = true
        };

        var result = await _service.UpdateAsync(99, dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_InvalidPrice_ThrowsArgumentException()
    {
        _productRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetProduct());

        var dto = new UpdateProductDto
        {
            ProductName = "Test",
            Description = "Test",
            Price = 0,
            CategoryId = 1,
            IsActive = true
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateAsync(1, dto));
    }

    [Fact]
    public async Task UpdateAsync_MissingCategory_ThrowsKeyNotFoundException()
    {
        _productRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetProduct());

        _categoryRepo.Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        var dto = new UpdateProductDto
        {
            ProductName = "Test",
            Description = "Test",
            Price = 100,
            CategoryId = 99,
            IsActive = true
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.UpdateAsync(1, dto));
    }

    [Fact]
    public async Task DeleteAsync_ExistingProduct_ReturnsTrue()
    {
        _productRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetProduct());

        _productRepo.Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);

        _productRepo.Verify(
            r => r.Delete(It.IsAny<Product>()), Times.Once);

        _productRepo.Verify(
            r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_MissingProduct_ReturnsFalse()
    {
        _productRepo.Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
    }
    [Fact]
    public async Task GetCatalogAsync_ReturnsPaginatedProducts()
    {
        var products = new List<Product> { GetProduct() };

        _productRepo.Setup(r => r.GetFilteredAsync(
            null, null, null, null, null, 1, 10))
            .ReturnsAsync((products, 35));

        var result = await _service.GetCatalogAsync(
            null, null, null, null, null, 1, 10);

        Assert.Single(result.Items);
        Assert.Equal(35, result.TotalCount);
        Assert.Equal(4, result.TotalPages);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal("Headphones", result.Items[0].ProductName);
    }

    [Fact]
    public async Task GetCatalogAsync_PassesSearchAndFiltersToRepository()
    {
        _productRepo.Setup(r => r.GetFilteredAsync(
            "headphones", 1, 100, 3000,
            "price-low-to-high", 1, 10))
            .ReturnsAsync((new List<Product> { GetProduct() }, 1));

        var result = await _service.GetCatalogAsync(
            "headphones", 1, 100, 3000,
            "price-low-to-high", 1, 10);

        Assert.Single(result.Items);

        _productRepo.Verify(r => r.GetFilteredAsync(
            "headphones", 1, 100, 3000,
            "price-low-to-high", 1, 10), Times.Once);
    }

    [Fact]
    public async Task GetCatalogAsync_InvalidPriceRange_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetCatalogAsync(
                null, null, 5000, 1000, null, 1, 10));
    }

    [Fact]
    public async Task GetCatalogAsync_NormalizesPaginationValues()
    {
        _productRepo.Setup(r => r.GetFilteredAsync(
            null, null, null, null, null, 1, 100))
            .ReturnsAsync((new List<Product>(), 0));

        var result = await _service.GetCatalogAsync(
            null, null, null, null, null, 0, 150);

        Assert.Equal(1, result.PageNumber);
        Assert.Equal(100, result.PageSize);

        _productRepo.Verify(r => r.GetFilteredAsync(
            null, null, null, null, null, 1, 100), Times.Once);
    }
}
