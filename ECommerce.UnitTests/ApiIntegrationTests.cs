//// using System.Net;
//// using System.IdentityModel.Tokens.Jwt;
//// using System.Security.Claims;
//// using System.Text;
//// using Microsoft.IdentityModel.Tokens;
//// using ECommerce.Application.Interfaces.Services;
//// using ECommerce.Domain.Entities;
//// using Microsoft.Extensions.DependencyInjection;

//// public class ApiIntegrationTests
////     : IClassFixture<CustomWebApplicationFactory>
//// {
////     private readonly CustomWebApplicationFactory _factory;

////     public ApiIntegrationTests(CustomWebApplicationFactory factory)
////     {
////         _factory = factory;
////     }

////   [Fact]
//// public async Task Inventory_GetAsCustomer_ReturnsForbidden()
//// {
////     using var client = _factory.CreateClient();

////     using var scope = _factory.Services.CreateScope();

////     var tokenService = scope.ServiceProvider
////         .GetRequiredService<IJwtTokenService>();

////     var customer = new User
////     {
////         UserId = 1,
////         Name = "Test Customer",
////         Email = "customer@test.com",
////         PasswordHash = "TestHash",
////         Role = "Customer",
////         IsActive = true
////     };

////     var token = tokenService.GenerateToken(customer);

////     client.DefaultRequestHeaders.Authorization =
////         new System.Net.Http.Headers.AuthenticationHeaderValue(
////             "Bearer",
////             token);

////     var response = await client.GetAsync("/api/Inventory");

////     Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
//// }
//// }


//using System.Net;
//using ECommerce.Application.Interfaces.Services;
//using ECommerce.Domain.Entities;
//using Microsoft.Extensions.DependencyInjection;

//public class ApiIntegrationTests
//    : IClassFixture<CustomWebApplicationFactory>
//{
//    private readonly CustomWebApplicationFactory _factory;

//    public ApiIntegrationTests(CustomWebApplicationFactory factory)
//    {
//        _factory = factory;
//    }

//    [Fact]
//    public async Task Products_GetAll_ReturnsOk()
//    {
//        using var client = _factory.CreateClient();

//        var response = await client.GetAsync("/api/Products");

//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//    }

//    [Fact]
//    public async Task Carts_GetWithoutToken_ReturnsUnauthorized()
//    {
//        using var client = _factory.CreateClient();

//        client.DefaultRequestHeaders.Authorization =
//       new System.Net.Http.Headers.AuthenticationHeaderValue(
//           "Bearer",
//           "invalid.jwt.token");

//        var response = await client.GetAsync("/api/Carts");

//        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//    }

//    [Fact]
//    public async Task Inventory_GetWithInvalidToken_ReturnsUnauthorized()
//    {
//        using var client = _factory.CreateClient();

//        client.DefaultRequestHeaders.Authorization =
//            new System.Net.Http.Headers.AuthenticationHeaderValue(
//                "Bearer",
//                "invalid.jwt.token");

//        var response = await client.GetAsync("/api/Inventory");

//        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
//    }

//    [Fact]
//    public async Task Inventory_GetAsCustomer_ReturnsForbidden()
//    {
//        using var client = _factory.CreateClient();
//        using var scope = _factory.Services.CreateScope();

//        var tokenService = scope.ServiceProvider
//            .GetRequiredService<IJwtTokenService>();

//        var customer = new User
//        {
//            UserId = 1,
//            Name = "Test Customer",
//            Email = "customer@test.com",
//            PasswordHash = "TestHash",
//            Role = "Customer",
//            IsActive = true
//        };

//        var token = tokenService.GenerateToken(customer);

//        client.DefaultRequestHeaders.Authorization =
//            new System.Net.Http.Headers.AuthenticationHeaderValue(
//                "Bearer",
//                token);

//        var response = await client.GetAsync("/api/Inventory");

//        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
//    }

//    [Fact]
//    public async Task Inventory_GetAsAdmin_ReturnsOk()
//    {
//        using var client = _factory.CreateClient();
//        using var scope = _factory.Services.CreateScope();

//        var tokenService = scope.ServiceProvider
//            .GetRequiredService<IJwtTokenService>();

//        var admin = new User
//        {
//            UserId = 2,
//            Name = "Test Admin",
//            Email = "admin@test.com",
//            PasswordHash = "TestHash",
//            Role = "Admin",
//            IsActive = true
//        };

//        var token = tokenService.GenerateToken(admin);

//        client.DefaultRequestHeaders.Authorization =
//            new System.Net.Http.Headers.AuthenticationHeaderValue(
//                "Bearer",
//                token);

//        var response = await client.GetAsync("/api/Inventory");

//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//    }
//}


using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Net;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using ECommerce.Application.DTOs.Orders;

