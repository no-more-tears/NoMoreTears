using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NoMoreTears.Shared.Common.Exceptions.Client;
using NoMoreTears.Shared.Common.Exceptions.Integration;
using NoMoreTears.Shared.Common.Exceptions.Server;
using NoMoreTears.Shared.Domain;
using Npgsql;
using System.Net;

namespace NoMoreTears.Shared.HostSide.WebApi.Modules.ExceptionHandling;

/// <summary>
///     Global exception handler that captures unhandled exceptions during HTTP request processing.
/// </summary>
public sealed class GlobalExceptionHandler(
     IHostEnvironment environment,
     IProblemDetailsService detailsService,
     ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string UniqueViolationMessage = "The resource conflicts with an existing one.";

    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = GetStatusCode(exception);
        var problemDetails = CreateProblemDetails(exception, statusCode);

        // Client errors are expected outcomes (validation, business rules, conflicts); only server errors are errors.
        logger.Log(
            (int)statusCode >= StatusCodes.Status500InternalServerError ? LogLevel.Error : LogLevel.Warning,
            exception,
            "Exception occurred while processing the HTTP {Method} {Path} with status code {StatusCode} and message: {Message}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            (int)statusCode,
            exception.Message);

        httpContext.Response.StatusCode = (int)statusCode;

        // Write the ProblemDetails response.
        return await detailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });
    }

    /// <summary>
    ///     Creates a ProblemDetails object based on the exception.
    /// </summary>
    private ProblemDetails CreateProblemDetails(
        Exception exception,
        HttpStatusCode statusCode)
    {
        string? title, detail;

        if (environment.IsDevelopment())
        {
            // Stack traces are shown only to developers.
            title = $"Error '{exception.GetType().FullName}' occurred with the following context: {exception.Message}";
            detail = exception.ToString();
        }
        else
        {
            (title, detail) = exception switch
            {
                ValidationException => ("Validation error", exception.Message),
                BadRequestException or ExternalClientException => ("Bad Request", exception.Message),
                UnauthorizedException or ExternalAuthException => ("Unauthorized", exception.Message),
                ForbiddenException => ("Forbidden", exception.Message),
                NotFoundException => ("Not Found", exception.Message),
                OperationCanceledException or ExternalTimeoutException => ("Request Timeout", "The request timed out. Please try again."),
                ConflictException => ("Conflict", exception.Message),
                _ when IsUniqueViolation(exception) => ("Conflict", UniqueViolationMessage),
                GoneException => ("Gone", exception.Message),
                TooManyRequestsException => ("Too Many Requests", exception.Message),
                ServiceUnavailableException or ExternalUnavailableException => ("Service Unavailable", "The service is temporarily unavailable. Please try again later."),
                DomainException => ("Business rule violation", exception.Message),
                _ => ("Internal Server Error", "An unexpected error occurred. Please contact support if the problem persists.")
            };
        }

        return new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Type = GetErrorType((int)statusCode),
            Detail = detail
        };
    }

    /// <summary>
    ///     Determines the appropriate HTTP status code based on the exception type.
    /// </summary>
    private static HttpStatusCode GetStatusCode(Exception exception)
    {
        return exception switch
        {
            ValidationException or BadRequestException or ExternalClientException => HttpStatusCode.BadRequest,
            UnauthorizedException or ExternalAuthException => HttpStatusCode.Unauthorized,
            ForbiddenException => HttpStatusCode.Forbidden,
            NotFoundException => HttpStatusCode.NotFound,
            OperationCanceledException or ExternalTimeoutException => HttpStatusCode.RequestTimeout,
            ConflictException => HttpStatusCode.Conflict,
            // A unique constraint rejected the write (for example a concurrent duplicate), the request conflicts with stored data.
            _ when IsUniqueViolation(exception) => HttpStatusCode.Conflict,
            GoneException => HttpStatusCode.Gone,
            TooManyRequestsException => HttpStatusCode.TooManyRequests,
            ServiceUnavailableException or ExternalUnavailableException => HttpStatusCode.ServiceUnavailable,
            // A domain invariant or business rule was violated: the request is well-formed but cannot be applied.
            DomainException => HttpStatusCode.UnprocessableContent,
            _ => HttpStatusCode.InternalServerError
        };
    }

    /// <summary>
    ///     Whether the exception (an EF Core <c>DbUpdateException</c> or a raw Npgsql error) was caused by a unique violation.
    /// </summary>
    private static bool IsUniqueViolation(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Gets the error type URL based on the status code.
    /// </summary>
    private static string GetErrorType(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
        StatusCodes.Status401Unauthorized => "https://datatracker.ietf.org/doc/html/rfc7235#section-3.1",
        StatusCodes.Status403Forbidden => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.3",
        StatusCodes.Status404NotFound => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4",
        StatusCodes.Status408RequestTimeout => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.7",
        StatusCodes.Status409Conflict => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.8",
        StatusCodes.Status410Gone => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.9",
        StatusCodes.Status422UnprocessableEntity => "https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.21",
        StatusCodes.Status429TooManyRequests => "https://datatracker.ietf.org/doc/html/rfc6585#section-4",
        StatusCodes.Status503ServiceUnavailable => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.4",
        _ => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1"
    };
}
