using System.ComponentModel.DataAnnotations;
using ManufacturingIssueTracker.Api.DTOs;
using ManufacturingIssueTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ManufacturingIssueTracker.Api.Controllers;

[ApiController]
[Route("api/issues")]
public class IssuesController(IIssueService issueService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IssueDto>>> GetIssues(
        [FromQuery] IssueFilter filter,
        CancellationToken cancellationToken)
    {
        var issues = await issueService.GetAllAsync(filter, cancellationToken);
        return Ok(issues);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IssueDto>> GetIssue(
        [Range(1, int.MaxValue)] int id,
        CancellationToken cancellationToken)
    {
        var issue = await issueService.GetByIdAsync(id, cancellationToken);
        return issue is null ? IssueNotFound(id) : Ok(issue);
    }

    [HttpPost]
    public async Task<ActionResult<IssueDto>> CreateIssue(
        CreateIssueRequest request,
        CancellationToken cancellationToken)
    {
        var issue = await issueService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetIssue), new { id = issue.Id }, issue);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<IssueDto>> UpdateIssue(
        [Range(1, int.MaxValue)] int id,
        UpdateIssueRequest request,
        CancellationToken cancellationToken)
    {
        var issue = await issueService.UpdateAsync(id, request, cancellationToken);
        return issue is null ? IssueNotFound(id) : Ok(issue);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteIssue(
        [Range(1, int.MaxValue)] int id,
        CancellationToken cancellationToken)
    {
        var deleted = await issueService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : IssueNotFound(id);
    }

    private NotFoundObjectResult IssueNotFound(int id)
    {
        return NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Manufacturing issue not found.",
            Detail = $"No manufacturing issue exists with id {id}.",
            Instance = HttpContext.Request.Path
        });
    }
}
