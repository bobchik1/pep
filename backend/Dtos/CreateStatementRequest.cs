using System.ComponentModel.DataAnnotations;

namespace FoundBureau.Api.Dtos;

public sealed class CreateStatementRequest
{
    [Required]
    [RegularExpression("^(Found|Lost)$", ErrorMessage = "kind должен быть Found или Lost.")]
    public string? Kind { get; init; }

    [Required]
    [StringLength(80, MinimumLength = 5)]
    public string? Title { get; init; }

    [Range(1, int.MaxValue)]
    public int LocationId { get; init; }

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string? Description { get; init; }
}
