using Microsoft.AspNetCore.Mvc;
using Scraper.Application.Exceptions;

namespace Scraper.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            throw exception;
        }

        var traceId = context.TraceIdentifier;

        switch (exception)
        {
            case ValidationException validationException:
                _logger.LogWarning(exception, "Validation failure for request {TraceId}", traceId);
                await WriteValidationProblemAsync(context, validationException, traceId);
                return;

            case DomainRuleException:
                _logger.LogWarning(exception, "Domain rule violation for request {TraceId}", traceId);
                await WriteProblemAsync(
                    context,
                    StatusCodes.Status400BadRequest,
                    "Request could not be processed.",
                    exception.Message,
                    traceId);
                return;

            case NotFoundException:
                _logger.LogInformation(exception, "Requested resource was not found for request {TraceId}", traceId);
                await WriteProblemAsync(
                    context,
                    StatusCodes.Status404NotFound,
                    "Resource not found.",
                    exception.Message,
                    traceId);
                return;

            default:
                _logger.LogError(exception, "Unhandled exception for request {TraceId}", traceId);
                await WriteProblemAsync(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.",
                    _environment.IsDevelopment()
                        ? exception.Message
                        : "The server encountered an unexpected error.",
                    traceId);
                return;
        }
    }

    private static async Task WriteValidationProblemAsync(
        HttpContext context,
        ValidationException exception,
        string traceId)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
            Detail = exception.Message,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = traceId;
        problem.Extensions["errors"] = exception.Errors;

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problem);
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        string traceId)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = traceId;

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problem);
    }
}
