using System.ComponentModel.DataAnnotations;

namespace FoundBureau.Api.Dtos;

public sealed class AssignStatementRequest
{
    [Range(1, int.MaxValue)]
    public int AssigneeUserId { get; init; }
}
