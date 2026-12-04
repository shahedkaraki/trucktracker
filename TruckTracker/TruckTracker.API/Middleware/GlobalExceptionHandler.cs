using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Exceptions;

namespace TruckTracker.API.Middleware
{
    public class GlobalExceptionHandler(
      IProblemDetailsService problemDetails,
      ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context, Exception exception, CancellationToken ct)
        {
            var (status, title) = exception switch
            {
                ValidationException => (400, "Validation failed"),
                BadRequestException => (400, "Bad request"),
                UnauthorizedException => (401, "Unauthorized"),
                ForbiddenException => (403, "Forbidden"),
                NotFoundException => (404, "Resource not found"),
                ConflictException => (409, "Conflict"),
                _ => (500, "An unexpected error occurred")
            };

            // Only unexpected errors are logged; their details never reach the client.
            if (status == 500) logger.LogError(exception, "Unhandled exception");

            context.Response.StatusCode = status;

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                // Our own exceptions carry a clear message for the client.
                Detail = exception is BadRequestException or UnauthorizedException
                    or ForbiddenException or NotFoundException or ConflictException
                    ? exception.Message
                    : null
            };

            // Validation errors are grouped by field name.
            if (exception is ValidationException ve)
                problem.Extensions["errors"] = ve.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            return await problemDetails.TryWriteAsync(new()
            {
                HttpContext = context,
                ProblemDetails = problem
            });
        }
    }
}