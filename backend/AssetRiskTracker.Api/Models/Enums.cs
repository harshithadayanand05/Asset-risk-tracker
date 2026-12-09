namespace AssetRiskTracker.Api.Models;

/// <summary>
/// Roles supported by the platform for role-based authorization.
/// </summary>
public enum UserRole
{
    Inspector = 0,
    Admin = 1
}

/// <summary>
/// Categories of physical properties/assets insured and inspected.
/// </summary>
public enum AssetType
{
    Warehouse = 0,
    Factory = 1,
    Office = 2,
    Retail = 3,
    Other = 4
}

/// <summary>
/// Overall risk rating assigned to a property/asset.
/// </summary>
public enum RiskLevel
{
    Low = 0,
    Medium = 1,
    High = 2
}

/// <summary>
/// Severity of an individual hazard or defect discovered during an inspection.
/// </summary>
public enum IssueSeverity
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

/// <summary>
/// Remediation lifecycle states for a tracked risk issue.
/// </summary>
public enum IssueStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2
}
