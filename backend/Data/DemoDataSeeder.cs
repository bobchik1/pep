using FoundBureau.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoundBureau.Api.Data;

public static class DemoDataSeeder
{
    private static readonly (string Login, string Name, string Role, string Password)[] Accounts =
    [
        ("passenger", "Дамир · пассажир", "Applicant", "found-pass-2026"),
        ("dispatcher", "Дежурный приёмной", "Dispatcher", "found-dispatch-2026"),
        ("officer", "Сотрудник стола находок", "DutyOfficer", "found-officer-2026"),
        ("officer2", "Второй сотрудник стола находок", "DutyOfficer", "found-officer-2-2026")
    ];

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();

        if (!await db.Locations.AnyAsync(cancellationToken))
        {
            db.Locations.AddRange(
                new Location { Name = "Станция «Кремлёвская» · платформа" },
                new Location { Name = "Станция «Площадь Тукая» · вестибюль" },
                new Location { Name = "Станция «Суконная слобода» · вагон" });
        }

        foreach (var account in Accounts)
        {
            var user = await db.Users.FirstOrDefaultAsync(x => x.Login == account.Login, cancellationToken);
            if (user is null)
            {
                user = new AppUser { Login = account.Login, DisplayName = account.Name, Role = account.Role };
                user.PasswordHash = hasher.HashPassword(user, account.Password);
                db.Users.Add(user);
            }
            else if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                user.PasswordHash = hasher.HashPassword(user, account.Password);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
