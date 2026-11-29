using System.ComponentModel.DataAnnotations;

namespace FoundBureau.Api.Dtos;

public sealed class LoginRequest
{
    [Required, StringLength(80, MinimumLength = 1)]
    public string? Login { get; init; }

    [Required, StringLength(128, MinimumLength = 1)]
    public string? Password { get; init; }
}
