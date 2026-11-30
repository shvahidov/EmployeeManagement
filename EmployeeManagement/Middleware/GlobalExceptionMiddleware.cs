using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            var statusCode = exception switch
            {
                ValidationException => StatusCodes.Status400BadRequest,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                DbUpdateException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(
                    exception,
                    "Необработанная ошибка при обработке запроса {Path}",
                    context.Request.Path);
            }
            else
            {
                _logger.LogWarning(
                    exception,
                    "Ошибка {StatusCode} при обработке запроса {Path}",
                    statusCode,
                    context.Request.Path);
            }

            context.Response.Clear();
            context.Response.Redirect($"/Error?statusCode={statusCode}");
        }
    }
}
