using System.ComponentModel.DataAnnotations;

namespace AssetRiskTracker.Api.Configuration;

/// <summary>
/// Configuration settings for JWT token generation and bearer validation.
/// Note: <see cref="Key"/> must be supplied via user-secrets or environment variables, never committed to source control.
/// </summary>
public class JwtOptions
{
    public const string SectionName = "Jwt";
    public const int MinimumKeyLength = 32;

    /// <summary>
    /// Symmetric signing key (minimum 32 characters / 256 bits for HMAC-SHA256).
    /// </summary>
    [Required]
    [MinLength(MinimumKeyLength)]
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int ExpirationMinutes { get; set; } = 60;
}
