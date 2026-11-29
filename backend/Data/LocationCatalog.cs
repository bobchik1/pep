using FoundBureau.Api.Models;

namespace FoundBureau.Api.Data;

public static class LocationCatalog
{
    public static IReadOnlyList<Location> All { get; } =
    [
        new Location(1, "Станция «Кремлёвская» · платформа"),
        new Location(2, "Станция «Площадь Тукая» · вестибюль"),
        new Location(3, "Станция «Суконная слобода» · вагон")
    ];

    public static bool Contains(int id) => All.Any(location => location.Id == id);
}
