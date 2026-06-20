using ManufacturingIssueTracker.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace ManufacturingIssueTracker.Api.DTOs;

public record CreateIssueRequest(
    [property: Required]
    [property: StringLength(120, MinimumLength = 3)]
    string Title,
    [property: Required]
    [property: StringLength(2_000, MinimumLength = 10)]
    string Description,
    [property: Required]
    [property: StringLength(80, MinimumLength = 2)]
    string ProductionArea,
    IssuePriority Priority,
    IssueStatus Status,
    [property: StringLength(1_000)]
    string? RootCause,
    [property: StringLength(1_000)]
    string? ResolutionNotes);
