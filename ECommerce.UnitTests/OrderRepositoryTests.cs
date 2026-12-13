//using ECommerce.Domain.Entities;
//using ECommerce.Infrastructure.Data;
//using ECommerce.Infrastructure.Repositories;
//using Microsoft.Data.Sqlite;
//using Microsoft.EntityFrameworkCore;
//using Xunit;

//public class OrderRepositoryTests
//{
//    [Fact]
//    public async Task CreateOrderAsync_ShouldRollbackChanges_WhenDatabaseSaveFails()
//    {
//        await using var connection =
//            new SqliteConnection("Data Source=:memory:");

//        await connection.OpenAsync();

//        var options = new DbContextOptionsBuilder<AppDbContext>()
//            .UseSqlite(connection)
//            .Options;

//        await using var context = new AppDbContext(options);

//        await context.Database.EnsureCreatedAsync();

//        // Arrange: create required test data
//        var category = new Category
//        {
//            CategoryId = 1,
//            CategoryName = "Electronics"
//        };

//        var user = new User
//        {
//            UserId = 1,
//            Name = "Test User",
//            Email = "test@example.com",
//            PasswordHash = "test-hash"
//        };

//        context.Categories.Add(category);
//        context.Users.Add(user);

//        await context.SaveChangesAsync();

//        var product1 = new Product
//        {
//            ProductId = 1,
//            ProductName = "Headphones",
//            Price = 1000,
//            StockQuantity = 10,
//            CategoryId = 1
//        };

//        var product2 = new Product
//        {
//            ProductId = 2,
//            ProductName = "Keyboard",
//            Price = 2000,
//            StockQuantity = 20,
//            CategoryId = 1
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CreatedAt = DateTime.UtcNow,
//            UpdatedAt = DateTime.UtcNow
//        };

//        context.Products.AddRange(product1, product2);
//        context.Carts.Add(cart);

//        await context.SaveChangesAsync();

//        context.CartItems.AddRange(
//            new CartItem
//            {
//                CartId = 1,
//                ProductId = 1,
//                Quantity = 2,
//                AddedAt = DateTime.UtcNow
//            },
//            new CartItem
//            {
//                CartId = 1,
//                ProductId = 2,
//                Quantity = 2,
//                AddedAt = DateTime.UtcNow
//            });

//        await context.SaveChangesAsync();

//        // Force the second product update to fail.
//        await context.Database.ExecuteSqlRawAsync(
//            """
//            CREATE TRIGGER FailSecondProductUpdate
//            BEFORE UPDATE OF StockQuantity ON Products
//            WHEN OLD.ProductId = 2
//            BEGIN
//                SELECT RAISE(ABORT, 'Simulated database failure');
//            END;
//            """);

//        var cartFromDatabase = await context.Carts
//            .Include(c => c.CartItems)
//            .ThenInclude(ci => ci.Product)
//            .FirstAsync(c => c.CartId == 1);

//        var order = new Order
//        {
//            UserId = 1,
//            TotalAmount = 6000,
//            DeliveryAddress = "Dindigul"
//        };

//        var repository = new OrderRepository(context);

//        // Act & Assert
//        await Assert.ThrowsAsync<DbUpdateException>(
//            () => repository.CreateOrderAsync(
//                order,
//                cartFromDatabase));

//        // Verify database state using a fresh context.
//        await using var verificationContext =
//            new AppDbContext(options);

//        var savedProduct1 = await verificationContext.Products
//            .AsNoTracking()
//            .FirstAsync(p => p.ProductId == 1);

//        var savedCartItems = await verificationContext.CartItems
//            .AsNoTracking()
//            .ToListAsync();

//        var savedOrders = await verificationContext.Orders
//            .AsNoTracking()
//            .ToListAsync();

//        Assert.Equal(10, savedProduct1.StockQuantity);
//        Assert.Equal(2, savedCartItems.Count);
//        Assert.Empty(savedOrders);
//    }

//    [Fact]
//    public async Task CreateOrderAsync_ShouldThrowException_WhenQuantityIsZero()
//    {
//        await using var connection =
//            new SqliteConnection("Data Source=:memory:");

