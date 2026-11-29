namespace FoundBureau.Api.Models;

public sealed class AppUser
{
    public int Id { get; set; }
    public required string Login { get; set; }
    public required string DisplayName { get; set; }
    public required string Role { get; set; }
    public string? PasswordHash { get; set; }
}
