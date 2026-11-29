using FoundBureau.Api.Dtos;
using FoundBureau.Api.Models;

namespace FoundBureau.Api.Services;

public interface IStatementService
{
    Task<IReadOnlyList<Statement>> GetAllAsync(CancellationToken cancellationToken);
    Task<Statement?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ServiceResult<Statement>> CreateAsync(CreateStatementRequest request, int actorId, CancellationToken cancellationToken);
    Task<ServiceResult<Statement>> AssignAsync(int id, int assigneeUserId, int actorId, CancellationToken cancellationToken);
    Task<ServiceResult<Statement>> ChangeStatusAsync(int id, string status, int actorId, CancellationToken cancellationToken);
}
