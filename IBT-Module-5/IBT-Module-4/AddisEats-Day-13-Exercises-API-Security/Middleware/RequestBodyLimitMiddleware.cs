namespace AddisEats_Day_5_RestaurantService.Middleware;

/// <summary>
/// Rejects oversized requests with a clear response. Kestrel and IIS enforce
/// the same 2 MiB maximum while reading, including requests without Content-Length.
/// </summary>
public sealed class RequestBodyLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly long _limit;

    public RequestBodyLimitMiddleware(RequestDelegate next, long limit)
    {
        _next = next;
        _limit = limit;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.ContentLength > _limit)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await context.Response.WriteAsJsonAsync(new
            {
                Message = "Request body cannot exceed 2 MB."
            });
            return;
        }

        await _next(context);
    }
}
