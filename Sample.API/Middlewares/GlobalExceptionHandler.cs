using Microsoft.AspNetCore.Mvc;

namespace Sample.API.Middlewares;

internal sealed class GlobalExceptionHandler(
    RequestDelegate next,
    ILogger<GlobalExceptionHandler> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var errorMessage = "An error occured";

            logger.LogError(ex, errorMessage);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(
                new ProblemDetails
                {
                    Type = ex.GetType().Name,
                    Title = errorMessage,
                    Detail = ex.Message
                }
            );
        }
    }
}