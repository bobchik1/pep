using FoundBureau.Api.Data;
using FoundBureau.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<StatementStore>();
builder.Services.AddSingleton<IStatementService, StatementService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Стол находок Казанского метро · v1");
    });
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception exception)
    {
        var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("ApiErrors");
        logger.LogError("Unhandled API error; path={Path}; error={ErrorType}", context.Request.Path, exception.GetType().Name);

        if (context.Response.HasStarted) throw;
        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Внутренняя ошибка сервера",
            Detail = "Сервер не смог обработать запрос. Попробуйте позже."
        });
    }
});

app.UseAuthorization();
app.MapControllers();

app.MapGet("/health", () => Results.Ok("ok"));
app.MapGet("/info", (IWebHostEnvironment environment) => Results.Ok(new
{
    application = "FoundBureau.Api",
    environment = environment.EnvironmentName,
    version = "ЛР7–8"
}));

app.Run();
