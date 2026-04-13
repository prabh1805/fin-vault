using System.Net;
using System.Text.Json;
using FluentValidation;

namespace FinVault.Notification.API.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "Unhandled exception");

        var (statusCode, message) = exception switch
        {
            ValidationException ve => (HttpStatusCode.BadRequest, new { errors = ve.Errors.Select(e => e.ErrorMessage) }),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, (object)new { error = exception.Message }),
            KeyNotFoundException => (HttpStatusCode.NotFound, (object)new { error = exception.Message }),
            InvalidOperationException => (HttpStatusCode.Conflict, (object)new { error = exception.Message }),
            _ => (HttpStatusCode.InternalServerError, (object)new { error = "An unexpected error occurred." })
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(message));
    }
}
