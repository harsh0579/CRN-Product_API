using CRN.ProductApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CRN.ProductApi.API.Controllers;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RefreshRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>
/// Issues JWTs so the Product/Item endpoints can be called with [Authorize].
///
/// There's no user database for this assessment - credentials are checked against a single
/// demo user in configuration (see appsettings.json -> "DemoUser"). In a real system this
/// would validate against an Identity/user store instead.
/// </summary>
[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(ITokenService tokenService, IConfiguration configuration)
    {
        _tokenService = tokenService;
        _configuration = configuration;
    }

    /// <summary>POST /api/v1/auth/login - exchanges username/password for a token pair.</summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var expectedUsername = _configuration["DemoUser:Username"];
        var expectedPassword = _configuration["DemoUser:Password"];

        if (request.Username != expectedUsername || request.Password != expectedPassword)
        {
            return Unauthorized(new { error = "Invalid username or password." });
        }

        var tokens = _tokenService.IssueTokens(request.Username);
        return Ok(tokens);
    }

    /// <summary>POST /api/v1/auth/refresh - exchanges a still-valid refresh token for a new pair.</summary>
    [HttpPost("refresh")]
    public IActionResult Refresh([FromBody] RefreshRequest request)
    {
        var tokens = _tokenService.RefreshTokens(request.RefreshToken);

        if (tokens is null)
        {
            return Unauthorized(new { error = "Refresh token is invalid or expired." });
        }

        return Ok(tokens);
    }
}