//        await connection.OpenAsync();

//        var options = new DbContextOptionsBuilder<AppDbContext>()
//            .UseSqlite(connection)
//            .Options;

//        await using var context = new AppDbContext(options);

//        await context.Database.EnsureCreatedAsync();

//        var category = new Category
//        {
//            CategoryId = 1,
//            CategoryName = "Electronics"
//        };

//        var user = new User
//        {
//            UserId = 1,
//            Name = "Test User",
//            Email = "test@example.com",
//            PasswordHash = "test-hash"
//        };

//        context.Categories.Add(category);
//        context.Users.Add(user);

//        await context.SaveChangesAsync();

//        var product = new Product
//        {
//            ProductId = 1,
//            ProductName = "Headphones",
//            Price = 1000,
//            StockQuantity = 10,
//            CategoryId = 1
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CreatedAt = DateTime.UtcNow,
//            UpdatedAt = DateTime.UtcNow
//        };

//        context.Products.Add(product);
//        context.Carts.Add(cart);

//        await context.SaveChangesAsync();

//        context.CartItems.Add(new CartItem
//        {
//            CartId = 1,
//            ProductId = 1,
//            Quantity = 0,
//            AddedAt = DateTime.UtcNow
//        });

//        await context.SaveChangesAsync();

//        var cartFromDatabase = await context.Carts
//            .Include(c => c.CartItems)
//            .ThenInclude(ci => ci.Product)
//            .FirstAsync(c => c.CartId == 1);

//        var order = new Order
//        {
//            UserId = 1,
//            TotalAmount = 0,
//            DeliveryAddress = "Dindigul"
//        };

//        var repository = new OrderRepository(context);

//        await Assert.ThrowsAsync<InvalidOperationException>(
//    () => repository.CreateOrderAsync(order, cartFromDatabase));
//    }

//    [Fact]
//    public async Task CreateOrderAsync_ShouldThrowException_WhenQuantityIsNegative()
//    {
//        await using var connection =
//            new SqliteConnection("Data Source=:memory:");

//        await connection.OpenAsync();

//        var options = new DbContextOptionsBuilder<AppDbContext>()
//            .UseSqlite(connection)
//            .Options;

//        await using var context = new AppDbContext(options);

//        await context.Database.EnsureCreatedAsync();

//        var category = new Category
//        {
//            CategoryId = 1,
//            CategoryName = "Electronics"
//        };

//        var user = new User
//        {
//            UserId = 1,
//            Name = "Test User",
//            Email = "test@example.com",
//            PasswordHash = "test-hash"
//        };

//        context.Categories.Add(category);
//        context.Users.Add(user);

//        await context.SaveChangesAsync();

//        var product = new Product
//        {
//            ProductId = 1,
//            ProductName = "Headphones",
//            Price = 1000,
//            StockQuantity = 10,
//            CategoryId = 1
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CreatedAt = DateTime.UtcNow,
//            UpdatedAt = DateTime.UtcNow
//        };

//        context.Products.Add(product);
//        context.Carts.Add(cart);

//        await context.SaveChangesAsync();

//        context.CartItems.Add(new CartItem
//        {
//            CartId = 1,
//            ProductId = 1,
//            Quantity = -1,
//            AddedAt = DateTime.UtcNow
//        });

//        await context.SaveChangesAsync();

//        var cartFromDatabase = await context.Carts
//            .Include(c => c.CartItems)
//            .ThenInclude(ci => ci.Product)
//            .FirstAsync(c => c.CartId == 1);

//        var order = new Order
//        {
//            UserId = 1,
//            TotalAmount = 0,
//            DeliveryAddress = "Dindigul"
//        };

//        var repository = new OrderRepository(context);

//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => repository.CreateOrderAsync(order, cartFromDatabase));
//    }


//    [Fact]
//    public async Task CreateOrderAsync_ShouldThrowException_WhenQuantityExceedsStock()
//    {
//        await using var connection =
//            new SqliteConnection("Data Source=:memory:");

//        await connection.OpenAsync();

