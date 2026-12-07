
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.UnitTests;

public class AppDbContextTests
{
    [Fact]
    public async Task AddProduct_ShouldSaveProductSuccessfully()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        // Act
        using var context = new AppDbContext(options);

        var product = new Product
        {
            Name = "Laptop",
            Description = "Test laptop",
            Price = 55000,
            IsActive = true
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        // Assert
        var savedProduct = await context.Products
            .FirstOrDefaultAsync(p => p.Name == "Laptop");

        Assert.NotNull(savedProduct);
        Assert.Equal("Laptop", savedProduct.Name);
        Assert.Equal(55000, savedProduct.Price);
    }
}
