using ManufacturingIssueTracker.Api.Data;
using ManufacturingIssueTracker.Api.DTOs;
using ManufacturingIssueTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingIssueTracker.Api.Services;

public class IssueService(IssueTrackerDbContext dbContext) : IIssueService
{
    public async Task<IReadOnlyList<IssueDto>> GetAllAsync(
        IssueFilter filter,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Issues.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.ProductionArea))
        {
            var productionArea = EscapeLikePattern(filter.ProductionArea.Trim());
            query = query.Where(issue =>
                EF.Functions.Like(issue.ProductionArea, $"%{productionArea}%", "\\"));
        }

        if (filter.Priority.HasValue)
        {
            query = query.Where(issue => issue.Priority == filter.Priority.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(issue => issue.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = EscapeLikePattern(filter.Search.Trim());
            query = query.Where(issue =>
                EF.Functions.Like(issue.Title, $"%{search}%", "\\")
                || EF.Functions.Like(issue.Description, $"%{search}%", "\\")
                || (issue.RootCause != null && EF.Functions.Like(issue.RootCause, $"%{search}%", "\\")));
        }

        return await query
                .OrderByDescending(issue => issue.CreatedAt)
                .Select(issue => ToDto(issue))
                .ToListAsync(cancellationToken);
    }

    public async Task<IssueDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var issue = await dbContext.Issues
            .AsNoTracking()
            .FirstOrDefaultAsync(issue => issue.Id == id, cancellationToken);

        return issue is null ? null : ToDto(issue);
    }

    public async Task<IssueDto> CreateAsync(CreateIssueRequest request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var issue = new ManufacturingIssue
        {
            Title = request.Title,
            Description = request.Description,
            ProductionArea = request.ProductionArea,
            Priority = request.Priority,
            Status = request.Status,
            CreatedAt = now,
            UpdatedAt = now,
            RootCause = request.RootCause,
            ResolutionNotes = request.ResolutionNotes
        };

        dbContext.Issues.Add(issue);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(issue);
    }

    public async Task<IssueDto?> UpdateAsync(int id, UpdateIssueRequest request, CancellationToken cancellationToken)
    {
        var issue = await dbContext.Issues.FindAsync([id], cancellationToken);
        if (issue is null)
        {
            return null;
        }

        issue.Title = request.Title;
        issue.Description = request.Description;
        issue.ProductionArea = request.ProductionArea;
        issue.Priority = request.Priority;
        issue.Status = request.Status;
        issue.RootCause = request.RootCause;
        issue.ResolutionNotes = request.ResolutionNotes;
        issue.UpdatedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(issue);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var issue = await dbContext.Issues.FindAsync([id], cancellationToken);
        if (issue is null)
        {
            return false;
        }

        dbContext.Issues.Remove(issue);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static IssueDto ToDto(ManufacturingIssue issue)
    {
        return new IssueDto(
            issue.Id,
            issue.Title,
            issue.Description,
            issue.ProductionArea,
            issue.Priority,
            issue.Status,
            issue.CreatedAt,
            issue.UpdatedAt,
            issue.RootCause,
            issue.ResolutionNotes);
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);
    }
}
