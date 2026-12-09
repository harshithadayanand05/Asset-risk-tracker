namespace AssetRiskTracker.Api.DTOs.Auth;

/// <summary>
/// Response payload returned after successful registration or login.
/// </summary>
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public UserDto User { get; set; } = new();
}
