using ManufacturingIssueTracker.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace ManufacturingIssueTracker.Api.DTOs;

public record UpdateIssueRequest(
    [param: Required]
    [param: StringLength(120, MinimumLength = 3)]
    string Title,
    [param: Required]
    [param: StringLength(2_000, MinimumLength = 10)]
    string Description,
    [param: Required]
    [param: StringLength(80, MinimumLength = 2)]
    string ProductionArea,
    IssuePriority Priority,
    IssueStatus Status,
    [param: StringLength(1_000)]
    string? RootCause,
    [param: StringLength(1_000)]
    string? ResolutionNotes);
