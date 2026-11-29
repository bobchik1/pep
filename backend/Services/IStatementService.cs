using FoundBureau.Api.Dtos;
using FoundBureau.Api.Models;

namespace FoundBureau.Api.Services;

public interface IStatementService
{
    IReadOnlyList<Statement> GetAll();
    Statement? GetById(int id);
    ServiceResult<Statement> Create(CreateStatementRequest request, int actorId);
    ServiceResult<Statement> Assign(int id, int assigneeUserId, int actorId);
    ServiceResult<Statement> ChangeStatus(int id, string status, int actorId);
}
