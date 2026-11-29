using FoundBureau.Api.Dtos;
using FoundBureau.Api.Models;

namespace FoundBureau.Api.Data;

public sealed class StatementStore
{
    private readonly object _gate = new();
    private readonly List<Statement> _statements = [];
    private int _nextId = 1;

    public IReadOnlyList<Statement> GetAll()
    {
        lock (_gate) return _statements.ToArray();
    }

    public Statement? GetById(int id)
    {
        lock (_gate) return _statements.FirstOrDefault(statement => statement.Id == id);
    }

    public Statement Create(CreateStatementRequest request, int createdByUserId)
    {
        lock (_gate)
        {
            var id = _nextId++;
            var statement = new Statement
            {
                Id = id,
                Number = $"FN-{DateTime.UtcNow.Year}-{id:0000}",
                Kind = request.Kind!.Trim(),
                Title = request.Title!.Trim(),
                LocationId = request.LocationId,
                Description = request.Description!.Trim(),
                Status = "New",
                CreatedByUserId = createdByUserId,
                AssigneeUserId = null
            };

            _statements.Insert(0, statement);
            return statement;
        }
    }

    public Statement? UpdateAssignee(int id, int assigneeUserId)
    {
        lock (_gate)
        {
            var index = _statements.FindIndex(statement => statement.Id == id);
            if (index < 0) return null;
            var updated = _statements[index] with { AssigneeUserId = assigneeUserId };
            _statements[index] = updated;
            return updated;
        }
    }

    public Statement? UpdateStatus(int id, string status)
    {
        lock (_gate)
        {
            var index = _statements.FindIndex(statement => statement.Id == id);
            if (index < 0) return null;
            var updated = _statements[index] with { Status = status };
            _statements[index] = updated;
            return updated;
        }
    }
}
