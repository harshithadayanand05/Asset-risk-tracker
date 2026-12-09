using System.ComponentModel.DataAnnotations;

namespace AssetRiskTracker.Api.Models;

/// <summary>
/// Represents a site risk inspection performed on an asset by an inspector.
/// </summary>
public class Inspection
{
    public int Id { get; set; }

    public int AssetId { get; set; }

    public int InspectorId { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    [MaxLength(2000)]
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// Overall safety/compliance score from 0 (worst) to 100 (best).
    /// </summary>
    [Range(0, 100)]
    public int Score { get; set; }

    // Navigation properties
    public Asset Asset { get; set; } = null!;

    public User Inspector { get; set; } = null!;

    // One inspection can uncover multiple risk issues.
    public ICollection<Issue> Issues { get; set; } = new List<Issue>();
}
