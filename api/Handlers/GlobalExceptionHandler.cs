using api.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace api.Handlers;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case NotFoundException exc:
                logger.LogWarning(
                    "Resource not found - error msg: {msg}", exc.Message);
                
                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                await httpContext.Response.WriteAsJsonAsync(exc.Message, cancellationToken);
                
                return true;
            
            case BadRequestException exc:
                logger.LogWarning("Bad request - error msg: {msg}", exc.Message);
                
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(exc.Message, cancellationToken);
                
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
