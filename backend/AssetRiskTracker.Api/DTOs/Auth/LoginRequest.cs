using System.ComponentModel.DataAnnotations;

namespace AssetRiskTracker.Api.DTOs.Auth;

/// <summary>
/// Request payload for authenticating an existing user.
/// </summary>
public class LoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
