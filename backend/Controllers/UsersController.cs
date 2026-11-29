using FoundBureau.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoundBureau.Api.Controllers;

[ApiController]
[Authorize(Roles = "Dispatcher")]
[Route("api/users")]
public sealed class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet("assignees")]
    public async Task<ActionResult<IReadOnlyList<object>>> GetAssignees(CancellationToken cancellationToken) =>
        Ok(await db.Users.AsNoTracking()
            .Where(x => x.Role == "DutyOfficer")
            .OrderBy(x => x.Id)
            .Select(x => new { x.Id, x.DisplayName })
            .ToListAsync(cancellationToken));
}
