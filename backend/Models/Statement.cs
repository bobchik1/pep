namespace FoundBureau.Api.Models;

public sealed class Statement
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public required string Kind { get; set; }
    public required string Title { get; set; }
    public int LocationId { get; set; }
    public required string Description { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public Location? Location { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public AppUser? CreatedByUser { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public AppUser? AssigneeUser { get; set; }
}