public class ApiIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Products_GetAll_ReturnsOk()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Carts_GetWithoutToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Carts");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Inventory_GetWithoutToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/Inventory");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Inventory_GetWithInvalidToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                "invalid.jwt.token");

        var response = await client.GetAsync("/api/Inventory");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Inventory_GetAsCustomer_ReturnsForbidden()
    {
        using var client = _factory.CreateClient();
        using var scope = _factory.Services.CreateScope();

        var tokenService = scope.ServiceProvider
            .GetRequiredService<IJwtTokenService>();

        var customer = new User
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "customer@test.com",
            PasswordHash = "TestHash",
            Role = "Customer",
            IsActive = true
        };

        var token = tokenService.GenerateToken(customer);

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                token);

        var response = await client.GetAsync("/api/Inventory");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Inventory_GetAsAdmin_ReturnsOk()
    {
        using var client = _factory.CreateClient();
        using var scope = _factory.Services.CreateScope();

        var tokenService = scope.ServiceProvider
            .GetRequiredService<IJwtTokenService>();

        var admin = new User
        {
            UserId = 2,
            Name = "Test Admin",
            Email = "admin@test.com",
            PasswordHash = "TestHash",
            Role = "Admin",
            IsActive = true
        };

        var token = tokenService.GenerateToken(admin);

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                token);

        var response = await client.GetAsync("/api/Inventory");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]
public async Task Carts_AddItemWithInvalidProductId_ReturnsBadRequest()
{
    using var client = _factory.CreateClient();
    using var scope = _factory.Services.CreateScope();

    var tokenService = scope.ServiceProvider
        .GetRequiredService<IJwtTokenService>();

    var customer = new User
    {
        UserId = 1,
        Name = "Test Customer",
        Email = "customer@test.com",
        PasswordHash = "TestHash",
        Role = "Customer",
        IsActive = true
    };

    var token = tokenService.GenerateToken(customer);

    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", token);

    var response = await client.PostAsJsonAsync(
        "/api/Carts/items",
        new { ProductId = 0, Quantity = 1 });

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
}

[Fact]
public async Task Customer_CartCheckout_CreatesOrderAndDeductsInventory()
{
    using var scope = _factory.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var tokenService = scope.ServiceProvider
        .GetRequiredService<IJwtTokenService>();

    var category = new Category
    {
        CategoryName = $"Integration-{Guid.NewGuid():N}",
        Description = "Integration test category"
    };

    var product = new Product
    {
        ProductName = $"Test Product {Guid.NewGuid():N}",
        Description = "Integration test product",
        Price = 100m,
        StockQuantity = 10,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
        Category = category
    };

    var inventory = new Inventory
    {
        Product = product,
        AvailableStock = 10,
        ReorderLevel = 2,
        LastUpdated = DateTime.UtcNow
    };

    var customer = new User
    {
        Name = "Checkout Customer",
        Email = $"checkout-{Guid.NewGuid():N}@test.com",
        PasswordHash = "TestHash",
        Role = "Customer",
        IsActive = true
    };

    db.Users.Add(customer);
    db.Categories.Add(category);
    db.Products.Add(product);
    db.Inventories.Add(inventory);

    await db.SaveChangesAsync();

    using var client = _factory.CreateClient();

    var token = tokenService.GenerateToken(customer);

    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", token);

    var cartResponse = await client.PostAsJsonAsync(
        "/api/Carts/items",
        new { ProductId = product.ProductId, Quantity = 2 });

    Assert.Equal(HttpStatusCode.OK, cartResponse.StatusCode);

    var checkoutResponse = await client.PostAsJsonAsync(
        "/api/Orders",
        new
        {
            DeliveryAddress = "Integration Test Address",
            PaymentMethod = "Cash"
        });

    Assert.Equal(HttpStatusCode.Created, checkoutResponse.StatusCode);

    using var verificationScope = _factory.Services.CreateScope();

    var verificationDb = verificationScope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var updatedInventory = await verificationDb.Inventories
        .AsNoTracking()
        .SingleAsync(i => i.ProductId == product.ProductId);

    var remainingCartItems = await verificationDb.CartItems
        .AsNoTracking()
        .Where(ci => ci.Cart.UserId == customer.UserId)
        .CountAsync();

    var createdOrder = await verificationDb.Orders
        .AsNoTracking()
        .SingleAsync(o => o.UserId == customer.UserId);

        var payment = await verificationDb.Payments
    .AsNoTracking()
    .SingleAsync(p => p.OrderId == createdOrder.OrderId);

Assert.Equal("Cash", payment.PaymentMethod);
Assert.Equal("Pending", payment.PaymentStatus);

    Assert.Equal(8, updatedInventory.AvailableStock);
    Assert.Equal(0, remainingCartItems);
    Assert.Equal(200m, createdOrder.TotalAmount);
    Assert.Equal("Pending", createdOrder.OrderStatus);
}

