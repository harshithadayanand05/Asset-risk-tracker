using System.ComponentModel.DataAnnotations;

namespace AssetRiskTracker.Api.Models;

/// <summary>
/// Represents a specific hazard or defect (e.g., damaged sprinkler, blocked fire exit)
/// identified during an inspection and tracked until resolved.
/// </summary>
public class Issue
{
    public int Id { get; set; }

    public int InspectionId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public IssueSeverity Severity { get; set; } = IssueSeverity.Medium;

    public IssueStatus Status { get; set; } = IssueStatus.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Populated automatically when the issue transitions to Resolved.
    /// </summary>
    public DateTime? ResolvedAt { get; set; }

    // Navigation property back to the parent inspection.
    public Inspection Inspection { get; set; } = null!;
}
