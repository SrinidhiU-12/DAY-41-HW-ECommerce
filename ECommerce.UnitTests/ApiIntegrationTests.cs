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



using System.Net;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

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
}

