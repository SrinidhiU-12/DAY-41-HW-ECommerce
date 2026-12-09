
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;

namespace ECommerce.UnitTests;

public class RoleAuthorizationTests
{
    private readonly IAuthorizationService _authorizationService;

    public RoleAuthorizationTests()
    {
        var services = new ServiceCollection();

        services.AddLogging();

        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        var provider = services.BuildServiceProvider();

        _authorizationService =
            provider.GetRequiredService<IAuthorizationService>();
    }

    [Fact]
    public async Task AdminUser_AccessAdminPolicy_Succeeds()
    {
        // Arrange
        var user = CreateUser("Admin");

        // Act
        var result = await _authorizationService.AuthorizeAsync(
            user,
            resource: null,
            policyName: "AdminOnly");

        // Assert
        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task CustomerUser_AccessAdminPolicy_Fails()
    {
        // Arrange
        var user = CreateUser("Customer");

        // Act
        var result = await _authorizationService.AuthorizeAsync(
            user,
            resource: null,
            policyName: "AdminOnly");

        // Assert
        Assert.False(result.Succeeded);
    }

    private static ClaimsPrincipal CreateUser(string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "Test User"),
            new Claim(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(
            claims,
            authenticationType: "TestAuthentication");

        return new ClaimsPrincipal(identity);
    }
}