//        var options = new DbContextOptionsBuilder<AppDbContext>()
//            .UseSqlite(connection)
//            .Options;

//        await using var context = new AppDbContext(options);

//        await context.Database.EnsureCreatedAsync();

//        var category = new Category
//        {
//            CategoryId = 1,
//            CategoryName = "Electronics"
//        };

//        var user = new User
//        {
//            UserId = 1,
//            Name = "Test User",
//            Email = "test@example.com",
//            PasswordHash = "test-hash"
//        };

//        context.Categories.Add(category);
//        context.Users.Add(user);

//        await context.SaveChangesAsync();

//        var product = new Product
//        {
//            ProductId = 1,
//            ProductName = "Headphones",
//            Price = 1000,
//            StockQuantity = 10,
//            CategoryId = 1
//        };

//        var cart = new Cart
//        {
//            CartId = 1,
//            UserId = 1,
//            CreatedAt = DateTime.UtcNow,
//            UpdatedAt = DateTime.UtcNow
//        };

//        context.Products.Add(product);
//        context.Carts.Add(cart);

//        await context.SaveChangesAsync();

//        context.CartItems.Add(new CartItem
//        {
//            CartId = 1,
//            ProductId = 1,
//            Quantity = 15,
//            AddedAt = DateTime.UtcNow
//        });

//        await context.SaveChangesAsync();

//        var cartFromDatabase = await context.Carts
//            .Include(c => c.CartItems)
//            .ThenInclude(ci => ci.Product)
//            .FirstAsync(c => c.CartId == 1);

//        var order = new Order
//        {
//            UserId = 1,
//            TotalAmount = 15000,
//            DeliveryAddress = "Dindigul"
//        };

//        var repository = new OrderRepository(context);

//        await Assert.ThrowsAsync<InvalidOperationException>(
//            () => repository.CreateOrderAsync(order, cartFromDatabase));
//    }


//}   


