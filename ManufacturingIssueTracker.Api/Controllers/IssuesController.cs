using ManufacturingIssueTracker.Api.DTOs;
using ManufacturingIssueTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ManufacturingIssueTracker.Api.Controllers;

[ApiController]
[Route("api/issues")]
public class IssuesController(IIssueService issueService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IssueDto>>> GetIssues(CancellationToken cancellationToken)
    {
        var issues = await issueService.GetAllAsync(cancellationToken);
        return Ok(issues);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IssueDto>> GetIssue(int id, CancellationToken cancellationToken)
    {
        var issue = await issueService.GetByIdAsync(id, cancellationToken);
        return issue is null ? NotFound() : Ok(issue);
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
        int id,
        UpdateIssueRequest request,
        CancellationToken cancellationToken)
    {
        var issue = await issueService.UpdateAsync(id, request, cancellationToken);
        return issue is null ? NotFound() : Ok(issue);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteIssue(int id, CancellationToken cancellationToken)
    {
        var deleted = await issueService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
