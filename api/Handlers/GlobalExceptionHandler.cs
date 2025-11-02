using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;

namespace api.Handlers;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case JsonException exc:
                /* TODO! Should probably perform some custom
                 * validation of incoming (polymorphic custom) json and
                 * provide meaningful error messages for any errors relating to
                 * non-standard json.
                 */
            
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
