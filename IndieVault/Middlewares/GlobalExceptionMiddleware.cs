namespace IndieVault.Middlewares
{
    public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // The user closed the tab or navigated away: not an error, and nobody is left to answer
                logger.LogInformation("Request cancelled by the client: {Method} {Path}",
                    context.Request.Method, context.Request.Path);
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Unhandled exception for {Method} {Path}",
                    context.Request.Method, context.Request.Path);

                // Once the response has started, headers can't be changed.
                if (context.Response.HasStarted)
                {
                    return;
                }

                context.Response.Redirect("/Error");
            }
        }
    }
}
