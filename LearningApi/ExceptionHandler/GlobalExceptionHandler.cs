using Learning.Api.Exceptions;
using Learning.Application.Exceptions;
using Learning.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Learning.Api.ExceptionHandler
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (status, title) = exception switch
            {
                ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Conflicted"),
                NotFoundException => (StatusCodes.Status404NotFound, "Item not found"),
                MissingParameterException => (StatusCodes.Status400BadRequest, "Parameter is missing from the request"),
                PayloadMismatchException => (StatusCodes.Status422UnprocessableEntity, "Idempotency key already used with a different payload"),
                OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested => (StatusCodes.Status499ClientClosedRequest, "Client closed request"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occured")
            };

            var problemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status < 500 ? exception.Message : null

            };

            httpContext.Response.StatusCode = status;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = problemDetails
            });
        }
    }
}
