using System.Net;
using System.Text.Json;
using MarketCore.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace MarketCore.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(
        RequestDelegate next, 
        ILogger<ExceptionHandlingMiddleware> logger, 
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception has occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var (statusCode, message, errorCode, errors) = exception switch
        {
            ApiException apiEx => ((int)apiEx.StatusCode, apiEx.Message, apiEx.ErrorCode, apiEx.Errors),
            _ => ((int)HttpStatusCode.InternalServerError, "An internal server error occurred.", "INTERNAL_SERVER_ERROR", null)
        };

        context.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = GetTitleForStatus(statusCode),
            Detail = _env.IsDevelopment() ? exception.Demystify() : message,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{statusCode}"
        };

        // Add custom extensions
        problemDetails.Extensions.Add("traceId", context.TraceIdentifier);

        if (!string.IsNullOrEmpty(errorCode))
        {
            problemDetails.Extensions.Add("errorCode", errorCode);
        }

        if (errors != null)
        {
            problemDetails.Extensions.Add("errors", errors);
        }

        if (_env.IsDevelopment())
        {
            problemDetails.Extensions.Add("exception", exception.ToString());
        }

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var result = JsonSerializer.Serialize(problemDetails, options);

        await context.Response.WriteAsync(result);
    }

    private static string GetTitleForStatus(int statusCode) => statusCode switch
    {
        400 => "Bad Request",
        401 => "Unauthorized",
        403 => "Forbidden",
        404 => "Not Found",
        409 => "Conflict",
        _ => "Internal Server Error"
    };
}

// Extension to help with exception stringification
public static class ExceptionExtensions
{
    public static string Demystify(this Exception ex)
    {
        return ex.ToString(); // In a real "pro" app, we'd use Ben.Demystifier or similar, 
                              // but for this implementation, a clean ToString is the baseline.
    }
}
