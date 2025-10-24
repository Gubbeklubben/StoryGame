using Microsoft.AspNetCore.Diagnostics;

namespace StoryGameMVC.Handlers;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogCritical(
            exception,
            "Unexpected exception: {Message}", exception.Message);
        
        /* If we want, we can pass data to HomeController/Error
         * using httpContext.Items */

        // httpContext.Items["errorMessage"] = "something useful...";
        
        /* Explicitly create ValueTask as doing nothing async.
         * Return false to propagate exc and let default middleware display
         * error page (Home/Error) */
        return ValueTask.FromResult(false);
    }
}
