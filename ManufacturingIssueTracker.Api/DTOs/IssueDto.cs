using ManufacturingIssueTracker.Api.Models;

namespace ManufacturingIssueTracker.Api.DTOs;

public record IssueDto(
    int Id,
    string Title,
    string Description,
    string ProductionArea,
    IssuePriority Priority,
    IssueStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    string? RootCause,
    string? ResolutionNotes);
