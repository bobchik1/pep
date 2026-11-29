using FoundBureau.Api.Models;

namespace FoundBureau.Api.Data;

public static class UserCatalog
{
    public static IReadOnlyList<AppUser> All { get; } =
    [
        new AppUser(1, "Пассажир", "Applicant"),
        new AppUser(2, "Дежурный по станции", "DutyOfficer"),
        new AppUser(3, "Сотрудник стола находок", "DutyOfficer")
    ];

    public static AppUser? Find(int id) => All.FirstOrDefault(user => user.Id == id);
}
