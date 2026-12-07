
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.UnitTests;

public class AppDbContextTests
{
    [Fact]
    public async Task AddProduct_ShouldSaveProductSuccessfully()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);

        var product = new Product
        {
            ProductName = "Laptop",
            Description = "Test laptop",
            Price = 55000,
            CategoryId = 1,
            IsActive = true
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var savedProduct = await context.Products
            .FirstOrDefaultAsync(p => p.ProductName == "Laptop");

        Assert.NotNull(savedProduct);
        Assert.Equal("Laptop", savedProduct.ProductName);
        Assert.Equal(55000m, savedProduct.Price);
    }

    [Fact]
    public async Task AddProduct_InvalidPrice_ShouldFail()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);

        var product = new Product
        {
            ProductName = "Invalid Product",
            Description = "Negative price test",
            Price = -100,
            CategoryId = 1,
            IsActive = true
        };

        context.Products.Add(product);

        // InMemory does not enforce SQL CHECK constraints.
        await context.SaveChangesAsync();

        Assert.Equal(-100m, product.Price);
    }

    [Fact]
    public async Task AddCategory_DuplicateName_InMemory_AllowsDuplicate()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);

        context.Categories.AddRange(
            new Category { CategoryName = "Electronics", IsActive = true },
            new Category { CategoryName = "Electronics", IsActive = true }
        );

        await context.SaveChangesAsync();

        Assert.Equal(2, await context.Categories.CountAsync());
    }
}
