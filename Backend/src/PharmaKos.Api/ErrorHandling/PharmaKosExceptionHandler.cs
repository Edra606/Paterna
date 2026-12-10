using Microsoft.AspNetCore.Diagnostics;
using PharmaKos.Api.Contracts;
using PharmaKos.Domain.Exceptions;

namespace PharmaKos.Api.ErrorHandling;

/// <summary>Turns every exception into the <c>{ "message": "..." }</c> body that the frontend shows.</summary>
public class PharmaKosExceptionHandler(ILogger<PharmaKosExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is PharmaKosException expected)
        {
            httpContext.Response.StatusCode = GetStatusCode(expected);
            await httpContext.Response.WriteAsJsonAsync(new MessageResponse(expected.Message), cancellationToken);

            return true;
        }

        logger.LogError(exception, "Unexpected error in {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await httpContext.Response.WriteAsJsonAsync(
            new MessageResponse("Something went wrong on the server"), cancellationToken);

        return true;
    }

    private static int GetStatusCode(PharmaKosException exception) => exception switch
    {
        AuthenticationFailedException => StatusCodes.Status401Unauthorized,
        AccessDeniedException => StatusCodes.Status403Forbidden,
        NotFoundException => StatusCodes.Status404NotFound,
        _ => StatusCodes.Status400BadRequest
    };
}
