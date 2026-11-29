using FoundBureau.Api.Data;
using FoundBureau.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoundBureau.Api.Controllers;

[ApiController]
[Route("api/locations")]
public sealed class LocationsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Location>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Location>> GetAll() => Ok(LocationCatalog.All);
}
