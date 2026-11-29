namespace FoundBureau.Api.Models;

public sealed record Statement
{
    public int Id { get; init; }
    public required string Number { get; init; }
    public required string Kind { get; init; }
    public required string Title { get; init; }
    public int LocationId { get; init; }
    public required string Description { get; init; }
    public required string Status { get; init; }
    public int CreatedByUserId { get; init; }
    public int? AssigneeUserId { get; init; }
}
