using System.ComponentModel.DataAnnotations;

namespace AssetRiskTracker.Api.Models;

/// <summary>
/// Represents an insured physical property/facility tracked for engineering risk.
/// </summary>
public class Asset
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public AssetType Type { get; set; }

    [Required]
    [MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    public RiskLevel RiskLevel { get; set; } = RiskLevel.Low;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property: one asset can have many risk inspections over time.
    public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
}
