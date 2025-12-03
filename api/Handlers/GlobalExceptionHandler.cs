using api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace api.Handlers;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case InvalidStoryException exc:
                await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Invalid story",
                    Detail = exc.Message,
                    Instance = httpContext.Request.Path
                }, cancellationToken);
                return true;
            
            default:
                logger.LogCritical(
                    exception,
                    "Unexpected exception - error msg: {msg}", exception.Message);
                
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync("Unexpected error", cancellationToken);
                return true;
        }
    }
}
