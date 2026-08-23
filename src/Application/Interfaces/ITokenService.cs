namespace CRN.ProductApi.Application.Interfaces;

public class TokenResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresInSeconds { get; set; }
}

public interface ITokenService
{
    /// <summary>Issues a fresh access + refresh token pair for a username.</summary>
    TokenResult IssueTokens(string username);

    /// <summary>
    /// Exchanges a still-valid refresh token for a new token pair.
    /// Returns null if the refresh token is missing, unknown, or expired.
    /// </summary>
    TokenResult? RefreshTokens(string refreshToken);
}
