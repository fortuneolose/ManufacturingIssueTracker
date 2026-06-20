using ManufacturingIssueTracker.Api.DTOs;

namespace ManufacturingIssueTracker.Api.Services;

public interface IIssueService
{
    Task<IReadOnlyList<IssueDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<IssueDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<IssueDto> CreateAsync(CreateIssueRequest request, CancellationToken cancellationToken);

    Task<IssueDto?> UpdateAsync(int id, UpdateIssueRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
