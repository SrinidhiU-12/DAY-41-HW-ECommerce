
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerce.UnitTests;

public class JwtTokenServiceTests
{
    private readonly JwtTokenService _jwtTokenService;
    private readonly string _secretKey;

    public JwtTokenServiceTests()
    {
        // Generate a test-only 64-byte key.
        _secretKey = Convert.ToBase64String(
            new byte[64].Select((_, i) => (byte)(i + 1)).ToArray());

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = _secretKey,
            ["Jwt:Issuer"] = "NexaMart.API",
            ["Jwt:Audience"] = "NexaMart.Angular",
            ["Jwt:ExpiryInMinutes"] = "60"
        };

        IConfiguration configuration =
            new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

        _jwtTokenService = new JwtTokenService(configuration);
    }

    [Fact]
    public void GenerateToken_ValidUser_ReturnsJwtToken()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.Equal(3, token.Split('.').Length);
    }

    [Fact]
    public void GenerateToken_ValidUser_ContainsCorrectClaims()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        // Assert
        Assert.Equal("10",
            jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

        Assert.Equal("Test Admin",
            jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);

        Assert.Equal("admin@nexamart.com",
            jwt.Claims.First(c => c.Type == ClaimTypes.Email).Value);

        Assert.Equal("Admin",
            jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Fact]
    public void GenerateToken_ValidUser_ContainsCorrectIssuerAndAudience()
    {
        // Arrange
        var user = CreateTestUser();

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        // Assert
        Assert.Equal("NexaMart.API", jwt.Issuer);
        Assert.Contains("NexaMart.Angular", jwt.Audiences);
    }

    [Fact]
    public void GenerateToken_ValidUser_SetsExpiryCorrectly()
    {
        // Arrange
        var user = CreateTestUser();
        var beforeGeneration = DateTime.UtcNow;

        // Act
        var token = _jwtTokenService.GenerateToken(user);

        var afterGeneration = DateTime.UtcNow;
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        // Assert
        Assert.True(
            jwt.ValidTo >= beforeGeneration.AddMinutes(60).AddSeconds(-2));

        Assert.True(
            jwt.ValidTo <= afterGeneration.AddMinutes(60).AddSeconds(2));
    }

    private static User CreateTestUser()
    {
        return new User
        {
            UserId = 10,
            Name = "Test Admin",
            Email = "admin@nexamart.com",
            Role = "Admin",
            IsActive = true
        };
    }
}
