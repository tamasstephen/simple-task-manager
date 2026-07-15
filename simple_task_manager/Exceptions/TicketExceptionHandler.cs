using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TicketManager.Exceptions;

public class TicketExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public TicketExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    private ProblemDetails MapProblemDetails(Exception ex)
    {
        return ex switch
        {
            InvalidStatusException or ItemNotFoundException => new ProblemDetails
            {
                Type = ex.GetType().Name,
                Title = "An error occured",
                Detail = ex.Message
            },
            _ => new ProblemDetails
            {
                Type = "BadRequest",
                Title = "An error occured",
                Detail = "Bad Request"
            }
        };
    }
    public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = exception switch
        {
            InvalidStatusException => StatusCodes.Status400BadRequest,
            ItemNotFoundException => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext{
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = MapProblemDetails(exception)
                }
        );
    }

}