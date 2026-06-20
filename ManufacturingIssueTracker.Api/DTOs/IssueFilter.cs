using ManufacturingIssueTracker.Api.Models;

namespace ManufacturingIssueTracker.Api.DTOs;

public record IssueFilter(
    string? ProductionArea,
    IssuePriority? Priority,
    IssueStatus? Status,
    string? Search);
