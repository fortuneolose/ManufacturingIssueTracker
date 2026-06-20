using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ManufacturingIssueTracker.Api.DTOs;
using ManufacturingIssueTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ManufacturingIssueTracker.IntegrationTests;

public class IssuesControllerTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task PostAndGetIssue_ReturnsCreatedIssue()
    {
        using var factory = new IssueApiFactory();
        using var client = factory.CreateClient();

        var postResponse = await client.PostAsJsonAsync("/api/issues", NewRequest());
        Assert.True(
            postResponse.StatusCode == HttpStatusCode.Created,
            await postResponse.Content.ReadAsStringAsync());

        var created = await postResponse.Content.ReadFromJsonAsync<IssueDto>(JsonOptions);
        Assert.NotNull(created);

        var getResponse = await client.GetAsync($"/api/issues/{created.Id}");
        var fetched = await getResponse.Content.ReadFromJsonAsync<IssueDto>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.NotNull(fetched);
        Assert.Equal("Line stoppage at filler", fetched.Title);
    }

    [Fact]
    public async Task GetIssues_WithFilters_ReturnsMatchingIssues()
    {
        using var factory = new IssueApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/issues", NewRequest(title: "Filler reject spike"));
        var secondPost = await client.PostAsJsonAsync(
            "/api/issues",
            NewRequest(
                title: "Printer jam",
                productionArea: "Labelling",
                priority: IssuePriority.Low,
                status: IssueStatus.Closed));
        Assert.True(secondPost.IsSuccessStatusCode, await secondPost.Content.ReadAsStringAsync());

        var response = await client.GetAsync("/api/issues?priority=High&status=Open&productionArea=Filling&search=reject");
        var issues = await response.Content.ReadFromJsonAsync<List<IssueDto>>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(issues);
        var issue = Assert.Single(issues);
        Assert.Equal("Filler reject spike", issue.Title);
    }

    [Fact]
    public async Task PostIssue_WithInvalidBody_ReturnsValidationProblem()
    {
        using var factory = new IssueApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/issues",
            new
            {
                title = "No",
                description = "Short",
                productionArea = "",
                priority = "High",
                status = "Open"
            });
        Assert.True(
            response.StatusCode == HttpStatusCode.BadRequest,
            await response.Content.ReadAsStringAsync());

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal("Request validation failed.", problem.Title);
        Assert.Contains("Title", problem.Errors.Keys);
        Assert.Contains("Description", problem.Errors.Keys);
        Assert.Contains("ProductionArea", problem.Errors.Keys);
    }

    [Fact]
    public async Task GetIssue_WhenMissing_ReturnsProblemDetails()
    {
        using var factory = new IssueApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/issues/999");
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotNull(problem);
        Assert.Equal("Manufacturing issue not found.", problem.Title);
    }

    private static CreateIssueRequest NewRequest(
        string title = "Line stoppage at filler",
        string productionArea = "Filling",
        IssuePriority priority = IssuePriority.High,
        IssueStatus status = IssueStatus.Open)
    {
        return new CreateIssueRequest(
            title,
            "Operators reported repeated rejects and a short line stoppage.",
            productionArea,
            priority,
            status,
            null,
            null);
    }
}
