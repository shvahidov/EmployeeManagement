using FluentValidation;
using Microsoft.AspNetCore.Mvc;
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
            context.Response.StatusCode = statusCode;

            if (PrefersJson(context.Request))
            {
                var problem = new ProblemDetails
                {
                    Status = statusCode,
                    Title = statusCode switch
                    {
                        StatusCodes.Status400BadRequest => "Некорректные данные",
                        StatusCodes.Status404NotFound => "Запись не найдена",
                        StatusCodes.Status409Conflict => "Конфликт данных",
                        _ => "Внутренняя ошибка сервера"
                    },
                    Detail = statusCode >= StatusCodes.Status500InternalServerError
                        ? null
                        : RenderMessage(exception)
                };

                problem.Extensions["errors"] =
                    exception is ValidationException validation
                        ? validation.Errors
                            .GroupBy(error => error.PropertyName)
                            .ToDictionary(
                                group => group.Key,
                                group => group
                                    .Select(error => error.ErrorMessage)
                                    .ToArray())
                        : null;

                await context.Response.WriteAsJsonAsync(problem);
                return;
            }

            // HTML-запросы, до которых не дошли обработчики страниц,
            // переводим на страницу ошибки с корректным статусом.
            context.Response.Redirect($"/Error?statusCode={statusCode}");
        }
    }

    private static bool PrefersJson(HttpRequest request)
    {
        var accept = request.Headers.Accept.ToString();

        return accept.Contains(
                   "application/json",
                   StringComparison.OrdinalIgnoreCase)
               || accept.Contains(
                   "application/problem+json",
                   StringComparison.OrdinalIgnoreCase);
    }

    private static string RenderMessage(Exception exception)
    {
        return exception switch
        {
            ValidationException validation => string.Join(
                " ",
                validation.Errors.Select(error => error.ErrorMessage)),
            KeyNotFoundException => exception.Message,
            DbUpdateException => "Не удалось сохранить изменения.",
            _ => "Произошла ошибка при обработке запроса."
        };
    }
}
