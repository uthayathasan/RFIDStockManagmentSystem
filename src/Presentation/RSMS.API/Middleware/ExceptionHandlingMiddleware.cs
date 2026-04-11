using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RSMS.Application.Common.Exceptions;
using ApplicationValidationException = RSMS.Application.Common.Exceptions.ValidationException;
using FluentValidationException = FluentValidation.ValidationException;

namespace RSMS.API.Middleware;

public sealed class ExceptionHandlingMiddleware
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problem = MapExceptionToProblemDetails(exception, context);

        _logger.Log(
            problem.Status >= 500 ? LogLevel.Error : LogLevel.Warning,
            exception,
            "Request {Method} {Path} failed with {StatusCode}: {Message}",
            context.Request.Method,
            context.Request.Path,
            problem.Status,
            exception.Message);

        context.Response.Clear();
        context.Response.StatusCode = problem.Status ?? (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/problem+json";

        var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });

        await context.Response.WriteAsync(json);
    }

    private ProblemDetails MapExceptionToProblemDetails(Exception exception, HttpContext context)
    {
        var correlationId = context.TraceIdentifier;

        ProblemDetails problem = exception switch
        {
            ApplicationValidationException appValidation => new ValidationProblemDetails(appValidation.Errors)
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "One or more validation errors occurred.",
                Status = (int)HttpStatusCode.UnprocessableEntity,
                Detail = appValidation.Message
            },
            FluentValidationException fluentValidation => new ValidationProblemDetails(
                fluentValidation.Errors
                    .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                    .ToDictionary(g => g.Key, g => g.ToArray()))
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "One or more validation errors occurred.",
                Status = (int)HttpStatusCode.UnprocessableEntity,
                Detail = fluentValidation.Message
            },
            NotFoundException notFound => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "Resource not found.",
                Status = (int)HttpStatusCode.NotFound,
                Detail = notFound.Message
            },
            ConflictException conflict => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                Title = "Conflict.",
                Status = (int)HttpStatusCode.Conflict,
                Detail = conflict.Message
            },
            ForbiddenException forbidden => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.3",
                Title = "Forbidden.",
                Status = (int)HttpStatusCode.Forbidden,
                Detail = forbidden.Message
            },
            BusinessRuleException business => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Business rule violation.",
                Status = (int)HttpStatusCode.BadRequest,
                Detail = business.Message
            },
            UnauthorizedAccessException => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                Title = "Unauthorized.",
                Status = (int)HttpStatusCode.Unauthorized,
                Detail = "Authentication is required to access this resource."
            },
            _ => new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                Title = "An unexpected error occurred.",
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = _environment.IsDevelopment() ? exception.ToString() : "An unexpected error occurred. Please try again later."
            }
        };

        problem.Instance = context.Request.Path;
        problem.Extensions["correlationId"] = correlationId;
        problem.Extensions["timestamp"] = DateTime.UtcNow;

        return problem;
    }
}
