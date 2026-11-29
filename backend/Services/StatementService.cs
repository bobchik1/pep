using FoundBureau.Api.Data;
using FoundBureau.Api.Dtos;
using FoundBureau.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FoundBureau.Api.Services;

public sealed class StatementService(AppDbContext db) : IStatementService
{
    public async Task<IReadOnlyList<Statement>> GetAllAsync(CancellationToken cancellationToken) =>
        await db.Statements.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public Task<Statement?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Statements.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<ServiceResult<Statement>> CreateAsync(CreateStatementRequest request, int actorId, CancellationToken cancellationToken)
    {
        var actor = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == actorId, cancellationToken);
        if (actor is null) return ServiceResult<Statement>.Failure(401, "Не удалось определить пользователя.");
        if (actor.Role != "Applicant") return ServiceResult<Statement>.Failure(403, "Создавать заявления может пассажир.");
        if (!await db.Locations.AnyAsync(x => x.Id == request.LocationId, cancellationToken))
            return ServiceResult<Statement>.Failure(400, "Такой станции или зоны нет в справочнике.");
        if (request.Kind is not ("Found" or "Lost")) return ServiceResult<Statement>.Failure(400, "kind должен быть Found или Lost.");

        var statement = new Statement
        {
            Number = $"FN-{DateTime.UtcNow.Year}-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
            Kind = request.Kind.Trim(),
            Title = request.Title!.Trim(),
            LocationId = request.LocationId,
            Description = request.Description!.Trim(),
            Status = "New",
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = actorId
        };

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.Statements.Add(statement);
        await db.SaveChangesAsync(cancellationToken);
        statement.Number = $"FN-{statement.CreatedAt:yyyy}-{statement.Id:0000}";
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ServiceResult<Statement>.Success(statement);
    }

    public async Task<ServiceResult<Statement>> AssignAsync(int id, int assigneeUserId, int actorId, CancellationToken cancellationToken)
    {
        var actor = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == actorId, cancellationToken);
        if (actor is null) return ServiceResult<Statement>.Failure(401, "Не удалось определить пользователя.");
        if (actor.Role != "Dispatcher") return ServiceResult<Statement>.Failure(403, "Назначать исполнителя может дежурный приёмной.");

        var assignee = await db.Users.FirstOrDefaultAsync(x => x.Id == assigneeUserId, cancellationToken);
        if (assignee is null || assignee.Role != "DutyOfficer")
            return ServiceResult<Statement>.Failure(400, "Исполнитель должен быть сотрудником стола находок.");

        var statement = await db.Statements.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (statement is null) return ServiceResult<Statement>.Failure(404, "Заявление не найдено.");
        if (statement.Status != "New") return ServiceResult<Statement>.Failure(409, "Назначать сотрудника можно только новому заявлению.");

        statement.AssigneeUserId = assigneeUserId;
        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<Statement>.Success(statement);
    }

    public async Task<ServiceResult<Statement>> ChangeStatusAsync(int id, string status, int actorId, CancellationToken cancellationToken)
    {
        var actor = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == actorId, cancellationToken);
        if (actor is null) return ServiceResult<Statement>.Failure(401, "Не удалось определить пользователя.");
        if (actor.Role != "DutyOfficer") return ServiceResult<Statement>.Failure(403, "Менять статус может назначенный сотрудник.");

        var statement = await db.Statements.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (statement is null) return ServiceResult<Statement>.Failure(404, "Заявление не найдено.");

        if (status == "InProgress")
        {
            if (statement.Status != "New") return ServiceResult<Statement>.Failure(409, "В работу можно перевести только новое заявление.");
            if (statement.AssigneeUserId is null) return ServiceResult<Statement>.Failure(409, "Сначала назначьте сотрудника.");
            if (statement.AssigneeUserId != actorId)
                return ServiceResult<Statement>.Failure(403, "В работу может перевести только назначенный сотрудник.");
        }
        else if (status == "Closed")
        {
            if (statement.Status != "InProgress") return ServiceResult<Statement>.Failure(409, "Закрыть можно только заявление в работе.");
            if (statement.AssigneeUserId != actorId)
                return ServiceResult<Statement>.Failure(403, "Закрыть заявление может только назначенный сотрудник.");
        }
        else if (status == "Cancelled")
        {
            if (statement.Status is "Closed" or "Cancelled") return ServiceResult<Statement>.Failure(409, "Заявление уже завершено.");
            if (statement.AssigneeUserId is not null && statement.AssigneeUserId != actorId)
                return ServiceResult<Statement>.Failure(403, "Отменить заявление может только назначенный сотрудник.");
        }
        else
        {
            return ServiceResult<Statement>.Failure(400, "Недопустимый код статуса.");
        }

        statement.Status = status;
        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<Statement>.Success(statement);
    }
}
