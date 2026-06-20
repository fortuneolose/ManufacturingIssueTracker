namespace ManufacturingIssueTracker.Api.Models;

public class ManufacturingIssue
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ProductionArea { get; set; } = string.Empty;

    public IssuePriority Priority { get; set; }

    public IssueStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public string? RootCause { get; set; }

    public string? ResolutionNotes { get; set; }
}
