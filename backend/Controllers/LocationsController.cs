using FoundBureau.Api.Data;
using FoundBureau.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoundBureau.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/locations")]
public sealed class LocationsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Location>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await db.Locations.AsNoTracking().OrderBy(x => x.Id).ToListAsync(cancellationToken));
}
