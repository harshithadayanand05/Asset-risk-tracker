using AssetRiskTracker.Api.Models;

namespace AssetRiskTracker.Api.Services;

/// <summary>
/// Represents a newly issued JWT token and its UTC expiration timestamp.
/// </summary>
public sealed record TokenResult(string Token, DateTime ExpiresAtUtc);

/// <summary>
/// Generates signed JWT access tokens for authenticated users.
/// </summary>
public interface IJwtTokenService
{
    TokenResult GenerateToken(User user);
}
