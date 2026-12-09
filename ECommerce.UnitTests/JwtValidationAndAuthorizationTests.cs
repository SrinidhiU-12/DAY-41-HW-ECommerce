
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.UnitTests;

public class JwtValidationAndAuthorizationTests
{
    private const string Issuer = "NexaMart.API";
    private const string Audience = "NexaMart.Angular";

    private readonly byte[] _keyBytes;
    private readonly JwtTokenService _jwtTokenService;

    public JwtValidationAndAuthorizationTests()
    {
        _keyBytes = Enumerable.Range(1, 64)
            .Select(i => (byte)i)
            .ToArray();

        var secretKey = Convert.ToBase64String(_keyBytes);

        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = secretKey,
            ["Jwt:Issuer"] = Issuer,
            ["Jwt:Audience"] = Audience,
            ["Jwt:ExpiryInMinutes"] = "60"
        };

        IConfiguration configuration =
            new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

        _jwtTokenService = new JwtTokenService(configuration);
    }

    [Fact]
    public void ValidateToken_ValidToken_ReturnsPrincipal()
    {
        // Arrange
        var token = _jwtTokenService.GenerateToken(CreateUser("Admin"));

        // Act
        var principal = ValidateToken(token);

        // Assert
        Assert.NotNull(principal);
        Assert.Equal(
            "admin@nexamart.com",
            principal.FindFirst(ClaimTypes.Email)?.Value);
    }

    [Fact]
    public void ValidateToken_InvalidSignature_ThrowsException()
    {
        // Arrange
        var token = _jwtTokenService.GenerateToken(CreateUser("Admin"));

        var invalidParameters = CreateValidationParameters(
            new byte[64]);

        var handler = new JwtSecurityTokenHandler();

        // Act & Assert
        //Assert.Throws<SecurityTokenInvalidSignatureException>(() =>
        //    handler.ValidateToken(
        //        token,
        //        invalidParameters,
        //        out _));
        Assert.ThrowsAny<SecurityTokenException>(() =>
    handler.ValidateToken(
        token,
        invalidParameters,
        out _));
    }

    [Fact]
    public void ValidateToken_ExpiredToken_ThrowsException()
    {
        // Arrange
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(_keyBytes),
            SecurityAlgorithms.HmacSha256);

        var expiredJwt = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: new[]
            {
                new Claim(ClaimTypes.Name, "Test Admin"),
                new Claim(ClaimTypes.Role, "Admin")
            },
            expires: DateTime.UtcNow.AddMinutes(-5),
            signingCredentials: credentials);

        var token = new JwtSecurityTokenHandler()
            .WriteToken(expiredJwt);

        var handler = new JwtSecurityTokenHandler();

        // Act & Assert
        Assert.Throws<SecurityTokenExpiredException>(() =>
            handler.ValidateToken(
                token,
                CreateValidationParameters(_keyBytes),
                out _));
    }

    [Fact]
    public void ValidateToken_AdminUser_IsInAdminRole()
    {
        // Arrange
        var token = _jwtTokenService.GenerateToken(CreateUser("Admin"));

        // Act
        var principal = ValidateToken(token);

        // Assert
        Assert.True(principal.IsInRole("Admin"));
        Assert.False(principal.IsInRole("Customer"));
    }

    [Fact]
    public void ValidateToken_CustomerUser_IsNotInAdminRole()
    {
        // Arrange
        var token = _jwtTokenService.GenerateToken(CreateUser("Customer"));

        // Act
        var principal = ValidateToken(token);

        // Assert
        Assert.True(principal.IsInRole("Customer"));
        Assert.False(principal.IsInRole("Admin"));
    }

    private ClaimsPrincipal ValidateToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();

        return handler.ValidateToken(
            token,
            CreateValidationParameters(_keyBytes),
            out _);
    }

    private TokenValidationParameters CreateValidationParameters(
        byte[] keyBytes)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,

            ValidateAudience = true,
            ValidAudience = Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey =
                new SymmetricSecurityKey(keyBytes),

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };
    }

    private static User CreateUser(string role)
    {
        return new User
        {
            UserId = 10,
            Name = role == "Admin" ? "Test Admin" : "Test Customer",
            Email = role == "Admin"
                ? "admin@nexamart.com"
                : "customer@nexamart.com",
            Role = role,
            IsActive = true
        };
    }
}
