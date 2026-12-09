using System.ComponentModel.DataAnnotations;

namespace AssetRiskTracker.Api.Models;

/// <summary>
/// Represents an authenticated system user (Admin or Risk Inspector).
/// </summary>
public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Stores the salted cryptographic password hash (never plain text).
    /// </summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Inspector;

    // Navigation property: one user (inspector) can conduct many inspections.
    public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
}
