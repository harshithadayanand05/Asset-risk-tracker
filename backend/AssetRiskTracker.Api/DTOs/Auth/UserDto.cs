namespace AssetRiskTracker.Api.DTOs.Auth;

/// <summary>
/// Public projection of an authenticated user (excludes sensitive fields like PasswordHash).
/// </summary>
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
