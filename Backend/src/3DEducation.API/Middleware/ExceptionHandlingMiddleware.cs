using System.Net;
using System.Text.Json;
using _3DEducation.Application.Common.Exceptions;

namespace _3DEducation.API.Middleware;

/// <summary>Единый формат ошибок по разделу 68 ТЗ.</summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (ValidationException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;

            var errors = ex.Errors.SelectMany(kvp => kvp.Value.Select(message => new { field = kvp.Key, message }));

            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                success = false,
                message = "Validation failed",
                errors
            }));
        }
        catch (UnauthorizedAccessException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                success = false,
                message = ex.Message,
                errors = Array.Empty<object>()
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                success = false,
                message = "Internal server error",
                errors = Array.Empty<object>()
            }));
        }
    }
}