[Fact]
public async Task Customer_PaymentAndCancellation_UpdateOrderAndRestoreInventory()
{
    using var scope = _factory.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var tokenService = scope.ServiceProvider
        .GetRequiredService<IJwtTokenService>();

    var category = new Category
    {
        CategoryName = $"Cancel-{Guid.NewGuid():N}",
        Description = "Cancellation test"
    };

    var product = new Product
    {
        ProductName = $"Cancel Product {Guid.NewGuid():N}",
        Description = "Cancellation test product",
        Price = 150m,
        StockQuantity = 10,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
        Category = category
    };

    var inventory = new Inventory
    {
        Product = product,
        AvailableStock = 10,
        ReorderLevel = 2,
        LastUpdated = DateTime.UtcNow
    };

    var customer = new User
    {
        Name = "Cancellation Customer",
        Email = $"cancel-{Guid.NewGuid():N}@test.com",
        PasswordHash = "TestHash",
        Role = "Customer",
        IsActive = true
    };

    db.Users.Add(customer);
    db.Categories.Add(category);
    db.Products.Add(product);
    db.Inventories.Add(inventory);

    await db.SaveChangesAsync();

    using var client = _factory.CreateClient();

    var token = tokenService.GenerateToken(customer);

    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", token);

    var cartResponse = await client.PostAsJsonAsync(
        "/api/Carts/items",
        new { ProductId = product.ProductId, Quantity = 3 });

    Assert.Equal(HttpStatusCode.OK, cartResponse.StatusCode);

    var checkoutResponse = await client.PostAsJsonAsync(
        "/api/Orders",
        new
        {
            DeliveryAddress = "Cancellation Test Address",
            PaymentMethod = "Cash"
        });

    Assert.Equal(HttpStatusCode.Created, checkoutResponse.StatusCode);

    var order = await checkoutResponse.Content
        .ReadFromJsonAsync<OrderDto>();

    Assert.NotNull(order);

    var paymentResponse = await client.PostAsJsonAsync(
        $"/api/Orders/{order.OrderId}/payment",
        new { IsSuccessful = true });

    Assert.Equal(HttpStatusCode.OK, paymentResponse.StatusCode);

    using var verificationScope = _factory.Services.CreateScope();

    var verificationDb = verificationScope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var paidPayment = await verificationDb.Payments
        .AsNoTracking()
        .SingleAsync(p => p.OrderId == order.OrderId);

    Assert.Equal("Paid", paidPayment.PaymentStatus);

    var cancelResponse = await client.DeleteAsync(
        $"/api/Orders/{order.OrderId}");

    Assert.Equal(HttpStatusCode.OK, cancelResponse.StatusCode);

    using var finalScope = _factory.Services.CreateScope();

    var finalDb = finalScope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var finalInventory = await finalDb.Inventories
        .AsNoTracking()
        .SingleAsync(i => i.ProductId == product.ProductId);

    var cancelledOrder = await finalDb.Orders
        .AsNoTracking()
        .SingleAsync(o => o.OrderId == order.OrderId);

    Assert.Equal(10, finalInventory.AvailableStock);
    Assert.Equal("Cancelled", cancelledOrder.OrderStatus);
}

[Fact]
public async Task Customer_CannotAccessAnotherCustomersOrder()
{
    using var scope = _factory.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var tokenService = scope.ServiceProvider
        .GetRequiredService<IJwtTokenService>();

    var category = new Category
    {
        CategoryName = $"Ownership-{Guid.NewGuid():N}",
        Description = "Ownership test"
    };

    var product = new Product
    {
        ProductName = $"Ownership Product {Guid.NewGuid():N}",
        Description = "Ownership test product",
        Price = 200m,
        StockQuantity = 10,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
        Category = category
    };

    var inventory = new Inventory
    {
        Product = product,
        AvailableStock = 10,
        ReorderLevel = 2,
        LastUpdated = DateTime.UtcNow
    };

    var owner = new User
    {
        Name = "Order Owner",
        Email = $"owner-{Guid.NewGuid():N}@test.com",
        PasswordHash = "TestHash",
        Role = "Customer",
        IsActive = true
    };

    var otherCustomer = new User
    {
        Name = "Other Customer",
        Email = $"other-{Guid.NewGuid():N}@test.com",
        PasswordHash = "TestHash",
        Role = "Customer",
        IsActive = true
    };

    db.Users.AddRange(owner, otherCustomer);
    db.Categories.Add(category);
    db.Products.Add(product);
    db.Inventories.Add(inventory);

    await db.SaveChangesAsync();

    using var ownerClient = _factory.CreateClient();

    var ownerToken = tokenService.GenerateToken(owner);

    ownerClient.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", ownerToken);

    var cartResponse = await ownerClient.PostAsJsonAsync(
        "/api/Carts/items",
        new { ProductId = product.ProductId, Quantity = 1 });

    Assert.Equal(HttpStatusCode.OK, cartResponse.StatusCode);

    var checkoutResponse = await ownerClient.PostAsJsonAsync(
        "/api/Orders",
        new
        {
            DeliveryAddress = "Ownership Test Address",
            PaymentMethod = "Cash"
        });

    Assert.Equal(HttpStatusCode.Created, checkoutResponse.StatusCode);

    var order = await checkoutResponse.Content
        .ReadFromJsonAsync<OrderDto>();

    Assert.NotNull(order);

    using var otherClient = _factory.CreateClient();

    var otherToken = tokenService.GenerateToken(otherCustomer);

    otherClient.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue(
            "Bearer", otherToken);

    var response = await otherClient.GetAsync(
        $"/api/Orders/{order.OrderId}");

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
}
}

