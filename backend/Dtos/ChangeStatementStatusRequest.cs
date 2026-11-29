using System.ComponentModel.DataAnnotations;

namespace FoundBureau.Api.Dtos;

public sealed class ChangeStatementStatusRequest
{
    [Required]
    [RegularExpression("^(New|InProgress|Closed|Cancelled)$", ErrorMessage = "Недопустимый код статуса.")]
    public string? Status { get; init; }
}
