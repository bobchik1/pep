using FoundBureau.Api.Data;
using FoundBureau.Api.Dtos;
using FoundBureau.Api.Models;

namespace FoundBureau.Api.Services;

public sealed class StatementService(StatementStore store) : IStatementService
{
    public IReadOnlyList<Statement> GetAll() => store.GetAll();

    public Statement? GetById(int id) => store.GetById(id);

    public ServiceResult<Statement> Create(CreateStatementRequest request, int actorId)
    {
        var actor = UserCatalog.Find(actorId);
        if (actor is null) return ServiceResult<Statement>.Failure(401, "Неизвестный пользователь.");
        if (actor.Role != "Applicant") return ServiceResult<Statement>.Failure(403, "Создавать заявления может пассажир.");
        if (!LocationCatalog.Contains(request.LocationId)) return ServiceResult<Statement>.Failure(400, "Такой станции или зоны нет в справочнике.");
        if (request.Kind is not ("Found" or "Lost")) return ServiceResult<Statement>.Failure(400, "kind должен быть Found или Lost.");

        return ServiceResult<Statement>.Success(store.Create(request, actorId));
    }

    public ServiceResult<Statement> Assign(int id, int assigneeUserId, int actorId)
    {
        var actor = UserCatalog.Find(actorId);
        if (actor is null) return ServiceResult<Statement>.Failure(401, "Неизвестный пользователь.");
        if (actor.Role != "DutyOfficer") return ServiceResult<Statement>.Failure(403, "Назначать сотрудника может дежурный.");

        var assignee = UserCatalog.Find(assigneeUserId);
        if (assignee is null || assignee.Role != "DutyOfficer")
            return ServiceResult<Statement>.Failure(400, "Исполнитель должен быть сотрудником стола находок.");

        var statement = store.GetById(id);
        if (statement is null) return ServiceResult<Statement>.Failure(404, "Заявление не найдено.");
        if (statement.Status != "New") return ServiceResult<Statement>.Failure(409, "Назначать сотрудника можно только новому заявлению.");

        return ServiceResult<Statement>.Success(store.UpdateAssignee(id, assigneeUserId)!);
    }

    public ServiceResult<Statement> ChangeStatus(int id, string status, int actorId)
    {
        var actor = UserCatalog.Find(actorId);
        if (actor is null) return ServiceResult<Statement>.Failure(401, "Неизвестный пользователь.");
        if (actor.Role != "DutyOfficer") return ServiceResult<Statement>.Failure(403, "Менять статус может дежурный.");

        var statement = store.GetById(id);
        if (statement is null) return ServiceResult<Statement>.Failure(404, "Заявление не найдено.");

        if (status == "InProgress")
        {
            if (statement.AssigneeUserId is null)
                return ServiceResult<Statement>.Failure(409, "Сначала назначьте сотрудника.");
            if (statement.AssigneeUserId != actorId)
                return ServiceResult<Statement>.Failure(403, "Перевести в работу может только назначенный сотрудник.");
            if (statement.Status != "New")
                return ServiceResult<Statement>.Failure(409, "В работу можно перевести только новое заявление.");
        }
        else if (status == "Closed")
        {
            if (statement.Status != "InProgress")
                return ServiceResult<Statement>.Failure(409, "Закрыть можно только заявление в работе.");
            if (statement.AssigneeUserId != actorId)
                return ServiceResult<Statement>.Failure(403, "Закрыть заявление может только назначенный сотрудник.");
        }
        else if (status == "Cancelled")
        {
            if (statement.Status is "Closed" or "Cancelled")
                return ServiceResult<Statement>.Failure(409, "Заявление уже завершено.");
            if (statement.AssigneeUserId is not null && statement.AssigneeUserId != actorId)
                return ServiceResult<Statement>.Failure(403, "Отменить заявление может только назначенный сотрудник.");
        }
        else
        {
            return ServiceResult<Statement>.Failure(400, "Недопустимый код статуса.");
        }

        return ServiceResult<Statement>.Success(store.UpdateStatus(id, status)!);
    }
}
