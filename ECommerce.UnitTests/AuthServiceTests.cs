
using ECommerce.Application.DTOs.Auth;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Security;
using Moq;

namespace ECommerce.UnitTests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHashService> _passwordHashService = new();
    private readonly Mock<IJwtTokenService> _jwtTokenService = new();

    private AuthService CreateService()
    {
        return new AuthService(
            _userRepository.Object,
            _passwordHashService.Object,
            _jwtTokenService.Object);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_CreatesCustomerSuccessfully()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test Customer",
            Email = "customer@nexamart.com",
            Password = "Customer@123"
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@nexamart.com"))
            .ReturnsAsync((User?)null);

        _passwordHashService
            .Setup(p => p.HashPassword("Customer@123"))
            .Returns("hashed-password");

        _userRepository
            .Setup(r => r.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) =>
            {
                user.UserId = 1;
                return user;
            });

        _jwtTokenService
            .Setup(j => j.GenerateToken(It.IsAny<User>()))
            .Returns("test-jwt-token");

        var service = CreateService();

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        Assert.Equal("customer@nexamart.com", result.Email);
        Assert.Equal("Customer", result.Role);
        Assert.Equal("test-jwt-token", result.Token);

        _userRepository.Verify(
            r => r.CreateAsync(It.Is<User>(u =>
                u.PasswordHash == "hashed-password" &&
                u.Role == "Customer")),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        var request = new RegisterRequestDto
        {
            Name = "Test Customer",
            Email = "customer@nexamart.com",
            Password = "Customer@123"
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@nexamart.com"))
            .ReturnsAsync(new User
            {
                UserId = 1,
                Email = "customer@nexamart.com"
            });

        var service = CreateService();

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(request));

        // Assert
        Assert.Equal(
            "An account with this email already exists.",
            exception.Message);

        _userRepository.Verify(
            r => r.CreateAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "customer@nexamart.com",
            Password = "Customer@123"
        };

        var user = new User
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "customer@nexamart.com",
            PasswordHash = "hashed-password",
            Role = "Customer",
            IsActive = true
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@nexamart.com"))
            .ReturnsAsync(user);

        _passwordHashService
            .Setup(p => p.VerifyPassword(
                "Customer@123",
                "hashed-password"))
            .Returns(true);

        _jwtTokenService
            .Setup(j => j.GenerateToken(user))
            .Returns("test-jwt-token");

        var service = CreateService();

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("customer@nexamart.com", result.Email);
        Assert.Equal("Customer", result.Role);
        Assert.Equal("test-jwt-token", result.Token);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsNull()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "customer@nexamart.com",
            Password = "WrongPassword@123"
        };

        var user = new User
        {
            UserId = 1,
            Email = "customer@nexamart.com",
            PasswordHash = "hashed-password",
            IsActive = true
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@nexamart.com"))
            .ReturnsAsync(user);

        _passwordHashService
            .Setup(p => p.VerifyPassword(
                "WrongPassword@123",
                "hashed-password"))
            .Returns(false);

        var service = CreateService();

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);

        _jwtTokenService.Verify(
            j => j.GenerateToken(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_UserDoesNotExist_ReturnsNull()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "unknown@nexamart.com",
            Password = "Password@123"
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("unknown@nexamart.com"))
            .ReturnsAsync((User?)null);

        var service = CreateService();

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_InactiveUser_ReturnsNull()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Email = "customer@nexamart.com",
            Password = "Customer@123"
        };

        var user = new User
        {
            UserId = 1,
            Email = "customer@nexamart.com",
            PasswordHash = "hashed-password",
            IsActive = false
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@nexamart.com"))
            .ReturnsAsync(user);

        var service = CreateService();

        // Act
        var result = await service.LoginAsync(request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void HashPassword_ValidPassword_ReturnsHashedValue()
    {
        var service = new PasswordHashService();
        var password = "Customer@123";

        var hashedPassword = service.HashPassword(password);

        Assert.NotEqual(password, hashedPassword);
        Assert.NotEmpty(hashedPassword);
    }

    [Fact]
    public void VerifyPassword_CorrectPassword_ReturnsTrue()
    {
        var service = new PasswordHashService();
        var password = "Customer@123";
        var hashedPassword = service.HashPassword(password);

        var result = service.VerifyPassword(password, hashedPassword);

        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_IncorrectPassword_ReturnsFalse()
    {
        var service = new PasswordHashService();
        var hashedPassword = service.HashPassword("Customer@123");

        var result = service.VerifyPassword(
            "WrongPassword@123",
            hashedPassword);

        Assert.False(result);
    }

}
