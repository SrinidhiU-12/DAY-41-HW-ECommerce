
using ECommerce.Application.DTOs.Auth;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequestDto request)
    {
        try
        {
            var result = await _authService.RegisterAsync(request);

            _logger.LogInformation(
    "User registration completed for {Email}",
    request.Email);

            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (InvalidOperationException ex)
        {

            _logger.LogWarning(
    ex,
    "User registration failed for {Email}",
    request.Email);

            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);

        if (result == null)
        {
            _logger.LogWarning(
       "Failed login attempt for {Email}",
       request.Email);

            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        _logger.LogInformation(
    "User login successful for {Email}",
    request.Email);

        return Ok(result);
    }
}
