using FoundBureau.Api.Data;
using FoundBureau.Api.Dtos;
using FoundBureau.Api.Models;
using FoundBureau.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoundBureau.Api.Controllers;

[ApiController]
[Route("api/statements")]
public sealed class StatementsController(IStatementService statements) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Statement>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Statement>> GetAll() => Ok(statements.GetAll());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Statement> GetById(int id)
    {
        var statement = statements.GetById(id);
        return statement is null ? NotFound(ProblemDetailsFor(404, "Заявление не найдено.")) : Ok(statement);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Statement> Create(
        [FromBody] CreateStatementRequest request,
        [FromHeader(Name = "X-User-Id")] int actorId = 1)
    {
        var result = statements.Create(request, actorId);
        if (!result.IsSuccess) return Failure(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Statement> Assign(
        int id,
        [FromBody] AssignStatementRequest request,
        [FromHeader(Name = "X-User-Id")] int actorId = 2)
    {
        var result = statements.Assign(id, request.AssigneeUserId, actorId);
        return result.IsSuccess ? Ok(result.Value) : Failure(result);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(Statement), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<Statement> ChangeStatus(
        int id,
        [FromBody] ChangeStatementStatusRequest request,
        [FromHeader(Name = "X-User-Id")] int actorId = 2)
    {
        var result = statements.ChangeStatus(id, request.Status!, actorId);
        return result.IsSuccess ? Ok(result.Value) : Failure(result);
    }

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
