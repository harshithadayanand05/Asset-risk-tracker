using System.ComponentModel.DataAnnotations;

namespace AssetRiskTracker.Api.DTOs.Auth;

/// <summary>
/// Request payload for registering a new user account.
/// </summary>
public class RegisterRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}
