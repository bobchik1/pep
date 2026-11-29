using System.Security.Claims;
using FoundBureau.Api.Dtos;
using FoundBureau.Api.Models;
using FoundBureau.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoundBureau.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/statements")]
public sealed class StatementsController(IStatementService statements) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Statement>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Statement>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await statements.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Statement>> GetById(int id, CancellationToken cancellationToken)
    {
        var statement = await statements.GetByIdAsync(id, cancellationToken);
        return statement is null ? NotFound(ProblemDetailsFor(404, "Заявление не найдено.")) : Ok(statement);
    }

    [HttpPost]
    [Authorize(Roles = "Applicant")]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Statement>> Create([FromBody] CreateStatementRequest request, CancellationToken cancellationToken)
    {
        var result = await statements.CreateAsync(request, UserId, cancellationToken);
        if (!result.IsSuccess) return Failure(result);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Dispatcher")]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status200OK)]
    public async Task<ActionResult<Statement>> Assign(int id, [FromBody] AssignStatementRequest request, CancellationToken cancellationToken)
    {
        var result = await statements.AssignAsync(id, request.AssigneeUserId, UserId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Failure(result);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "DutyOfficer")]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status200OK)]
    public async Task<ActionResult<Statement>> ChangeStatus(int id, [FromBody] ChangeStatementStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await statements.ChangeStatusAsync(id, request.Status!, UserId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Failure(result);
    }

    private int UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private ActionResult<Statement> Failure(ServiceResult<Statement> result)
    {
        var details = ProblemDetailsFor(result.ErrorStatus!.Value, result.ErrorMessage!);
        return result.ErrorStatus switch
        {
            400 => BadRequest(details),
            401 => Unauthorized(details),
            403 => StatusCode(StatusCodes.Status403Forbidden, details),
            404 => NotFound(details),
            409 => Conflict(details),
            _ => StatusCode(StatusCodes.Status500InternalServerError, ProblemDetailsFor(500, "Сервер не смог обработать запрос."))
        };
    }

    private static ProblemDetails ProblemDetailsFor(int status, string detail) => new()
    {
        Status = status,
        Title = status switch
        {
            400 => "Некорректный запрос",
            401 => "Требуется вход",
            403 => "Операция запрещена",
            404 => "Не найдено",
            409 => "Нарушен порядок обработки",
            _ => "Внутренняя ошибка сервера"
        },
        Detail = detail
    };
}
