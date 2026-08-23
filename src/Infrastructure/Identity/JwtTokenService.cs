using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CRN.ProductApi.Application.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CRN.ProductApi.Infrastructure.Identity;

/// <summary>
/// Issues and refreshes JWTs.
///
/// Refresh tokens are kept in an in-memory dictionary for this assessment - that's enough
/// to demonstrate the refresh flow end to end. In a real system you'd persist them
/// (database/Redis) so they survive an app restart and can be revoked.
/// </summary>
public class JwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;

    // refreshToken -> (username, expiryUtc)
    private static readonly ConcurrentDictionary<string, (string Username, DateTime ExpiresUtc)> RefreshTokenStore = new();

    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public TokenResult IssueTokens(string username)
    {
        var accessToken = GenerateAccessToken(username);
        var refreshToken = GenerateRefreshToken();

        RefreshTokenStore[refreshToken] = (username, DateTime.UtcNow.AddDays(_settings.RefreshTokenDays));

        return new TokenResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresInSeconds = _settings.AccessTokenMinutes * 60
        };
    }

    public TokenResult? RefreshTokens(string refreshToken)
    {
        if (!RefreshTokenStore.TryGetValue(refreshToken, out var entry))
        {
            return null;
        }

        if (entry.ExpiresUtc < DateTime.UtcNow)
        {
            RefreshTokenStore.TryRemove(refreshToken, out _);
            return null;
        }

        // Rotate: invalidate the old refresh token and issue a brand new pair.
        RefreshTokenStore.TryRemove(refreshToken, out _);
        return IssueTokens(entry.Username);
    }

    private string GenerateAccessToken(string username)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            // Single demo user -> hardcoded "Admin" role. A real user store would look this
            // up per-user; this exists to demonstrate role-based authorization on the
            // sensitive (delete) endpoints, as called out in the assessment's security list.
            new Claim("role", "Admin")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes);
    }
}