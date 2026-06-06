using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace EngineeringEnglishCoach.Api.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, title, detail) = exception switch
        {
            KeyNotFoundException => (HttpStatusCode.NotFound, "Not Found", exception.Message),
            ValidationException ve => (HttpStatusCode.BadRequest, "Validation Error",
                string.Join("; ", ve.Errors.Select(e => e.ErrorMessage))),
            InvalidOperationException => (HttpStatusCode.Conflict, "Operation Not Allowed", exception.Message),
            UnauthorizedAccessException => (HttpStatusCode.Forbidden, "Forbidden", exception.Message),
            _ => (HttpStatusCode.InternalServerError, "Internal Server Error",
                "An unexpected error occurred. Please try again.")
        };

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
