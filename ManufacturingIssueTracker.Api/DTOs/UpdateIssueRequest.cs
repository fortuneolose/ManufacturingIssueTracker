using ManufacturingIssueTracker.Api.Models;

namespace ManufacturingIssueTracker.Api.DTOs;

public record UpdateIssueRequest(
    string Title,
    string Description,
    string ProductionArea,
    IssuePriority Priority,
    IssueStatus Status,
    string? RootCause,
    string? ResolutionNotes);
