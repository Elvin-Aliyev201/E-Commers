using System.Text.Json;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Domain.Exceptions;

namespace QuickShop.Api.Middleware;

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
            await _next(context).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, ex).ConfigureAwait(false);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, errors) = exception switch
        {
            ValidationException ve => (StatusCodes.Status400BadRequest, "Validation Error", ve.Errors),
            NotFoundException => (StatusCodes.Status404NotFound, "Not Found", null),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized", null),
            DomainException => (StatusCodes.Status400BadRequest, "Domain Error", null),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", null)
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;

        var problem = new
        {
            type = $"https://httpstatuses.com/{statusCode}",
            title,
            status = statusCode,
            detail = exception.Message,
            errors
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}