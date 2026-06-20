using ManufacturingIssueTracker.Api.Data;
using ManufacturingIssueTracker.Api.DTOs;
using ManufacturingIssueTracker.Api.Models;
using ManufacturingIssueTracker.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingIssueTracker.UnitTests;

public class IssueServiceTests
{
    [Fact]
    public async Task CreateAsync_SavesIssueWithTimestamps()
    {
        await using var context = await CreateContextAsync();
        var service = new IssueService(context);

        var issue = await service.CreateAsync(NewCreateRequest(), CancellationToken.None);

        Assert.True(issue.Id > 0);
        Assert.Equal("Line stoppage at filler", issue.Title);
        Assert.Equal(IssuePriority.High, issue.Priority);
        Assert.Equal(IssueStatus.Open, issue.Status);
        Assert.NotEqual(default, issue.CreatedAt);
        Assert.Equal(issue.CreatedAt, issue.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_WhenIssueExists_UpdatesBusinessFields()
    {
        await using var context = await CreateContextAsync();
        var service = new IssueService(context);
        var created = await service.CreateAsync(NewCreateRequest(), CancellationToken.None);

        var updated = await service.UpdateAsync(
            created.Id,
            new UpdateIssueRequest(
                "Pump seal replacement",
                "Maintenance replaced the pump seal and restarted the line.",
                "Packaging",
                IssuePriority.Medium,
                IssueStatus.Resolved,
                "Worn pump seal",
                "Seal replaced and PM interval shortened."),
            CancellationToken.None);

        Assert.NotNull(updated);
        Assert.Equal(IssueStatus.Resolved, updated.Status);
        Assert.Equal("Worn pump seal", updated.RootCause);
        Assert.True(updated.UpdatedAt >= created.UpdatedAt);
    }

    [Fact]
    public async Task GetAllAsync_AppliesPriorityStatusAreaAndSearchFilters()
    {
        await using var context = await CreateContextAsync();
        var service = new IssueService(context);
        await service.CreateAsync(NewCreateRequest(title: "Filler reject spike"), CancellationToken.None);
        await service.CreateAsync(
            NewCreateRequest(
                title: "Label printer jam",
                productionArea: "Labelling",
                priority: IssuePriority.Low,
                status: IssueStatus.Closed,
                rootCause: "Roller alignment"),
            CancellationToken.None);

        var results = await service.GetAllAsync(
            new IssueFilter("Filling", IssuePriority.High, IssueStatus.Open, "reject"),
            CancellationToken.None);

        var issue = Assert.Single(results);
        Assert.Equal("Filler reject spike", issue.Title);
    }

    [Fact]
    public async Task DeleteAsync_WhenIssueDoesNotExist_ReturnsFalse()
    {
        await using var context = await CreateContextAsync();
        var service = new IssueService(context);

        var deleted = await service.DeleteAsync(999, CancellationToken.None);

        Assert.False(deleted);
    }

    private static async Task<IssueTrackerDbContext> CreateContextAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IssueTrackerDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new IssueTrackerDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return context;
    }

    private static CreateIssueRequest NewCreateRequest(
        string title = "Line stoppage at filler",
        string productionArea = "Filling",
        IssuePriority priority = IssuePriority.High,
        IssueStatus status = IssueStatus.Open,
        string? rootCause = null)
    {
        return new CreateIssueRequest(
            title,
            "Operators reported repeated rejects and a short line stoppage.",
            productionArea,
            priority,
            status,
            rootCause,
            null);
    }
}
