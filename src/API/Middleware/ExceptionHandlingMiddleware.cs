using System.Net;
using System.Text.Json;
using CRN.ProductApi.Domain.Exceptions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CRN.ProductApi.API.Middleware;

/// <summary>
/// Catches exceptions thrown anywhere down the pipeline and turns them into a
/// consistent JSON error response instead of leaking stack traces to the client.
/// </summary>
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, exception.Message),
            ValidationException => (HttpStatusCode.BadRequest, exception.Message),
            // Thrown when deleting a Product that still has Item rows pointing at it -
            // the FK has no cascade (matches the given DDL), so SQL Server rejects the delete.
            DbUpdateException => (HttpStatusCode.Conflict, "Cannot complete this operation because related records still reference this entity."),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception on {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception, "Handled exception on {Path}", context.Request.Path);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = JsonSerializer.Serialize(new
        {
            status = (int)statusCode,
            error = message
        });

        await context.Response.WriteAsync(payload);
    }
}