using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class OrderRepositoryTests
{
    [Fact]
    public async Task CreateOrderAsync_ShouldRollbackChanges_WhenDatabaseSaveFails()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Arrange: create required test data
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var user = new User
        {
            UserId = 1,
            Name = "Test User",
            Email = "test@example.com",
            PasswordHash = "test-hash"
        };

        context.Categories.Add(category);
        context.Users.Add(user);

        await context.SaveChangesAsync();

        var product1 = new Product
        {
            ProductId = 1,
            ProductName = "Headphones",
            Price = 1000,
            StockQuantity = 10,
            CategoryId = 1,
            Inventory = new Inventory
            {
                AvailableStock = 10,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        var product2 = new Product
        {
            ProductId = 2,
            ProductName = "Keyboard",
            Price = 2000,
            StockQuantity = 20,
            CategoryId = 1,
            Inventory = new Inventory
            {
                AvailableStock = 20,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        var cart = new Cart
        {
            CartId = 1,
            UserId = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Products.AddRange(product1, product2);
        context.Carts.Add(cart);

        await context.SaveChangesAsync();

        context.CartItems.AddRange(
            new CartItem
            {
                CartId = 1,
                ProductId = 1,
                Quantity = 2,
                AddedAt = DateTime.UtcNow
            },
            new CartItem
            {
                CartId = 1,
                ProductId = 2,
                Quantity = 2,
                AddedAt = DateTime.UtcNow
            });

        await context.SaveChangesAsync();

        // Force the second inventory update to fail.
        await context.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER FailSecondInventoryUpdate
            BEFORE UPDATE OF AvailableStock ON Inventories
            WHEN OLD.ProductId = 2
            BEGIN
                SELECT RAISE(ABORT, 'Simulated database failure');
            END;
            """);

        var cartFromDatabase = await context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstAsync(c => c.CartId == 1);

        var order = new Order
        {
            UserId = 1,
            TotalAmount = 6000,
            DeliveryAddress = "Dindigul"
        };

        var repository = new OrderRepository(context);

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => repository.CreateOrderAsync(
                order,
                cartFromDatabase));

        // Verify database state using a fresh context.
        await using var verificationContext =
            new AppDbContext(options);

        var savedInventory1 = await verificationContext.Inventories
            .AsNoTracking()
            .FirstAsync(i => i.ProductId == 1);

        var savedCartItems = await verificationContext.CartItems
            .AsNoTracking()
            .ToListAsync();

        var savedOrders = await verificationContext.Orders
            .AsNoTracking()
            .ToListAsync();

        Assert.Equal(10, savedInventory1.AvailableStock);
        Assert.Equal(2, savedCartItems.Count);
        Assert.Empty(savedOrders);
    }

    [Fact]
    public async Task CreateOrderAsync_ShouldThrowException_WhenQuantityIsZero()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var user = new User
        {
            UserId = 1,
            Name = "Test User",
            Email = "test@example.com",
            PasswordHash = "test-hash"
        };

        context.Categories.Add(category);
        context.Users.Add(user);

        await context.SaveChangesAsync();

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Headphones",
            Price = 1000,
            StockQuantity = 10,
            CategoryId = 1,
            Inventory = new Inventory
            {
                AvailableStock = 10,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        var cart = new Cart
        {
            CartId = 1,
            UserId = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Products.Add(product);
        context.Carts.Add(cart);

        await context.SaveChangesAsync();

        context.CartItems.Add(new CartItem
        {
            CartId = 1,
            ProductId = 1,
            Quantity = 0,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var cartFromDatabase = await context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstAsync(c => c.CartId == 1);

        var order = new Order
        {
            UserId = 1,
            TotalAmount = 0,
            DeliveryAddress = "Dindigul"
        };

        var repository = new OrderRepository(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => repository.CreateOrderAsync(order, cartFromDatabase));
    }

    [Fact]
    public async Task CreateOrderAsync_ShouldThrowException_WhenQuantityIsNegative()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var user = new User
        {
            UserId = 1,
            Name = "Test User",
            Email = "test@example.com",
            PasswordHash = "test-hash"
        };

        context.Categories.Add(category);
        context.Users.Add(user);

        await context.SaveChangesAsync();

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Headphones",
            Price = 1000,
            StockQuantity = 10,
            CategoryId = 1,
            Inventory = new Inventory
            {
                AvailableStock = 10,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        var cart = new Cart
        {
            CartId = 1,
            UserId = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Products.Add(product);
        context.Carts.Add(cart);

        await context.SaveChangesAsync();

        context.CartItems.Add(new CartItem
        {
            CartId = 1,
            ProductId = 1,
            Quantity = -1,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var cartFromDatabase = await context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstAsync(c => c.CartId == 1);

        var order = new Order
        {
            UserId = 1,
            TotalAmount = 0,
            DeliveryAddress = "Dindigul"
        };

        var repository = new OrderRepository(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => repository.CreateOrderAsync(order, cartFromDatabase));
    }

    [Fact]
    public async Task CreateOrderAsync_ShouldThrowException_WhenQuantityExceedsStock()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var user = new User
        {
            UserId = 1,
            Name = "Test User",
            Email = "test@example.com",
            PasswordHash = "test-hash"
        };

        context.Categories.Add(category);
        context.Users.Add(user);

        await context.SaveChangesAsync();

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Headphones",
            Price = 1000,
            StockQuantity = 10,
            CategoryId = 1,
            Inventory = new Inventory
            {
                AvailableStock = 10,
                ReorderLevel = 5,
                LastUpdated = DateTime.UtcNow
            }
        };

        var cart = new Cart
        {
            CartId = 1,
            UserId = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Products.Add(product);
        context.Carts.Add(cart);

        await context.SaveChangesAsync();

        context.CartItems.Add(new CartItem
        {
            CartId = 1,
            ProductId = 1,
            Quantity = 15,
            AddedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var cartFromDatabase = await context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstAsync(c => c.CartId == 1);

        var order = new Order
        {
            UserId = 1,
            TotalAmount = 15000,
            DeliveryAddress = "Dindigul"
        };

        var repository = new OrderRepository(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => repository.CreateOrderAsync(order, cartFromDatabase));
    }
}
